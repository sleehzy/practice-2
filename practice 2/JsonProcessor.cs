
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace practice_2
{
    public class JsonProcessor : IDataProcessor<ModernArtifact>
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.Default
        };

        public List<ModernArtifact> LoadData(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"JSON-файл не найден: {filePath}");
                    return new List<ModernArtifact>();
                }

                string json = File.ReadAllText(filePath);
                var result = JsonSerializer.Deserialize<List<ModernArtifact>>(json, Options);
                return result ?? new List<ModernArtifact>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка загрузки JSON: {ex.Message}");
                return new List<ModernArtifact>();
            }
        }

        public void SaveData(List<ModernArtifact> data, string filePath)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, Options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка сохранения JSON: {ex.Message}");
            }
        }
    }
}
