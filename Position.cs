using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    
    public   class Position
    {
        private int X;
        private int Y;
      
    
       public  int getX() //used to get x postion of the tyles
        {
            return X;   
        }
        public int GetY() //used to get y positions of the tile
        {
            return Y;
        }

        public Position(int x, int y) // contructor for position class
        {
            X = x;
            Y = y;

        }

    }
}
