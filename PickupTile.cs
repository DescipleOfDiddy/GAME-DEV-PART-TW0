using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
   public abstract class PickupTile : Tile
    {
        public PickupTile(Position pos): base(pos)
        {

        }
        public abstract void ApplyEffect(CharacterTile target);
        
        
    }
}
