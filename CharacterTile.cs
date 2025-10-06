using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
  public abstract class CharacterTile : Tile
    {
        public int Hp;
        public int MaxHp;
        private int Ap;
        public Tile[] charVision;

        public CharacterTile(Position position, int Hp,int Ap , int MaxHp):base(position)
        {
            this.Hp = Hp;
            this.MaxHp = MaxHp;
            this.Ap = Ap;
            charVision = new Tile[4];

        } 
        
        public  void UpdateVision(Level level)
        {
            int X = position.getX();
            int Y = position.GetY();
            // Ensure X and Y are within bounds
            if (X < 0 || X >= level.GetWidth || Y < 0 || Y >= level.GetHeight)
            {
                // Out of bounds, clear vision
                for (int i = 0; i < charVision.Length; i++)
                    charVision[i] = null;
                return;
            }

            //LEFT
            if (Y - 1 >= 0) // MAKES SURE WALL ISNT HIT 
            {
                charVision[Convert.ToInt32(Direction.Left)] = level.GetTileArr[X, Y - 1]; 

            }
            else
            {
                charVision[Convert.ToInt32(Direction.Left)] = null;
            }
            //RIGHT
            if(Y + 1 < level.GetHeight)
            {
                charVision[Convert.ToInt32(Direction.Right)] = level.GetTileArr[X, Y + 1];
            }
            else
            {
                charVision[Convert.ToInt32(Direction.Right)] = null;
            }
            //DOWN
            if (X - 1 >= 0)
            {
                charVision[Convert.ToInt32(Direction.Down)] = level.GetTileArr[X-1,Y];

            }
            else
            {
                charVision[Convert.ToInt32(Direction.Down)] = null;
            }
            //UP
            if (X + 1 < level.GetWidth)
            {
                charVision[Convert.ToInt32(Direction.Up)] = level.GetTileArr[X +1, Y];
            }
            else
            {
                charVision[Convert.ToInt32(Direction.Up)] = null;
            }
            
          
        }
        public void TakeDamage(int Dam)
        {
            Hp -= Dam;
            if(Hp < 0)
            {
                Hp = 0;
            }
        }
        public void Attact(CharacterTile target)
        {
            target.TakeDamage(Ap);
        }
        public bool isDead
        {
            get
            {
                if(Hp > 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        public void Heal(int amount)
        {
            Hp += amount;
            if(Hp > MaxHp)
            {
                Hp = MaxHp;
            }
        }
    }
}
