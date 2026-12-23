using practice_2.MagicShop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace practice_2
{
    public class LegendaryArtifact : Artifact
    {
        public string CurseDescription { get; set; }
        public bool IsCursed { get; set; }

        public override string Serialize()
        {
            return $"[Legendary] #{Id} {Name}, Power={PowerLevel}, Rarity={Rarity}, " +
                   $"Cursed={IsCursed}, Curse={CurseDescription}";
        }
    }
}
