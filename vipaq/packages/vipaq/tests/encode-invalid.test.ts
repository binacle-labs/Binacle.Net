// ports C#: EncodeInvalidTests
// (bin, items) inputs the serializer must reject end-to-end. serialize is async, so use rejects.toThrow().
import { ViPaqSerializer } from "../src/vipaq-serializer";
import { encodeInvalidCases } from "./providers/encode-invalid";

describe("serialize rejects invalid input", () => {
	test.each(encodeInvalidCases)("$name", async ({ bin, items }) => {
		await expect(ViPaqSerializer.serialize(bin, items)).rejects.toThrow();
	});
});
