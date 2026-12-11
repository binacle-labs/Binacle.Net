// three ships OrbitControls as ESM only, which jest cannot load. No test builds one.
export class OrbitControls {
	update() {
		// Empty on purpose.
	}

	dispose() {
		// Empty on purpose.
	}
}
