using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_2
{
    public class LegendaryArtifact : Artifact
    {
        public string CurseDescription { get; set; } = string.Empty;
        public bool IsCursed { get; set; }

        public override string Serialize()
        {
            return $"LegendaryArtifact: Id={Id}, Name={Name}, Power={PowerLevel}, " +
                   $"Rarity={Rarity}, IsCursed={IsCursed}, Curse={CurseDescription}";
        }
    }
}
