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
| **v1**     | **full bin, one type** |    **15.103 μs** |   **9.5388 μs** |  **0.5229 μs** | **4.2114** | **0.3052** |  **34.49 KB** |
|        |                    |              |             |            |        |        |           |
| **v1**     | **small order**        |     **1.880 μs** |   **0.2197 μs** |  **0.0120 μs** | **0.6905** | **0.0038** |   **5.65 KB** |
|        |                    |              |             |            |        |        |           |
| **v1**     | **typical container**  |    **63.425 μs** |  **16.4779 μs** |  **0.9032 μs** | **3.7842** | **0.1221** |   **31.7 KB** |
|        |                    |              |             |            |        |        |           |
| **v1**     | **many item types**    | **2,504.509 μs** | **337.2105 μs** | **18.4836 μs** | **7.8125** |      **-** |  **83.28 KB** |
