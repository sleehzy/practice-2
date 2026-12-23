using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace practice_2
{
    public class XmlProcessor : IDataProcessor<AntiqueArtifact>
    {
        public List<AntiqueArtifact> LoadData(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Файл не найден: {filePath}");
                    return new List<AntiqueArtifact>();
                }

                var serializer = new XmlSerializer(typeof(List<AntiqueArtifact>));
                using (var reader = new StreamReader(filePath))
                {
                    var result = serializer.Deserialize(reader) as List<AntiqueArtifact>;
                    return result ?? new List<AntiqueArtifact>();
                }
            }
            catch (Exception ex)
            {
                // Ловим всё: неверный формат XML, битые данные и т.д.
                Console.WriteLine($"Ошибка загрузки XML ({filePath}): {ex.Message}");
                return new List<AntiqueArtifact>();
            }
        }

        public void SaveData(List<AntiqueArtifact> data, string filePath)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(List<AntiqueArtifact>));
                using (var writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, data);
                }
                Console.WriteLine($"XML сохранён: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения XML: {ex.Message}");
            }
        }
    }
}
