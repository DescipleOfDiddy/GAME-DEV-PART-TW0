using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    public class HealthPickupTile : PickupTile
    {
        public HealthPickupTile(Position pos) : base(pos)
        {
        }
        public override void ApplyEffect(CharacterTile target)
        {
            if (target != null)
            {
                target.Heal(10);
            }
        }
        public override char Display
        {
            get { return '+'; }
        }
    }
}

