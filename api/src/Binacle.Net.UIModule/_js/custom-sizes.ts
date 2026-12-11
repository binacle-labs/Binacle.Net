import Alpine from "alpinejs";

import { curlCommand, customSizesPlugin, type SentRequest } from "@binacle/apps";
Alpine.plugin(customSizesPlugin);

// The request behind the results. The component hands over method, path and body; the host is this page's
// origin, because the module always calls the API it is served from.
Alpine.data("requestFold", () => ({
	curl(request: SentRequest | null) {
		if (!request) {
			return "";
		}
		return curlCommand(request, window.location.origin);
	},
}));

Alpine.start();
