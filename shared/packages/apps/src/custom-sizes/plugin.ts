import { Alpine as AlpineType } from "alpinejs";
import { loggerPlugin } from "../components/logger/logger";
import { fieldPlugin } from "../components/field/field";
import { packViewPlugin } from "../components/pack-view";
import { errorsDialogPlugin } from "../components/errors-dialog/errors-dialog";
import { customSizesAppPlugin } from "./custom-sizes";

export function customSizesPlugin(Alpine: AlpineType) {
	Alpine.plugin(fieldPlugin);
	Alpine.plugin(loggerPlugin);
	Alpine.plugin(customSizesAppPlugin);
	Alpine.plugin(packViewPlugin);
	Alpine.plugin(errorsDialogPlugin);
}
