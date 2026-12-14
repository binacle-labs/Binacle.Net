```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  short  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=short  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method | ScenarioName       | Mean          | Error         | StdDev     | Gen0   | Gen1   | Allocated |
|------- |------------------- |--------------:|--------------:|-----------:|-------:|-------:|----------:|
| **v1**     | **full bin, one type** |     **14.393 μs** |     **1.9857 μs** |  **0.1088 μs** | **4.1962** | **0.3204** |  **34.38 KB** |
|        |                    |               |               |            |        |        |           |
| **v1**     | **small order**        |      **1.804 μs** |     **0.1536 μs** |  **0.0084 μs** | **0.6771** | **0.0038** |   **5.54 KB** |
|        |                    |               |               |            |        |        |           |
| **v1**     | **typical container**  |    **217.198 μs** |     **8.9402 μs** |  **0.4900 μs** | **4.1504** |      **-** |  **33.97 KB** |
|        |                    |               |               |            |        |        |           |
| **v1**     | **many item types**    | **12,828.549 μs** | **1,015.5072 μs** | **55.6634 μs** |      **-** |      **-** |  **83.64 KB** |
