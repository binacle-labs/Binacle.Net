import { Alpine as AlpineType } from "alpinejs";
import { loggerPlugin } from "../components/logger/logger";
import { packViewPlugin } from "../components/pack-view";
import { errorsDialogPlugin } from "../components/errors-dialog/errors-dialog";
import { everydayItemsAppPlugin } from "./everyday-items";

export function everydayItemsPlugin(Alpine: AlpineType) {
	Alpine.plugin(loggerPlugin);
	Alpine.plugin(packViewPlugin);
	Alpine.plugin(everydayItemsAppPlugin);
	Alpine.plugin(errorsDialogPlugin);
}
