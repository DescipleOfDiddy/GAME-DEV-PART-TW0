using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    class GameEngine
    {
        public Level curlvl;
        private int NoOfLvls;
        private Random Roll ;
        HeroTile hero;
        private Gamestate curState;
        private int curlvlnum;

        private const int MIN_SIZE = 10;
        private const int MAX_SIZE = 20;
        public Gamestate GetCurState
        {
            get { return curState; }
        }


        public GameEngine(int NoOfLvls)
        {
            this.NoOfLvls = NoOfLvls;
            Roll = new Random();
            curlvlnum = 1;
            int width = Roll.Next(MIN_SIZE, MAX_SIZE + 1);
            int height = Roll.Next(MIN_SIZE, MAX_SIZE + 1);
            curlvl = new Level(width, height);
            hero = curlvl.GetHero;
            if (hero != null)
            {
                hero.UpdateVision(curlvl);
            }
            
        }
        public void Nextlvl() // MOVES THE GAME TO THE NEXT LEVEL
        {
            curlvlnum++;
            HeroTile saveHero = hero;
            int width = Roll.Next(MIN_SIZE, MAX_SIZE + 1); // SET THE  WIDTH OF THE  NEXTLEVEL
            int height = Roll.Next(MIN_SIZE, MAX_SIZE + 1); // SET THE HEIGHT OF THE NEXTLEVEL
            curlvl = new Level(width, height, saveHero);
            hero = curlvl.GetHero; 
            if (hero != null)  // CHECKS IF THERE IS A HERO ON SCREEN
            {
                hero.UpdateVision(curlvl);
            }
            if (curlvlnum > NoOfLvls) // ENDS THE GAME IF CURRENT LEVEL EXCEEDS THE TOTAL NUMBER OF LEVELS
            {
                curState = Gamestate.complete;
            }
        }

        public bool TriggerMovement(Direction direction)
        {
        return  MoveHero(direction);
        }
        private bool MoveHero(Direction direction) // METHOD TO CHECK IF HERO CAN MOVE
        {
          //  Console.WriteLine("moving in " + direction); DEBUGGING CHECKING IF HERO IS MOVING
            if (hero == null) // CHECKS IF THERES A HERO ON SCREEN
            {
                return false;
            }
            if(curlvl == null) // CHECKS IF THE LEVEL HAS LOADED
            {
                return false;
            }
            int pos = Convert.ToInt32(direction); // INT USED FOR DIRECTION OF USER MOVEMNT
          if(direction == Direction.Up)
            {
                pos = Convert.ToInt32(Direction.Up);
            }
           else if (direction == Direction.Down)
            {
                pos = Convert.ToInt32(Direction.Down);
            }
            else if (direction == Direction.Left)
            {
                pos = Convert.ToInt32(Direction.Left);
            }
            else if (direction == Direction.Right)
            {
                pos = Convert.ToInt32(Direction.Right);
            }

        
            if (hero.charVision == null )
            {
                return false;
            }
            if(hero.charVision.Length < 4)
            {
                return false;
            }

            Tile targetTile = hero.charVision[pos];
            if(targetTile == null )
            {
                return false;
            }
            if(targetTile is ExitTile)
            {
             if(curlvlnum >= NoOfLvls)
                {
                    curState = Gamestate.complete;
                    return false;
                }
                else
                {
                    Nextlvl();
                    return true;

                }
            }
            if(!(targetTile is EmptyTile))
            {
                return false;
            }
            curlvl.SwopTiles(hero.position, targetTile.position);
            hero.UpdateVision(curlvl);
            return true;
        }
       

       
        public override string ToString()
        {

            if(curState == Gamestate.complete)
            {
                return "congrats you finsihed the game";
            }
            else if(curState == Gamestate.inProgress)
            {
                return curlvl.ToString();
            }
            else if(curState == Gamestate.Gameover)
            {
                return "games over lol";
            }
            return "you shouldnt see this";
                
        }
    }
}
