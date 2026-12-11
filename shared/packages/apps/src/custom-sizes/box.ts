import { ErrorCollection } from "./error-collection";

// Null is a field not filled in yet: a row added by hand starts blank.
export class Box {
	static minAllowedDimension = 1;
	static maxAllowedDimension = 65535;

	public length: number | null;
	public width: number | null;
	public height: number | null;

	constructor(length: number | null, width: number | null, height: number | null) {
		this.length = length;
		this.width = width;
		this.height = height;
	}

	public get size(): string {
		return `${this.length}x${this.width}x${this.height}`;
	}

	isFieldValid(fieldName: string): boolean {
		const errors = this.errorState;
		if (fieldName) {
			return !errors.hasError(fieldName);
		}
		return true;
	}

	hasErrors(): boolean {
		const errors = this.errorState;
		return errors.hasErrors();
	}

	get allErrorMessages(): string[] {
		const errors = this.errorState;
		return errors.errorMessages;
	}

	// `field` is the property the input binds to; `label` starts the message.
	getDimensions() {
		return [
			{ field: "length", label: "Length", raw: this.length as unknown, value: Number(this.length) },
			{ field: "width", label: "Width", raw: this.width as unknown, value: Number(this.width) },
			{ field: "height", label: "Height", raw: this.height as unknown, value: Number(this.height) },
		];
	}

	get errorState(): ErrorCollection {
		const errors = new ErrorCollection();

		const dimensions = this.getDimensions();

		dimensions.forEach(({ field, label, raw, value }) => {
			// Number("") and Number(null) are 0, so a blank field would read as out of range.
			if (raw === null || raw === undefined || String(raw).trim() === "") {
				errors.push(field, `Enter the ${field}`);
				return;
			}

			if (Number.isNaN(value)) {
				errors.push(field, `${label} must be a number`);
			}

			if (!Number.isInteger(value)) {
				errors.push(field, `${label} must be an integer`);
			}

			if (value < Box.minAllowedDimension || value > Box.maxAllowedDimension) {
				errors.push(
					field,
					`${label} must be between ${Box.minAllowedDimension} and ${Box.maxAllowedDimension}`,
				);
			}
		});

		return errors;
	}
}
