import {Alpine as AlpineType} from 'alpinejs'
import {loggerPlugin} from "../components/logger/logger";
import {fieldPlugin} from "../components/field/field";
import {packViewPlugin} from "../components/packView";
import {errorsDialogPlugin} from "../components/errorsDialog/errorsDialog";
import {customSizesAppPlugin} from "./customSizes";

export function customSizesPlugin(Alpine: AlpineType) {
	Alpine.plugin(fieldPlugin);
	Alpine.plugin(loggerPlugin);
	Alpine.plugin(customSizesAppPlugin);
	Alpine.plugin(packViewPlugin);
	Alpine.plugin(errorsDialogPlugin);
}
