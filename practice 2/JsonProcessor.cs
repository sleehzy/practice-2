
using Newtonsoft.Json;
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
        public List<ModernArtifact> LoadData(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Файл не найден: {filePath}");
                    return new List<ModernArtifact>();
                }

                string json = File.ReadAllText(filePath);
                var result = JsonConvert.DeserializeObject<List<ModernArtifact>>(json);
                return result ?? new List<ModernArtifact>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки JSON ({filePath}): {ex.Message}");
                return new List<ModernArtifact>();
            }
        }

        public void SaveData(List<ModernArtifact> data, string filePath)
        {
            try
            {
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(filePath, json);
                Console.WriteLine($"JSON сохранён: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения JSON: {ex.Message}");
            }
        }
    }
}
