---
title: Kubernetes Minimal
menu_title: Minimal
description: >-
  A minimal Kubernetes deployment of Binacle.Net: deployment, service, a presets ConfigMap and a PVC for logs.
  Four manifests to download and apply.
nav:
  order: 1
  parent: Kubernetes
  icon: 1️⃣
---

A minimal deployment of Binacle.Net on a Kubernetes cluster you already have.

## 🛠️ Prerequisites
- A Kubernetes cluster running.
- One or more online shops in it, usually behind an ingress controller.
- Binacle.Net will run in the same cluster, reachable only from inside it.
- `kubectl` set up for that cluster.

## 📥 Download the files
- [`binacle-deployment.yaml`]({% vlink /samples/kubernetes/minimal/binacle-deployment.yaml %}){:download="" target="_blank"}
- [`binacle-net-service.yaml`]({% vlink /samples/kubernetes/minimal/binacle-net-service.yaml %}){:download="" target="_blank"}
- [`binacle-presets-configmap.yaml`]({% vlink /samples/kubernetes/minimal/binacle-presets-configmap.yaml %}){:download="" target="_blank"}
- [`binacle-pvc.yaml`]({% vlink /samples/kubernetes/minimal/binacle-pvc.yaml %}){:download="" target="_blank"}

## ✏️ Change this first
Edit the JSON in `binacle-presets-configmap.yaml` and replace the example bins with your own. Until you do, the
answers describe someone else's packaging.

> `binacle-pvc.yaml` assumes your cluster has dynamic provisioning enabled.
> Otherwise you will need to create a matching PersistentVolume.
{:.block-note}

> **The CPU and memory values in `binacle-deployment.yaml` are a starting point.**
> Measure your own load and adjust them. There is deliberately no CPU limit: packing is CPU bound, and a limit
> throttles a request mid-solve rather than letting it finish and free the CPU.
{:.block-note}

## 🚀 Run it
Apply the files:
```bash
kubectl apply -f binacle-pvc.yaml
kubectl apply -f binacle-presets-configmap.yaml
kubectl apply -f binacle-deployment.yaml
kubectl apply -f binacle-net-service.yaml
```

It starts the API with the presets from the ConfigMap, a persistent volume for the logs, and a ClusterIP
Service that only the cluster can reach.

## 🌐 Reach the API
Once the deployment is running, other services in the same cluster reach the API on:
```text
http://binacle-net-service:8080/
```

## 🌐 Behind an ingress controller
An ingress controller is a proxy, so the app sees its address rather than the caller's. If you restrict health
checks by IP, or run the Service Module with rate limiting, enable
[Forwarded Headers]({% vlink /configuration/core/forwarded-headers.md %}) as well.

## 📄 Additional resources
- [Kubernetes documentation](https://kubernetes.io/docs/home/)
