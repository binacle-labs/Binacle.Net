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
| **v1**     | **full bin, one type** | **1,126.832 μs** |  **28.5327 μs** | **1.5640 μs** | **3.9063** |  **37.21 KB** |
|        |                    |              |             |           |        |           |
| **v1**     | **small order**        |     **7.950 μs** |   **0.5513 μs** | **0.0302 μs** | **0.5951** |   **4.92 KB** |
|        |                    |              |             |           |        |           |
| **v1**     | **typical container**  |   **337.444 μs** |  **10.4969 μs** | **0.5754 μs** | **2.9297** |  **27.18 KB** |
|        |                    |              |             |           |        |           |
| **v1**     | **many item types**    | **1,046.241 μs** | **103.3986 μs** | **5.6676 μs** | **3.9063** |  **41.21 KB** |
