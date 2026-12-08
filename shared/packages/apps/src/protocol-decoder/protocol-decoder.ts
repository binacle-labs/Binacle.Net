import type { Alpine as AlpineType } from "alpinejs";

import { defineComponent } from "../shared/define-component";
import { ViPaqSerializer } from "@binacle/vipaq";
import { DecodedPackingResult } from "./decoded-packing-result";
import { sampleData, SampleData } from "./sample-data";

const SAVED_RESULTS_KEY = "ProtocolDecoderSavedResults";

// Bump when the ViPaq wire changes. "2" is the rebuilt wire (PROTOCOL.md). Anything without a matching
// version, the old bare array of tokens included, cannot be decoded and is discarded on load.
const CURRENT_SCHEMA_VERSION = 2;

interface SavedResults {
	version: number;
	results: string[];
}

export function protocolDecoderAppPlugin(Alpine: AlpineType) {
	Alpine.data("protocolDecoderApp", protocolDecoderApp);
}

export const protocolDecoderApp = defineComponent(() => ({
	model: {
		result: null as string | null,
	},
	results: [] as DecodedPackingResult[],
	selectedResult: null as DecodedPackingResult | null,
	samples: sampleData as SampleData[],
	// What went wrong with the string in the box. It reads beside the box, not in a dialog.
	status: "",
	init() {
		this.loadSavedResults().forEach((encodedResult) => {
			const data = Uint8Array.from(atob(encodedResult), (x) => x.charCodeAt(0));
			ViPaqSerializer.deserialize(data)
				.then((result) => {
					const decodedResult = new DecodedPackingResult(encodedResult, result.bin, result.items);
					this.results.push(decodedResult);
					if (this.results.length === 1) {
						this.selectResult(decodedResult);
					}
				})
				.catch((error) => {
					this.$dispatch("error-occurred", ["Your saved results could not be read.", error]);
				});
		});
	},
	// Only reads tokens carrying the current schema version. Anything else is discarded and the user is told
	// once.
	loadSavedResults(): string[] {
		const raw = localStorage.getItem(SAVED_RESULTS_KEY);
		if (!raw) {
			return [];
		}

		try {
			const parsed = JSON.parse(raw) as Partial<SavedResults>;
			if (parsed?.version === CURRENT_SCHEMA_VERSION && Array.isArray(parsed.results)) {
				return parsed.results;
			}
		} catch {
			// not valid JSON, fall through and treat as stale
		}

		this.$dispatch("error-occurred", [
			"Your saved results were cleared: the packing token format changed and the old saved tokens can no longer be decoded.",
		]);
		localStorage.removeItem(SAVED_RESULTS_KEY);
		return [];
	},
	// Persists the current tokens under the current schema version.
	saveResults() {
		const payload: SavedResults = {
			version: CURRENT_SCHEMA_VERSION,
			results: this.results.map((r) => r.encodedResult),
		};
		localStorage.setItem(SAVED_RESULTS_KEY, JSON.stringify(payload));
	},
	addResult() {
		this.status = "";
		if (!this.model.result) {
			this.status = "Paste a ViPaq string first.";
			return;
		}

		const found = this.results.find((x) => x.encodedResult === this.model.result);
		if (found) {
			this.status = "This string is already in the list.";
			return;
		}

		try {
			const data = Uint8Array.from(atob(this.model.result), (x) => x.charCodeAt(0));

			ViPaqSerializer.deserialize(data)
				.then((result) => {
					const decodedResult = new DecodedPackingResult(this.model.result!, result.bin, result.items);

					this.$logger.info("[Binacle] ViPaq data", result);
					this.results.push(decodedResult);
					this.selectResult(decodedResult);
					this.model.result = null;
					this.saveResults();
				})
				.catch((error) => this.failToDecode(error));
		} catch (error) {
			this.failToDecode(error);
		}
	},
	failToDecode(error: unknown) {
		this.$logger.error("[Binacle] Error deserializing ViPaq data", error);
		this.status = "This is not a ViPaq string, or part of it is missing.";
	},
	isSelected(result: DecodedPackingResult): boolean {
		return this.selectedResult === result;
	},
	selectResult(result: DecodedPackingResult | null) {
		this.selectedResult = result;
		this.$dispatch("update-scene", async () => {
			return result;
		});
	},
	deleteResult(result: DecodedPackingResult) {
		const isSelected = this.isSelected(result);
		const index = this.results.indexOf(result);
		if (index !== -1) {
			this.results.splice(index, 1);
			this.saveResults();
			if (isSelected) {
				this.selectResult(this.results.length > 0 ? this.results[0] : null);
			}
		}
	},
	resultBinSizeText(result: DecodedPackingResult) {
		return `${result.bin.length} x ${result.bin.width} x ${result.bin.height}`;
	},
	resultItemCountText(result: DecodedPackingResult) {
		return result.items.length === 1 ? "1 item" : `${result.items.length} items`;
	},
	// Two decimals, as on Custom Sizes.
	resultBinFillText(result: DecodedPackingResult) {
		return `${result.packedBinVolumeShare().toFixed(2)}% full`;
	},
}));
