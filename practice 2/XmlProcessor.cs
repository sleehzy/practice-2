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
                    Console.Error.WriteLine($"XML-файл не найден: {filePath}");
                    return new List<AntiqueArtifact>();
                }

                var serializer = new XmlSerializer(
                    typeof(List<AntiqueArtifact>),
                    new XmlRootAttribute("ArrayOfAntiqueArtifact"));

                using var reader = new StreamReader(filePath);
                var result = (List<AntiqueArtifact>?)serializer.Deserialize(reader);
                return result ?? new List<AntiqueArtifact>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка загрузки XML: {ex.Message}");
                return new List<AntiqueArtifact>();
            }
        }

        public void SaveData(List<AntiqueArtifact> data, string filePath)
        {
            try
            {
                var serializer = new XmlSerializer(
                    typeof(List<AntiqueArtifact>),
                    new XmlRootAttribute("ArrayOfAntiqueArtifact"));

                using var writer = new StreamWriter(filePath);
                serializer.Serialize(writer, data);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Ошибка сохранения XML: {ex.Message}");
            }
        }
    }
}
