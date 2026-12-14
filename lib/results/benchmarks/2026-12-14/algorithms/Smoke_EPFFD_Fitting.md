```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  short  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=short  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method | ScenarioName       | Mean       | Error      | StdDev    | Gen0   | Gen1   | Allocated |
|------- |------------------- |-----------:|-----------:|----------:|-------:|-------:|----------:|
| **v1**     | **full bin, one type** | **250.140 μs** | **86.7266 μs** | **4.7538 μs** | **3.9063** |      **-** |  **35.76 KB** |
|        |                    |            |            |           |        |        |           |
| **v1**     | **small order**        |   **3.568 μs** |  **0.5211 μs** | **0.0286 μs** | **0.5150** |      **-** |   **4.22 KB** |
|        |                    |            |            |           |        |        |           |
| **v1**     | **typical container**  |  **86.089 μs** | **19.3140 μs** | **1.0587 μs** | **2.8076** | **0.1221** |  **22.97 KB** |
|        |                    |            |            |           |        |        |           |
| **v1**     | **many item types**    | **290.069 μs** | **15.6859 μs** | **0.8598 μs** | **3.9063** |      **-** |  **34.87 KB** |
