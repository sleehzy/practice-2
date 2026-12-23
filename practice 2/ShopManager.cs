
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace practice_2
{
    public class ShopManager
    {
        public List<Artifact> Artifacts { get; } = new();

        private readonly XmlProcessor _xmlProcessor = new();
        private readonly JsonProcessor _jsonProcessor = new();
        private readonly LegendaryProcessor _legendaryProcessor = new();

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.Default
        };

        public void LoadAllData(string xmlPath, string jsonPath, string txtPath)
        {
            Artifacts.Clear();

            LoadFromProcessor(_xmlProcessor, xmlPath);
            LoadFromProcessor(_jsonProcessor, jsonPath);
            LoadFromProcessor(_legendaryProcessor, txtPath);
        }

        private void LoadFromProcessor<T>(IDataProcessor<T> processor, string path)
            where T : Artifact
        {
            var loaded = processor.LoadData(path);
            Artifacts.AddRange(loaded.Cast<Artifact>());
        }

        // LINQ: все проклятые артефакты с PowerLevel > 50
        public List<LegendaryArtifact> FindCursedArtifacts()
        {
            return Artifacts
                .OfType<LegendaryArtifact>()
                .Where(a => a.IsCursed && a.PowerLevel > 50)
                .ToList();
        }

        // LINQ: группировка по редкости с подсчетом количества
        public Dictionary<Rarity, int> GroupByRarity()
        {
            return Artifacts
                .GroupBy(a => a.Rarity)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // LINQ: топ-N артефактов по силе
        public List<Artifact> TopByPower(int count)
        {
            return Artifacts
                .OrderByDescending(a => a.PowerLevel)
                .Take(count)
                .ToList();
        }

        public void GenerateReport(string filePath)
        {
            try
            {
                var lines = new List<string>
            {
                "Отчет магического магазина артефактов",
                $"Всего артефактов: {Artifacts.Count}",
                ""
            };

                var groups = Artifacts
                    .GroupBy(a => a.Rarity)
                    .OrderBy(g => g.Key);

                foreach (var group in groups)
                {
                    var avgPower = group.Average(a => a.PowerLevel);
                    lines.Add($"{group.Key}: количество={group.Count()}, " +
                              $"средний PowerLevel={avgPower.ToString("F2", CultureInfo.InvariantCulture)}");
                }

                File.WriteAllLines(filePath, lines);
                Console.WriteLine($"Отчет сохранен: {filePath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка формирования отчета: {ex.Message}");
            }
        }

        public void ExportArtifacts(List<Artifact> artifacts, string jsonPath, string xmlPath)
        {
            // Сериализация JSON
            try
            {
                string json = JsonSerializer.Serialize(artifacts, JsonOptions);
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"JSON экспортирован: {jsonPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка экспорта JSON: {ex.Message}");
            }

            // Сериализация XML
            try
            {
                var serializer = new XmlSerializer(
                    typeof(List<Artifact>),
                    new XmlRootAttribute("Artifacts"));

                using var writer = new StreamWriter(xmlPath);
                serializer.Serialize(writer, artifacts);
                Console.WriteLine($"XML экспортирован: {xmlPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка экспорта XML: {ex.Message}");
            }
        }
    }
}
