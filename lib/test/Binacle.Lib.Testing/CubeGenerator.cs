using Binacle.Data.Helpers;

namespace Binacle.Lib.Testing;

public static class CubeGenerator
{
    public static Scenario GetBaseline()
    {
        return new Scenario
        {
            Name = "CubeBaseline",
            Bin = ScenarioBin.FromCompactString("60x40x10"),
            Metrics = ScenarioMetricsHelper.ParseFromCompactString("24000 24000 192 100.00"),
            Items = [ScenarioItem.FromCompactString("5x5x5 [192]")]
        };
    }
}
