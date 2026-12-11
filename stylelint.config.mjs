/** @type {import("stylelint").Config} */
export default {
	extends: ["stylelint-config-standard-scss"],
	ignoreFiles: ["assets/lib/**", "sites/admin/css/admin.css"],
	rules: {
		// BEM: block, then an optional __element and --modifier, each in kebab-case.
		"selector-class-pattern": [
			"^[a-z][a-z0-9]*(-[a-z0-9]+)*(__[a-z0-9]+(-[a-z0-9]+)*)?(--[a-z0-9]+(-[a-z0-9]+)*)?$",
			{ message: (selector) => `Expected class selector "${selector}" to be BEM: block__element--modifier` },
		],
		// A class built with &__x or &--x cannot be found by searching for its name.
		"scss/selector-no-union-class-name": true,
		// No build step adds prefixes, so the ones older Safari and Firefox need are written by hand.
		"property-no-vendor-prefix": [
			true,
			{
				ignoreProperties: [
					"-webkit-text-size-adjust",
					"-webkit-appearance",
					"-moz-appearance",
					"-webkit-backdrop-filter",
					"-webkit-mask",
				],
			},
		],
	},
};
