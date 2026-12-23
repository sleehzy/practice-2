using practice_2.MagicShop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace practice_2
{
    public class ModernArtifact : Artifact
    {
        public double TechLevel { get; set; }
        public string Manufacturer { get; set; }

        public override string Serialize()
        {
            return $"[Modern] #{Id} {Name}, Power={PowerLevel}, Rarity={Rarity}, " +
                   $"Tech={TechLevel}, Made by {Manufacturer}";
        }
    }
}
