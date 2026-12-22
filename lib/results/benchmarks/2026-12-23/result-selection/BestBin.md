```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  default : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=default  

```
| Method | ScenarioName           | Mean      | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|------- |----------------------- |----------:|----------:|----------:|------:|-------:|----------:|------------:|
| **v1**     | **one full winner**        | **32.129 ns** | **0.1648 ns** | **0.1376 ns** |  **1.00** | **0.0249** |     **208 B** |        **1.00** |
| v2     | one full winner        |  6.235 ns | 0.1581 ns | 0.2851 ns |  0.19 | 0.0029 |      24 B |        0.12 |
|        |                        |           |           |           |       |        |           |             |
| **v1**     | **all full, fullest wins** | **37.783 ns** | **0.1588 ns** | **0.1326 ns** |  **1.00** | **0.0249** |     **208 B** |        **1.00** |
| v2     | all full, fullest wins |  6.021 ns | 0.0755 ns | 0.0630 ns |  0.16 | 0.0029 |      24 B |        0.12 |
|        |                        |           |           |           |       |        |           |             |
| **v1**     | **all partial**            | **52.913 ns** | **0.1327 ns** | **0.1242 ns** |  **1.00** | **0.0401** |     **336 B** |        **1.00** |
| v2     | all partial            |  6.074 ns | 0.0498 ns | 0.0442 ns |  0.11 | 0.0029 |      24 B |        0.07 |
|        |                        |           |           |           |       |        |           |             |
| **v1**     | **20 bins, half full**     | **88.773 ns** | **0.2847 ns** | **0.2378 ns** |  **1.00** | **0.0248** |     **208 B** |        **1.00** |
| v2     | 20 bins, half full     | 24.008 ns | 0.2070 ns | 0.1936 ns |  0.27 | 0.0029 |      24 B |        0.12 |
