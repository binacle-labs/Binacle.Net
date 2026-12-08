import { initScrollFocus } from "../../utilities/scroll-focus";

function size(box: HTMLElement, scroll: number, client: number): void {
	Object.defineProperty(box, "scrollWidth", { configurable: true, value: scroll });
	Object.defineProperty(box, "clientWidth", { configurable: true, value: client });
}

function box(selector: string): HTMLElement {
	return document.querySelector(selector) as HTMLElement;
}

beforeEach(() => {
	document.body.innerHTML =
		'<div data-code-block><pre id="code"><code>x</code></pre></div>' +
		'<div data-code-block><pre id="wrapped" data-wrap><code>x</code></pre></div>' +
		'<div class="doc__table-scroll" id="table"></div>' +
		'<div class="bit-diagram" role="img" id="diagram"></div>';
});

test("a box that scrolls sideways takes Tab", () => {
	["#code", "#table", "#diagram"].forEach((id) => size(box(id), 500, 300));
	initScrollFocus();
	["#code", "#table", "#diagram"].forEach((id) => expect(box(id).getAttribute("tabindex")).toBe("0"));
});

test("a box that fits stays out of the Tab order", () => {
	size(box("#code"), 300, 300);
	initScrollFocus();
	expect(box("#code").hasAttribute("tabindex")).toBe(false);
});

test("a wrapped code block is never a Tab stop", () => {
	size(box("#wrapped"), 500, 300);
	initScrollFocus();
	expect(box("#wrapped").hasAttribute("tabindex")).toBe(false);
});

test("a resize that makes a box fit takes it out of the Tab order", () => {
	const code = box("#code");
	size(code, 500, 300);
	initScrollFocus();
	size(code, 300, 300);
	window.dispatchEvent(new Event("resize"));
	expect(code.hasAttribute("tabindex")).toBe(false);
});
