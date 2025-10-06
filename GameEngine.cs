using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
  public  class GameEngine
    {
        public Level curlvl;
        private int NoOfLvls;
        private Random Roll ;
        HeroTile hero;
        private Gamestate curState;
        private int curlvlnum = 1;
        private int succesfullHeroMoves = 0;
        

        private const int MIN_SIZE = 10;
        private const int MAX_SIZE = 20;
        public Gamestate GetCurState
        {
            get { return curState; }
        }
        public string herostats 
        {
            get
            {
                if (hero != null)
                {
                    return "HP:" + hero.Hp;
                }
                return "no hero";
            }
        }


        public GameEngine(int NoOfLvls , int numEnemies)
        {
            this.NoOfLvls = NoOfLvls;
            Roll = new Random();
            curlvlnum = 1;
           loadLevel();
           

        }
        public void loadLevel(HeroTile existingHero = null)
        {
            int width = Roll.Next(MIN_SIZE, MAX_SIZE + 1);
            int height = Roll.Next(MIN_SIZE, MAX_SIZE + 1);
            curlvl = new Level(width, height, curlvlnum, 1,existingHero );
            hero = curlvl.GetHero;
            if (hero != null)
            {
                hero.UpdateVision(curlvl);
            }
            curState = Gamestate.inProgress;


        }
        public void Nextlvl() // MOVES THE GAME TO THE NEXT LEVEL
        {
            curlvlnum++;
            HeroTile saveHero = hero;
            if (hero != null)  // CHECKS IF THERE IS A HERO ON SCREEN
            {
                hero = saveHero;
                hero.UpdateVision(curlvl);
              
            }
            if (curlvlnum > NoOfLvls) // ENDS THE GAME IF CURRENT LEVEL EXCEEDS THE TOTAL NUMBER OF LEVELS
            {
                curState = Gamestate.complete;
            }
            loadLevel(hero);
        }

        public bool TriggerMovement(Direction direction)
        {
            if (curState == Gamestate.Gameover) return false;
            bool moved = MoveHero(direction);
            if (moved)
            {
                succesfullHeroMoves++;

                if (succesfullHeroMoves % 2 == 0)
                {
                    MoveEnemies();
                }
                curlvl.UpdateVission();
            }
            return moved;
        }
        private bool MoveHero(Direction direction) // METHOD TO CHECK IF HERO CAN MOVE
        {
        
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
    

            if (targetTile is PickupTile pickup)
            {
                pickup.ApplyEffect(hero);
                curlvl.ReplaceTile(targetTile.position, new EmptyTile(targetTile.position));
                curlvl.SwopTiles(hero.position, targetTile.position);
                curlvl.UpdateVission();
                return true;
            }
            if (targetTile is EmptyTile)
            {
                curlvl.SwopTiles(hero.position, targetTile.position);
                hero.UpdateVision(curlvl);

                return true;
            }
           
            return false;
        }
       
        private void MoveEnemies()
        {
            EnemyTile[] enemies = curlvl.GetEnemies;

            if (enemies == null)
            {
                return;
            }

            for (int i = 0; i < enemies.Length; i++)
            {
                EnemyTile enemy = enemies[i];

                if (enemy == null || enemy.isDead)
                {
                    continue; // skip dead enemies
                }

                Tile moveTile;
                bool canMove = enemy.GetMove(out moveTile);

                if (canMove && moveTile != null)
                {
                    curlvl.SwopTiles(enemy.position, moveTile.position);
                }
            }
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
                return "games over lol you suck";
            }
            return "you shouldnt see this";
                
        }

        private bool HeroAttack(Direction direction)
        {
            if (hero == null || hero.charVision == null || hero.charVision.Length < 4)
            {
                return false;
            }
            int pos = Convert.ToInt32(direction);
            Tile targetTile = hero.charVision[pos];
            if(targetTile == null)
            {
                return false;
            }
            if(targetTile is CharacterTile characterTarget)
            {
                hero.Attact(characterTarget);
                return true;
            }
            return false;
        }
        public bool TriggerAttack(Direction direction)
        {
            if (curState == Gamestate.Gameover) return false;
            bool heroAttacked = HeroAttack(direction);
            if (heroAttacked)
            {
                EnemyAttack();
                
            }
            if (hero != null && hero.isDead)
            {
                curState = Gamestate.Gameover;
            }
            return heroAttacked;





        }
        private void EnemyAttack()
        {
            if (curlvl == null|| curlvl.GetEnemies == null)
            {
                return;
            }
            foreach (EnemyTile enemy in curlvl.GetEnemies)
            {
                if (enemy == null|| enemy.isDead)
                {

                    continue;
                }
                CharacterTile[] targets = enemy.GetTargets();
                if (targets != null)
                {
                   foreach(CharacterTile target in targets)
                    {
                        if (target != null)
                        {
                            enemy.Attact(target);
                        }
                   }   
                }
            }

        }
    }
}
