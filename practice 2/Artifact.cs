
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace practice_2
{
    [XmlInclude(typeof(AntiqueArtifact))]
    [XmlInclude(typeof(ModernArtifact))]
    [XmlInclude(typeof(LegendaryArtifact))]
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
    [JsonDerivedType(typeof(AntiqueArtifact), "AntiqueArtifact")]
    [JsonDerivedType(typeof(ModernArtifact), "ModernArtifact")]
    [JsonDerivedType(typeof(LegendaryArtifact), "LegendaryArtifact")]
    public abstract class Artifact : IExportable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int PowerLevel { get; set; }
        public Rarity Rarity { get; set; }

        protected static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,                        // перенос строк для красоты
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // Name -> name
            PropertyNameCaseInsensitive = true,          // Name = name = NAME
            Encoder = JavaScriptEncoder.Default          // выбор декодера
        };

        public abstract string Serialize();

        public virtual string ExportToJson()
        {
            return JsonSerializer.Serialize(this, GetType(), JsonOptions);
        }

        public virtual string ExportToXml()
        {
            var serializer = new XmlSerializer(
                GetType(),
                new XmlRootAttribute(GetType().Name));

            using var writer = new StringWriter();
            serializer.Serialize(writer, this);
            return writer.ToString();
        }
    }
}
