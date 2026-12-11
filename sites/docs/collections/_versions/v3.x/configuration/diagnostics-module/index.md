---
title: Diagnostics module
description: >-
  The Diagnostics module is always on: logging by default, health checks, OpenTelemetry and packing logs on
  request. Where its config files live.
nav:
  parent: Configuration
  order: 2
  icon: 📊
---

The Diagnostics module is what tells you how Binacle.Net is doing: logging, health checks, packing logs and
OpenTelemetry.

- It is always on and cannot be turned off.
- Logging runs out of the box.
- The other three are off until you turn them on.

## ⚙️ Configuration
Its files live in `/app/Config_Files/DiagnosticsModule`.

### 📑 Directory structure
```text
app
└── Config_Files
    └── DiagnosticsModule
        ├── HealthChecks.json
        ├── OpenTelemetry.json
        ├── PackingLogs.json
        └── Serilog.json
```

## 🛠️ Logging
Serilog, to the console and to one file a day. The
[Logging]({% vlink /configuration/diagnostics-module/logging.md %}) page has the settings.

## 🩺 Health checks
One path a load balancer or a monitor can call to ask whether Binacle.Net is up. The
[Health checks]({% vlink /configuration/diagnostics-module/health-checks.md %}) page has the settings.

## 📦 Packing logs
Every fit and pack request written to a file, with its result, for you to read with your own tools. The
[Packing logs]({% vlink /configuration/diagnostics-module/packing-logs.md %}) page has the settings.

## 📊 OpenTelemetry
Traces, metrics and logs sent to the backend you already watch. The
[OpenTelemetry]({% vlink /configuration/diagnostics-module/open-telemetry/index.md %}) page has the settings.
