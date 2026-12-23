using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_2
{
    public class LegendaryProcessor : IDataProcessor<LegendaryArtifact>
    {
        public List<LegendaryArtifact> LoadData(string filePath)
        {
            var result = new List<LegendaryArtifact>();

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"Текстовый файл не найден: {filePath}");
                    return result;
                }

                var lines = File.ReadAllLines(filePath);
                int autoId = 1;

                foreach (var rawLine in lines)
                {
                    var line = rawLine.Trim();
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('|');
                    if (parts.Length != 5)
                    {
                        Console.Error.WriteLine($"Пропущена строка с неверным форматом: {line}");
                        continue;
                    }

                    if (!int.TryParse(parts[1], out var power) ||
                        !Enum.TryParse<Rarity>(parts[2], true, out var rarity) ||
                        !bool.TryParse(parts[4], out var isCursed))
                    {
                        Console.Error.WriteLine($"Пропущена некорректная строка: {line}");
                        continue;
                    }

                    result.Add(new LegendaryArtifact
                    {
                        Id = autoId++,
                        Name = parts[0].Trim(),
                        PowerLevel = power,
                        Rarity = rarity,
                        CurseDescription = parts[3].Trim(),
                        IsCursed = isCursed
                    });
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка загрузки текстового файла: {ex.Message}");
            }

            return result;
        }

        public void SaveData(List<LegendaryArtifact> data, string filePath)
        {
            try
            {
                var lines = data.Select(a => string.Join("|",
                    a.Name,
                    a.PowerLevel.ToString(CultureInfo.InvariantCulture),
                    a.Rarity.ToString(),
                    a.CurseDescription,
                    a.IsCursed.ToString()));

                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка сохранения текстового файла: {ex.Message}");
            }
        }
    }
}
