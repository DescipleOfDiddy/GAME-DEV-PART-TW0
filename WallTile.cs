using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
   public class WallTile : Tile
    {
        public WallTile(Position position) : base(position) // constructor for wall tile class
        {
        }


        public override char Display //overides display char with ■ symbol"
        {
            get { return '■'; }
        }
    }
}
