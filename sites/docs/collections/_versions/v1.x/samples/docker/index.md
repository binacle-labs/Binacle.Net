---
title: Docker
description: >-
  Docker Compose samples for Binacle.Net: a minimal setup, a full deployment with every module on, and
  one with only the UI module.
nav:
  order: 1
  parent: Samples
  icon: 🐳
---

This section provides sample configurations to run Binacle.Net with Docker Compose, 
showcasing different features and modules. 
You can choose the setup that fits your needs, from basic API functionality to full-featured setups with UI and Service modules.

## 1️⃣ Minimal setup
This sample demonstrates a minimal Docker Compose setup for Binacle.Net with essential features.

- Basic API functionality
- Lightweight configuration for easy setup and testing

Visit the [Minimal setup]({% vlink /samples/docker/minimal-setup/index.md %}) for more details.

## 2️⃣ Full deployment
Run Binacle.Net with all features enabled for a complete experience.

- Full-featured Binacle.Net setup
- UI module for interactive demos
- Service module with Azurite as a local storage provider
- Customizable bin configurations via `Presets.json`
- OpenTelemetry integration for monitoring
- Aspire Dashboard for observability

Visit the [Full deployment]({% vlink /samples/docker/full-deployment/index.md %}) for more details.

## 3️⃣ UI module only
A sample focused on running Binacle.Net with just the UI module enabled, ideal for interactive demos or visual testing.

- UI module for interactive demos
- Customizable bin configurations via `Presets.json`

Visit the [UI module only]({% vlink /samples/docker/ui-module-only/index.md %}) for more details.

