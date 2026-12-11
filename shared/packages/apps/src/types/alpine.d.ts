import { Logger } from "../components/logger/logger";
import type { Alpine as AlpineType } from "alpinejs";

declare module "alpinejs" {
	// Merging needs Alpine's own type parameter, used or not.
	// eslint-disable-next-line @typescript-eslint/no-unused-vars
	interface Magics<T> {
		$logger: Logger;
	}

	interface XAttributes {
		_x_fieldPrefix?: string;
	}
}

export { AlpineType };
