// The two declaration files add the Alpine global, its $logger magic and _x_fieldPrefix. Nothing imports
// them, so without these references a host never loads them and each of those reports as a missing property.
/// <reference path="./src/types/global.d.ts" />
/// <reference path="./src/types/alpine.d.ts" />

export { everydayItemsPlugin } from "./src/everyday-items/plugin";
export { curlCommand } from "./src/custom-sizes/curl-command";
export type { SentRequest } from "./src/custom-sizes/custom-sizes";
export { customSizesPlugin } from "./src/custom-sizes/plugin";
export { protocolDecoderPlugin } from "./src/protocol-decoder/plugin";
