import path from "node:path";
import { includeIgnoreFile } from "@eslint/compat";
import { defineConfig } from "eslint/config";
import js from "@eslint/js";
import globals from "globals";
import tseslint from "typescript-eslint";

export default defineConfig(
	includeIgnoreFile(path.join(import.meta.dirname, ".gitignore")),
	{ ignores: ["shared/packages/apps/src/custom-sizes/sample-data.ts", "assets/lib/"] },
	js.configs.recommended,
	tseslint.configs.recommended,
	{
		// A leading underscore, or a field taken out beside ...rest, marks a name unused on purpose.
		rules: {
			"@typescript-eslint/no-unused-vars": [
				"error",
				{
					argsIgnorePattern: "^_",
					varsIgnorePattern: "^_",
					caughtErrorsIgnorePattern: "^_",
					destructuredArrayIgnorePattern: "^_",
					ignoreRestSiblings: true,
				},
			],
		},
	},
	{
		// The jest, webpack and gulp configs are CommonJS run by Node.
		files: ["**/*.js"],
		languageOptions: { sourceType: "commonjs", globals: globals.node },
		rules: { "@typescript-eslint/no-require-imports": "off" },
	},
);
