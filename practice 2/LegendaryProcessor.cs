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
                    Console.WriteLine($"Файл не найден: {filePath}");
                    return result;
                }

                var lines = File.ReadAllLines(filePath);
                int nextId = 1000; // свой диапазон ID, чтобы не пересекаться с другими файлами

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length != 5)
                    {
                        Console.WriteLine($"Пропущена строка неверного формата: {line}");
                        continue;
                    }

                    try
                    {
                        var artifact = new LegendaryArtifact
                        {
                            Id = nextId++,
                            Name = parts[0].Trim(),
                            PowerLevel = int.Parse(parts[1].Trim()),
                            Rarity = (Rarity)Enum.Parse(typeof(Rarity), parts[2].Trim(), true),
                            CurseDescription = parts[3].Trim(),
                            IsCursed = bool.Parse(parts[4].Trim())
                        };
                        result.Add(artifact);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка разбора строки '{line}': {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения файла ({filePath}): {ex.Message}");
            }

            return result;
        }

        public void SaveData(List<LegendaryArtifact> data, string filePath)
        {
            try
            {
                var lines = data.Select(a =>
                    $"{a.Name}|{a.PowerLevel}|{a.Rarity}|{a.CurseDescription}|{a.IsCursed}");
                File.WriteAllLines(filePath, lines);
                Console.WriteLine($"Текстовый файл сохранён: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }
    }
}
