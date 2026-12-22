```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD Ryzen 9 9900X 4.39GHz, 12 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.116
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  default : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=default  

```
| Method | ScenarioName               | Mean      | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|------- |--------------------------- |----------:|----------:|----------:|------:|-------:|----------:|------------:|
| **v1**     | **one full winner**            | **32.179 ns** | **0.1376 ns** | **0.1220 ns** |  **1.00** | **0.0249** |     **208 B** |        **1.00** |
| v2     | one full winner            |  6.906 ns | 0.0478 ns | 0.0447 ns |  0.21 | 0.0029 |      24 B |        0.12 |
|        |                            |           |           |           |       |        |           |             |
| **v1**     | **two full, smallest wins**    | **32.537 ns** | **0.1484 ns** | **0.1388 ns** |  **1.00** | **0.0249** |     **208 B** |        **1.00** |
| v2     | two full, smallest wins    |  7.131 ns | 0.0517 ns | 0.0484 ns |  0.22 | 0.0029 |      24 B |        0.12 |
|        |                            |           |           |           |       |        |           |             |
| **v1**     | **all partial, most wins**     | **73.734 ns** | **0.1482 ns** | **0.1314 ns** |  **1.00** | **0.0631** |     **528 B** |        **1.00** |
| v2     | all partial, most wins     |  7.208 ns | 0.0169 ns | 0.0158 ns |  0.10 | 0.0029 |      24 B |        0.05 |
|        |                            |           |           |           |       |        |           |             |
| **v1**     | **all partial, tie on most**   | **74.504 ns** | **0.3545 ns** | **0.3142 ns** |  **1.00** | **0.0631** |     **528 B** |        **1.00** |
| v2     | all partial, tie on most   |  7.229 ns | 0.0321 ns | 0.0285 ns |  0.10 | 0.0029 |      24 B |        0.05 |
|        |                            |           |           |           |       |        |           |             |
| **v1**     | **partial reads 100**          | **31.426 ns** | **0.1839 ns** | **0.1720 ns** |  **1.00** | **0.0249** |     **208 B** |        **1.00** |
| v2     | partial reads 100          |  6.807 ns | 0.0254 ns | 0.0237 ns |  0.22 | 0.0029 |      24 B |        0.12 |
|        |                            |           |           |           |       |        |           |             |
| **v1**     | **none packed, smallest wins** | **70.883 ns** | **0.2199 ns** | **0.2057 ns** |  **1.00** | **0.0631** |     **528 B** |        **1.00** |
| v2     | none packed, smallest wins |  7.171 ns | 0.0375 ns | 0.0313 ns |  0.10 | 0.0029 |      24 B |        0.05 |
|        |                            |           |           |           |       |        |           |             |
| **v1**     | **20 bins, half full**         | **71.936 ns** | **0.1844 ns** | **0.1539 ns** |  **1.00** | **0.0248** |     **208 B** |        **1.00** |
| v2     | 20 bins, half full         | 32.346 ns | 0.1164 ns | 0.0972 ns |  0.45 | 0.0029 |      24 B |        0.12 |
