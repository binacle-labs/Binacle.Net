---
description: The Kubernetes sample may not be able to write to its data volume, because the image runs as a non-root user and the deployment sets no fsGroup.
state: idea
waits-on: "nobody - it is an idea. Not checked on a cluster"
horizon: undecided
paths: ["samples/kubernetes/**"]
---

# The Kubernetes sample's data volume

The image runs as `$APP_UID` (1654) and its `Dockerfile` hands `/app/data` to that user. The Kubernetes
sample mounts a persistent volume claim over `/app/data`, which hides that folder. A volume the provisioner
creates owned by root is then not writable by the app, and `binacle-deployment.yaml` sets no
`securityContext.fsGroup` to fix it.

Not checked on a cluster. On Docker the same mismatch stops Service on start.
