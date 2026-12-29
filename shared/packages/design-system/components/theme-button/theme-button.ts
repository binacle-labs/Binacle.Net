import { ThemeSwitcherButtonElement, optionsFromDocument } from "theme-switcher";

// The settings come from the page, so the button and the pre-paint script cannot disagree.
export function initThemeButton(): void {
	const settings = optionsFromDocument();
	// No expires is a session cookie: the choice is forgotten when the browser closes. A number is days.
	ThemeSwitcherButtonElement.configure({ ...settings, cookie: { ...settings.cookie, expires: undefined } });
	customElements.define("theme-switcher", ThemeSwitcherButtonElement);
}
