import { Bin } from "../../src/custom-sizes/bin";
import { Box } from "../../src/custom-sizes/box";

test("a bin is a box", () => {
	const bin = new Bin(10, 20, 30);

	const isBox = bin instanceof Box;

	expect(isBox).toBe(true);
});

test("a bin carries the box size", () => {
	const bin = new Bin(10, 20, 30);

	const size = bin.size;

	expect(size).toBe("10x20x30");
});

test("a bin carries the box validation", () => {
	const bin = new Bin(10, 20, 0);

	const errors = bin.allErrorMessages;

	expect(errors).toEqual(["Height must be between 1 and 65535"]);
});
