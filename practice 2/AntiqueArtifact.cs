using practice_2.MagicShop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace practice_2
{
    public class AntiqueArtifact : Artifact
    {
        public int Age { get; set; }
        public string OriginRealm { get; set; }

        public override string Serialize()
        {
            return $"[Antique] #{Id} {Name}, Power={PowerLevel}, Rarity={Rarity}, " +
                   $"Age={Age}, Realm={OriginRealm}";
        }
    }
}
