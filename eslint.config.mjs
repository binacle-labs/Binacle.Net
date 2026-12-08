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
		// The jest, webpack and gulp configs are CommonJS run by Node.
		files: ["**/*.js"],
		languageOptions: { sourceType: "commonjs", globals: globals.node },
		rules: { "@typescript-eslint/no-require-imports": "off" },
	},
);
