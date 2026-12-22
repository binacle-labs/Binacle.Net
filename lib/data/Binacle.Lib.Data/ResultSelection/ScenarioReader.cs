using System.Text.Json;

namespace Binacle.Lib.Data.ResultSelection;

internal static class ScenarioReader
{ 
    private class ReadScenario
    {
        public string? Name { get; set; }
        public string? ExpectedResult{ get; set; }
        public Dictionary<string, string>? Results { get; set; }
        public Dictionary<string, decimal>? Costs { get; set; }
    }

    public static List<Scenario> ReadScenarios(Stream stream)
    {
        var resultScenarios = new List<Scenario>();
        using (var sr = new StreamReader(stream))
        {
            var readScenarios = JsonSerializer.Deserialize<List<ReadScenario>>(sr.ReadToEnd());
            if(readScenarios is null)
            {
                return resultScenarios;
            }

            foreach (var readScenario in readScenarios)
            {
                if (string.IsNullOrWhiteSpace(readScenario.Name))
                {
                    throw new ArgumentNullException("No name found in scenario");
                }
                if(string.IsNullOrWhiteSpace(readScenario.ExpectedResult))
                {
                    throw new ArgumentNullException("No expected result found in scenario");
                }

                if (readScenario.Results is null || readScenario.Results.Count < 1)
                {
                    throw new ArgumentNullException("No results found in scenario");
                }
             
                if (!readScenario.Results.ContainsKey(readScenario.ExpectedResult))
                {
                    throw new ArgumentException($"Expected result '{readScenario.ExpectedResult}' is not found in results");
                }

                if (readScenario.Costs is not null && !readScenario.Costs.Keys.ToHashSet().SetEquals(readScenario.Results.Keys))
                {
                    throw new ArgumentException($"Costs and results do not name the same bins in '{readScenario.Name}'");
                }

                var resultScenario = Scenario.Create(
                    readScenario.Name,
                    readScenario.ExpectedResult,
                    readScenario.Results,
                    readScenario.Costs
                );

                resultScenarios.Add(resultScenario);
            }
        }

        return resultScenarios;
    }
}
