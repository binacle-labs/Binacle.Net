```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  short  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=short  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method | ScenarioName       | Mean         | Error       | StdDev    | Gen0   | Allocated |
|------- |------------------- |-------------:|------------:|----------:|-------:|----------:|
| **v1**     | **full bin, one type** | **1,127.568 μs** |  **32.1437 μs** | **1.7619 μs** | **3.9063** |   **37.1 KB** |
|        |                    |              |             |           |        |           |
| **v1**     | **small order**        |     **7.733 μs** |   **0.9939 μs** | **0.0545 μs** | **0.5798** |   **4.81 KB** |
|        |                    |              |             |           |        |           |
| **v1**     | **typical container**  | **1,103.193 μs** |  **85.4901 μs** | **4.6860 μs** | **1.9531** |  **28.48 KB** |
|        |                    |              |             |           |        |           |
| **v1**     | **many item types**    | **3,353.086 μs** | **173.9481 μs** | **9.5347 μs** | **3.9063** |  **41.59 KB** |
