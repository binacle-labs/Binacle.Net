using System.Diagnostics;
using Binacle.Net.UIModule.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Binacle.Net.UIModule.UnitTests;

// The page UseStatusCodePagesWithReExecute re-executes into. It is reached with whatever status the pipeline
// produced, including one nobody wrote a message for.
[Trait("Behavioral Tests", "Ensures the error page reports a status without leaking instance detail")]
public class ErrorModelTests
{
	private static ErrorModel ErrorPageIn(string environmentName)
	{
		var page = new ErrorModel(new FakeWebHostEnvironment(environmentName));
		page.PageContext = new PageContext { HttpContext = new DefaultHttpContext() };
		return page;
	}

	[Fact]
	public void A_Missing_Page_Reads_As_On_The_Other_Sites()
	{
		var page = ErrorPageIn("Production");

		page.OnGet("404");

		page.IsNotFound.ShouldBeTrue();
		page.Title.ShouldBe("Page not found");
		page.Heading.ShouldBe("Nothing is at this address.");
		page.Message.ShouldBe("The page you asked for is not on this instance.");
	}

	[Theory]
	[InlineData("403", "You do not have access to that page.")]
	[InlineData("500", "Something went wrong on this instance. Try again, and check the server log if it keeps happening.")]
	public void A_Known_Status_Gets_Its_Own_Message(string errorCode, string expectedMessage)
	{
		var page = ErrorPageIn("Production");

		page.OnGet(errorCode);

		page.Title.ShouldBe($"Error {errorCode}");
		page.Heading.ShouldBe($"Error {errorCode}");
		page.Message.ShouldBe(expectedMessage);
	}

	// Someone can open this address themselves, and then nothing else has set the status.
	[Theory]
	[InlineData("404")]
	[InlineData("418")]
	[InlineData("500")]
	public void The_Page_Answers_With_The_Status_It_Names(string errorCode)
	{
		var page = ErrorPageIn("Production");

		page.OnGet(errorCode);

		page.Response.StatusCode.ShouldBe(int.Parse(errorCode));
	}

	[Theory]
	[InlineData("418")]
	[InlineData("502")]
	public void A_Status_With_No_Message_Still_Names_Itself(string errorCode)
	{
		var page = ErrorPageIn("Production");

		page.OnGet(errorCode);

		page.Title.ShouldBe($"Error {errorCode}");
		page.Message.ShouldBe("Something went wrong while handling your request.");
	}

	// The route segment is optional and the re-execute is not the only way in - someone can open /error.
	// A number outside 400 to 599 is in the same class: the re-execute cannot produce it, so it is typed.
	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("not-a-status")]
	[InlineData("200")]
	[InlineData("999999")]
	public void A_Missing_Or_Unreadable_Status_Falls_Back_Without_Naming_One(string? errorCode)
	{
		var page = ErrorPageIn("Production");

		page.OnGet(errorCode);

		page.Title.ShouldBe("Error");
		page.Message.ShouldBe("Something went wrong while handling your request.");
		page.Response.StatusCode.ShouldBe(StatusCodes.Status200OK);
	}

	// The trace id identifies this instance's request. It is a development aid and must not reach a visitor.
	[Theory]
	[InlineData("Production")]
	[InlineData("Staging")]
	[InlineData("Test")]
	public void The_Request_Id_Is_Withheld_Outside_Development(string environmentName)
	{
		var page = ErrorPageIn(environmentName);

		page.OnGet("500");

		page.RequestId.ShouldBeNull();
	}

	[Fact]
	public void The_Request_Id_Is_Shown_In_Development()
	{
		var page = ErrorPageIn("Development");

		page.OnGet("500");

		page.RequestId.ShouldBe(Activity.Current?.Id ?? page.HttpContext.TraceIdentifier);
		page.RequestId.ShouldNotBeNullOrWhiteSpace();
	}
}
