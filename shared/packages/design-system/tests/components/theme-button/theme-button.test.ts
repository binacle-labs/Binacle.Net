import { ThemeSwitcherButtonElement } from "theme-switcher";
import { initThemeButton } from "../../../components/theme-button/theme-button";

describe("initThemeButton", () => {
	it("defines the element with the settings the page states", () => {
		document.documentElement.dataset.themeKey = "site-theme";
		const configure = jest.spyOn(ThemeSwitcherButtonElement, "configure");

		initThemeButton();

		expect(customElements.get("theme-switcher")).toBe(ThemeSwitcherButtonElement);
		expect(configure).toHaveBeenCalledWith(expect.objectContaining({ storageKey: "site-theme" }));

		document.body.innerHTML = "<theme-switcher></theme-switcher>";
		const written = jest.spyOn(document, "cookie", "set");
		document.querySelector("button")?.click();

		expect(written).toHaveBeenCalledWith(expect.stringContaining("site-theme="));
		expect(written).not.toHaveBeenCalledWith(expect.stringContaining("expires"));
	});
});
