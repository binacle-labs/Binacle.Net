import { Alpine as AlpineType } from "alpinejs";
import { loggerPlugin } from "../components/logger/logger";
import { packViewPlugin } from "../components/pack-view";
import { errorsDialogPlugin } from "../components/errors-dialog/errors-dialog";
import { protocolDecoderAppPlugin } from "./protocol-decoder";
import { samplesPanelPlugin } from "./samples-panel";

export function protocolDecoderPlugin(Alpine: AlpineType) {
	Alpine.plugin(loggerPlugin);
	Alpine.plugin(packViewPlugin);
	Alpine.plugin(protocolDecoderAppPlugin);
	Alpine.plugin(samplesPanelPlugin);
	Alpine.plugin(errorsDialogPlugin);
}
