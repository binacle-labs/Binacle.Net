import { Cookies } from "cookies";

import { initTheme } from "../src/theme-init";
import { optionsFromDocument } from "../src/options";
import { createStorage } from "../src/storage";
import { mergeOptions } from "../src/options";

function clearCookies(): void {
	for (const cookie of document.cookie.split("; ")) {
		const name = cookie.split("=")[0];
		if (name) {
			document.cookie = name + "=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/";
		}
	}
}

function theme(): string | null {
	return document.documentElement.getAttribute("data-theme");
}

beforeEach(() => {
	jest.restoreAllMocks();
	clearCookies();
	localStorage.clear();
	const root = document.documentElement;
	for (const name of [
		"data-theme",
		"data-default-theme",
		"data-theme-storage",
		"data-theme-key",
		"data-theme-domain",
	]) {
		root.removeAttribute(name);
	}
});

describe("the settings the host declares on the html element", () => {
	test("an unknown storage falls back to the cookie", () => {
		document.documentElement.dataset.themeStorage = "carrier pigeon";

		expect(optionsFromDocument().storage).toBe("cookie");
	});

	test("an unknown default falls back to system", () => {
		document.documentElement.dataset.defaultTheme = "drak";

		expect(optionsFromDocument().defaultTheme).toBe("system");
	});

	test("no domain is set when the host declares none", () => {
		expect(optionsFromDocument().cookie.domain).toBeUndefined();
	});

	test("the declared domain is carried into the cookie attributes", () => {
		document.documentElement.dataset.themeDomain = ".binacle.net";

		expect(optionsFromDocument().cookie.domain).toBe(".binacle.net");
	});
});

describe("the pre-paint read", () => {
	test("a stored cookie is on the html element before anything else runs", () => {
		Cookies.set("theme", "dark");

		initTheme();

		expect(theme()).toBe("dark");
	});

	test("it reads local storage when the host asks for it", () => {
		document.documentElement.dataset.themeStorage = "local";
		localStorage.setItem("theme", "dark");

		initTheme();

		expect(theme()).toBe("dark");
	});

	test("it reads the key the host declared", () => {
		document.documentElement.dataset.themeKey = "binacle-theme";
		Cookies.set("binacle-theme", "dark");

		initTheme();

		expect(theme()).toBe("dark");
	});

	test("nothing stored falls back to the declared default", () => {
		document.documentElement.dataset.defaultTheme = "dark";

		initTheme();

		expect(theme()).toBe("dark");
	});

	test("nothing stored and a system default sets no attribute", () => {
		document.documentElement.dataset.defaultTheme = "system";

		initTheme();

		expect(theme()).toBeNull();
	});

	test("nothing declared at all sets no attribute", () => {
		initTheme();

		expect(theme()).toBeNull();
	});

	test("a stored choice beats a system default", () => {
		document.documentElement.dataset.defaultTheme = "system";
		Cookies.set("theme", "dark");

		initTheme();

		expect(theme()).toBe("dark");
	});

	test("storage of none never reads anything back", () => {
		document.documentElement.dataset.themeStorage = "none";
		document.documentElement.dataset.defaultTheme = "light";
		Cookies.set("theme", "dark");

		initTheme();

		expect(theme()).toBe("light");
	});
});

// jsdom keeps one cookie per name, so it cannot reproduce a host-only and a domain cookie coexisting -
// which is the whole failure this guards. What is pinned here is the call: with a domain, the host-only
// cookie is removed first; without one, nothing is removed. The effect itself is a by-eye check.
describe("the shared cookie", () => {
	test("a write with a domain removes the host-only cookie first", () => {
		const remove = jest.spyOn(Cookies, "remove");
		document.documentElement.dataset.themeDomain = "localhost";

		createStorage(optionsFromDocument()).write("dark");

		expect(remove).toHaveBeenCalledWith("theme", expect.anything());
	});

	test("a write with no domain removes nothing", () => {
		const remove = jest.spyOn(Cookies, "remove");

		createStorage(optionsFromDocument()).write("dark");

		expect(remove).not.toHaveBeenCalled();
	});

	test("the value written is the new theme", () => {
		document.documentElement.dataset.themeDomain = "localhost";

		createStorage(optionsFromDocument()).write("dark");

		expect(Cookies.get("theme")).toBe("dark");
	});
});

describe("clearing the stored choice", () => {
	test("with a domain, both the host-only and the shared cookie are removed", () => {
		const remove = jest.spyOn(Cookies, "remove");
		document.documentElement.dataset.themeDomain = "localhost";

		createStorage(optionsFromDocument()).clear();

		expect(remove.mock.calls.map(([, attributes]) => attributes?.domain)).toEqual([undefined, "localhost"]);
	});

	test("with no domain, the one cookie is removed once", () => {
		const remove = jest.spyOn(Cookies, "remove");

		createStorage(optionsFromDocument()).clear();

		expect(remove).toHaveBeenCalledTimes(1);
	});

	test("a shared cookie is gone afterwards", () => {
		document.documentElement.dataset.themeDomain = "localhost";
		const storage = createStorage(optionsFromDocument());
		storage.write("dark");

		storage.clear();

		expect(Cookies.get("theme")).toBeUndefined();
	});

	test("a cookie with no domain is gone afterwards", () => {
		const storage = createStorage(optionsFromDocument());
		storage.write("dark");

		storage.clear();

		expect(Cookies.get("theme")).toBeUndefined();
	});

	test("local storage is cleared when the host asks for it", () => {
		document.documentElement.dataset.themeStorage = "local";
		const storage = createStorage(optionsFromDocument());
		storage.write("dark");

		storage.clear();

		expect(localStorage.getItem("theme")).toBeNull();
	});

	test("storage of none leaves the cookie alone", () => {
		document.documentElement.dataset.themeStorage = "none";
		Cookies.set("theme", "dark");

		createStorage(optionsFromDocument()).clear();

		expect(Cookies.get("theme")).toBe("dark");
	});
});

describe("merging settings over the defaults", () => {
	test("a cookie domain on its own still writes a session cookie", () => {
		const written = jest.spyOn(document, "cookie", "set");

		createStorage(mergeOptions({ cookie: { domain: ".binacle.net" } })).write("dark");

		const last = written.mock.lastCall?.[0];
		written.mockRestore();
		expect(last).toContain("theme=dark");
		expect(last).not.toContain("expires");
	});

	test("a number of days from the host is how long the cookie lasts", () => {
		const written = jest.spyOn(document, "cookie", "set");

		createStorage(mergeOptions({ cookie: { expires: 30 } })).write("dark");

		const last = written.mock.lastCall?.[0];
		written.mockRestore();
		expect(last).toContain("expires=");
	});

	test("and keeps the domain", () => {
		const options = mergeOptions({ cookie: { domain: ".binacle.net" } });

		expect(options.cookie.domain).toBe(".binacle.net");
	});

	test("the settings read off the document do too", () => {
		document.documentElement.dataset.themeDomain = ".binacle.net";
		const written = jest.spyOn(document, "cookie", "set");

		createStorage(optionsFromDocument()).write("dark");

		const last = written.mock.lastCall?.[0];
		written.mockRestore();
		expect(last).toContain("theme=dark");
		expect(last).not.toContain("expires");
	});
});
