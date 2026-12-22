```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  default : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=default  

```
| Method | ScenarioName         | Mean      | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------- |--------------------- |----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **v1**     | **one full winner**      |  **3.997 ns** | **0.0261 ns** | **0.0218 ns** |  **1.00** |    **0.01** | **0.0029** |      **24 B** |        **1.00** |
| v2     | one full winner      |  5.939 ns | 0.0334 ns | 0.0296 ns |  1.49 |    0.01 | 0.0029 |      24 B |        1.00 |
|        |                      |           |           |           |       |         |        |           |             |
| **v1**     | **all full, first wins** |  **3.424 ns** | **0.0347 ns** | **0.0325 ns** |  **1.00** |    **0.01** | **0.0029** |      **24 B** |        **1.00** |
| v2     | all full, first wins |  5.902 ns | 0.0273 ns | 0.0255 ns |  1.72 |    0.02 | 0.0029 |      24 B |        1.00 |
|        |                      |           |           |           |       |         |        |           |             |
| **v1**     | **all partial**          | **25.211 ns** | **0.0480 ns** | **0.0401 ns** |  **1.00** |    **0.00** | **0.0181** |     **152 B** |        **1.00** |
| v2     | all partial          |  5.898 ns | 0.0331 ns | 0.0310 ns |  0.23 |    0.00 | 0.0029 |      24 B |        0.16 |
