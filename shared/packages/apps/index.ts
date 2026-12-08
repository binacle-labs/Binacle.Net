// The two declaration files add the Alpine global, its $logger magic and _x_fieldPrefix. Nothing else imports
// them, so without these lines a host never loads them and each of those reports as a missing property.
import type {} from "./src/types/global";
import type {} from "./src/types/alpine";

export { everydayItemsPlugin } from "./src/everyday-items/plugin";
export { curlCommand } from "./src/custom-sizes/curl-command";
export type { SentRequest } from "./src/custom-sizes/custom-sizes";
export { customSizesPlugin } from "./src/custom-sizes/plugin";
export { protocolDecoderPlugin } from "./src/protocol-decoder/plugin";
