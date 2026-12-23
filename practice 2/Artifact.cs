
using Newtonsoft.Json;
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
    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }
    namespace MagicShop
    {
        
        

        // XmlInclude нужен, чтобы XmlSerializer умел сериализовать наследников
        // как список базового класса (полиморфная коллекция)
        [XmlInclude(typeof(AntiqueArtifact))]
        [XmlInclude(typeof(ModernArtifact))]
        [XmlInclude(typeof(LegendaryArtifact))]
        public abstract class Artifact : IExportable
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int PowerLevel { get; set; }
            public Rarity Rarity { get; set; }

            // Абстрактный метод — каждый наследник печатает своё описание
            public abstract string Serialize();

            // Экспорт одного артефакта в JSON (Newtonsoft)
            public string ExportToJson()
            {
                return JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
            }

            // Экспорт одного артефакта в XML
            public string ExportToXml()
            {
                var serializer = new XmlSerializer(this.GetType());
                using (var sw = new StringWriter())
                {
                    serializer.Serialize(sw, this);
                    return sw.ToString();
                }
            }
        }
    }
}
