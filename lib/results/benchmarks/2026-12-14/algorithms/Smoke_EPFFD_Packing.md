```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  short  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=short  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method | ScenarioName       | Mean         | Error       | StdDev     | Gen0   | Gen1   | Allocated |
|------- |------------------- |-------------:|------------:|-----------:|-------:|-------:|----------:|
| **v1**     | **full bin, one type** |   **242.767 μs** |  **11.6308 μs** |  **0.6375 μs** | **4.1504** | **0.2441** |  **35.65 KB** |
|        |                    |              |             |            |        |        |           |
| **v1**     | **small order**        |     **3.489 μs** |   **0.9383 μs** |  **0.0514 μs** | **0.4997** |      **-** |   **4.11 KB** |
|        |                    |              |             |            |        |        |           |
| **v1**     | **typical container**  |   **346.782 μs** |  **16.2097 μs** |  **0.8885 μs** | **2.9297** |      **-** |  **24.84 KB** |
|        |                    |              |             |            |        |        |           |
| **v1**     | **many item types**    | **2,534.017 μs** | **190.5374 μs** | **10.4440 μs** | **3.9063** |      **-** |  **41.45 KB** |
