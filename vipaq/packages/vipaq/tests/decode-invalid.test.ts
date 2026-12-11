// ports C#: DecodeInvalidTests

import { ViPaqSerializer } from "../src/vipaq-serializer";
import { decodeInvalidCases } from "./providers/decode-invalid";

describe("decode rejects invalid blobs", () => {
	test.each(decodeInvalidCases)("$name", async ({ blob }) => {
		await expect(ViPaqSerializer.deserialize(new Uint8Array(blob))).rejects.toThrow();
	});
});
