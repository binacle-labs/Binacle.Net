import { Alpine as AlpineType } from "alpinejs";

export class Logger {
	private readonly enabled: boolean;
	private readonly logger: Console;
	constructor(enabled: boolean, console: Console = globalThis.console) {
		this.enabled = enabled;
		this.logger = console;
	}
	info(...args: unknown[]) {
		if (this.enabled) {
			this.logger.info(...args);
		}
	}
	log(...args: unknown[]) {
		if (this.enabled) {
			this.logger.log(...args);
		}
	}
	warn(...args: unknown[]) {
		if (this.enabled) {
			this.logger.warn(...args);
		}
	}
	error(...args: unknown[]) {
		if (this.enabled) {
			this.logger.error(...args);
		}
	}
}

export function loggerPlugin(Alpine: AlpineType) {
	Alpine.magic("logger", function () {
		return new Logger(true);
	});
}
