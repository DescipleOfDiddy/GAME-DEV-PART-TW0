using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    class EmptyTile : Tile
    {
       
        public override char Display
        {
            get { return '.'; }
        }
        public EmptyTile(Position position) : base(position)
        {

        }

    }
}
