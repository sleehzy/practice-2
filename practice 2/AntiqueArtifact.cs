using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace practice_2
{
    [XmlRoot("AntiqueArtifact")]
    public class AntiqueArtifact : Artifact
    {
        public int Age { get; set; }
        public string OriginRealm { get; set; } = string.Empty;

        public override string Serialize()
        {
            return $"AntiqueArtifact: Id={Id}, Name={Name}, Power={PowerLevel}, " +
                   $"Rarity={Rarity}, Age={Age}, OriginRealm={OriginRealm}";
        }
    }
}
