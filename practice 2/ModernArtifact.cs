using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_2
{
    public class ModernArtifact : Artifact
    {
        public double TechLevel { get; set; }
        public string Manufacturer { get; set; } = string.Empty;

        public override string Serialize()
        {
            return $"ModernArtifact: Id={Id}, Name={Name}, Power={PowerLevel}, " +
                   $"Rarity={Rarity}, TechLevel={TechLevel}, Manufacturer={Manufacturer}";
        }
    }
}
