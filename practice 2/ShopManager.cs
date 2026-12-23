
using Newtonsoft.Json;
using practice_2.MagicShop;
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
        private List<Artifact> _artifacts = new List<Artifact>();

        public IReadOnlyList<Artifact> Artifacts => _artifacts;

        // Загрузка из всех источников. Generics используются через IDataProcessor<T>
        public void LoadAllData()
        {
            IDataProcessor<AntiqueArtifact> xmlProcessor = new XmlProcessor();
            IDataProcessor<ModernArtifact> jsonProcessor = new JsonProcessor();
            IDataProcessor<LegendaryArtifact> legendaryProcessor = new LegendaryProcessor();

            _artifacts.Clear();
            _artifacts.AddRange(xmlProcessor.LoadData("antique.xml"));
            _artifacts.AddRange(jsonProcessor.LoadData("modern.json"));
            _artifacts.AddRange(legendaryProcessor.LoadData("legends.txt"));

            Console.WriteLine($"Загружено артефактов: {_artifacts.Count}");
        }

        // LINQ #1: все проклятые артефакты с силой > 50
        public List<Artifact> FindCursedArtifacts()
        {
            return _artifacts
                .OfType<LegendaryArtifact>()
                .Where(a => a.IsCursed && a.PowerLevel > 50)
                .Cast<Artifact>()
                .ToList();
        }

        // LINQ #2: группировка по редкости с подсчётом
        public Dictionary<Rarity, int> GroupByRarity()
        {
            return _artifacts
                .GroupBy(a => a.Rarity)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // LINQ #3: топ-N артефактов по силе
        public List<Artifact> TopByPower(int count)
        {
            return _artifacts
                .OrderByDescending(a => a.PowerLevel)
                .Take(count)
                .ToList();
        }

        // Генерация текстового отчёта
        public void GenerateReport(string filePath = "report.txt")
        {
            try
            {
                using (var writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("=========================================");
                    writer.WriteLine("   ОТЧЁТ МАГИЧЕСКОГО МАГАЗИНА");
                    writer.WriteLine("=========================================");
                    writer.WriteLine($"Дата: {DateTime.Now}");
                    writer.WriteLine($"Всего артефактов: {_artifacts.Count}");
                    writer.WriteLine();

                    writer.WriteLine("Средний уровень силы по редкости:");
                    var avgByRarity = _artifacts
                        .GroupBy(a => a.Rarity)
                        .Select(g => new { Rarity = g.Key, AvgPower = g.Average(a => a.PowerLevel) });

                    foreach (var item in avgByRarity)
                    {
                        writer.WriteLine($"  {item.Rarity,-10} : {item.AvgPower:F2}");
                    }
                    writer.WriteLine();

                    writer.WriteLine("Количество по редкости:");
                    foreach (var kv in GroupByRarity())
                    {
                        writer.WriteLine($"  {kv.Key,-10} : {kv.Value}");
                    }
                    writer.WriteLine();

                    writer.WriteLine("Топ-5 артефактов по силе:");
                    foreach (var a in TopByPower(5))
                    {
                        writer.WriteLine($"  {a.Name} (Power={a.PowerLevel}, {a.Rarity})");
                    }
                }
                Console.WriteLine($"Отчёт сохранён: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании отчёта: {ex.Message}");
            }
        }

        // Экспорт произвольного списка артефактов в JSON и XML.
        // Для JSON используем TypeNameHandling, чтобы потом можно было восстановить типы.
        public void ExportArtifacts(List<Artifact> artifacts, string fileBaseName)
        {
            try
            {
                // --- JSON ---
                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Newtonsoft.Json.Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.All
                };
                string json = JsonConvert.SerializeObject(artifacts, jsonSettings);
                File.WriteAllText(fileBaseName + ".json", json);
                Console.WriteLine($"Экспортировано в JSON: {fileBaseName}.json");

                // --- XML ---
                // Передаём наследников явно, иначе XmlSerializer не сможет
                // сериализовать List<Artifact> как полиморфную коллекцию
                var serializer = new XmlSerializer(
                    typeof(List<Artifact>),
                    new[] { typeof(AntiqueArtifact), typeof(ModernArtifact), typeof(LegendaryArtifact) });

                using (var writer = new StreamWriter(fileBaseName + ".xml"))
                {
                    serializer.Serialize(writer, artifacts);
                }
                Console.WriteLine($"Экспортировано в XML: {fileBaseName}.xml");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка экспорта: {ex.Message}");
            }
        }
    }
}
