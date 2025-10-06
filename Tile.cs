using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
     public  abstract class Tile
    {
        public Position position;
       
       
        public int X
        {
            get { return position.getX(); } // accesors for x int
        }
        public int Y
        {
            get { return position.GetY(); } // accesor for y int
        }
       

        public Tile(Position position) //  set the postion of tile
        {
            this.position = position;
        }
        public abstract char Display{ get; } // gets display char in order for it to be overidden later
      
    }
}
