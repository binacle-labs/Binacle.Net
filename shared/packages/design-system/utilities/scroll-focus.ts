const SCROLLERS = "[data-code-block] > pre:not([data-wrap]), .doc__table-scroll, .bit-diagram";

function mark(box: HTMLElement): void {
	if (box.scrollWidth > box.clientWidth) {
		box.tabIndex = 0;
	} else {
		box.removeAttribute("tabindex");
	}
}

// A box that scrolls sideways takes Tab, so the keyboard can scroll it. One that fits stays out of the Tab order.
export function initScrollFocus(): void {
	const boxes = Array.from(document.querySelectorAll<HTMLElement>(SCROLLERS));
	if (!boxes.length) {
		return;
	}
	const markAll = (): void => boxes.forEach(mark);
	markAll();
	window.addEventListener("load", markAll);
	window.addEventListener("resize", markAll);
}
