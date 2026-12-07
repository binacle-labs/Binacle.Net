---
title: Logging
description: >-
  Binacle.Net logs with Serilog to the console and to daily NDJSON files. The supported settings, log levels,
  and where the files are written.
nav:
  parent: Diagnostics module
  order: 1
  icon: 📜
---

Binacle.Net logs with Serilog, to the console and to one file a day.

The image ships Serilog's Console and File sinks. Any other sink needs its own package, which the image does
not have, so stay with the settings below.

## ⚙️ Default logging behavior
Out of the box, every line goes to both places.

## 📟 Console logging
✅ Each line is written to the console as it happens, so `docker logs` shows it.

## 📁 File logging
✅ One file a day in `/app/data/logs/`, named by its date, one JSON object per line:

```text
yyyyMMdd.ndjson
```

⏳ Retention:
- The newest 7 files are kept; older ones are deleted.
- Nothing needs cleaning up by hand.

## 🛠️ Configuration
The settings live in `Serilog.json`. The default:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning",
        "Azure.Core": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "theme": "Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console",
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} <s:{SourceContext}>{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "data/logs/.ndjson",
          "formatter": "Serilog.Formatting.Compact.RenderedCompactJsonFormatter, Serilog.Formatting.Compact",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 7
        }
      }
    ],
    "Enrich": [
      "FromLogContext",
      "WithMachineName",
      "WithProcessId",
      "WithThreadId"
    ],
    "Properties": {
      "Application": "Binacle.Net"
    }
  }
}
```

To change one, add a `Serilog.Production.json` holding only what changes.

- 📁 **Location**: `/app/Config_Files/DiagnosticsModule`
- 📌 **Full path**: `/app/Config_Files/DiagnosticsModule/Serilog.Production.json`

The [Configuration]({% vlink /configuration/index.md %}#%EF%B8%8F-overriding-configuration) page has every
way to override a setting.

> A wrong Serilog setting can stop the app from starting. Change the logging only when you need to, and one
> setting at a time.
{: .block-warning}

## 📡 Sent over OpenTelemetry {#sent-over-opentelemetry}

With [OpenTelemetry]({% vlink /configuration/diagnostics-module/open-telemetry/index.md %}) on, every log event
is also sent there, after the levels above have filtered it. The OTLP `Logging` switch turns this off for OTLP.

- **The body is the finished message**, with the values and the trace id as attributes. Before 3.2.0 it was the
  template, such as `pack single_bin completed in {OperationDurationMs}ms`.
- **Text values appear in quotes**, as Serilog renders them: `Now listening on: "https://localhost:7194"`. The
  console shows them without quotes.

## ⏱️ Per-operation line

Each fit or pack logs a line such as `pack single_bin completed in 12.3ms`. Since 3.2.0 it is logged at Debug, so
at the default level it does not show in the console, the log file or OpenTelemetry. The span and the
`binacle.packing.operation.duration` metric carry the same time. To see it again, add this override:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Override": {
        "Binacle.Net.Telemetry": "Debug"
      }
    }
  }
}
```

`OperationDurationMs` stays in milliseconds.

---

## 📖 Going further

Serilog's own docs cover the rest:
- 📖 [Configuration Basics](https://github.com/serilog/serilog/wiki/Configuration-Basics)
- 📖 [Serilog Settings Configuration](https://github.com/serilog/serilog-settings-configuration)
