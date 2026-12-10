// No C# test of its own. The vectors depend on it, so TS pins it here: every header round-trips through
// parse and format, and a malformed label is rejected.
import { parseHeader, formatHeader } from "../src/header-notation";
import { headerBytesCases } from "./providers/header-bytes-cases";

describe("header notation", () => {
	test.each(headerBytesCases)("$notation round-trips through parse/format", ({ notation, header }) => {
		expect(formatHeader(header)).toBe(notation);
		expect(parseHeader(notation)).toEqual(header);
	});

	describe("rejects a malformed notation", () => {
		test.each([
			{ name: "too few tokens", notation: "v1_raw_row_8_8" },
			{ name: "unknown version", notation: "v2_raw_row_8_8_8" },
			{ name: "unknown compression", notation: "v1_zip_row_8_8_8" },
			{ name: "unknown layout", notation: "v1_raw_diag_8_8_8" },
			{ name: "reserved width", notation: "v1_raw_row_8_8_32" },
		])("$name", ({ notation }) => {
			expect(() => parseHeader(notation)).toThrow();
		});
	});
});
