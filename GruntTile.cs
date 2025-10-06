using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    class GruntTile : EnemyTile
    {
        private static Random rand = new Random();
        //constructor
        public GruntTile(Position position) : base(position ,10,1,10)
        {
           
        }
        public override char Display
        {
            get
            {
                if (isDead)
                {
                    return 'X';
                }
                else
                {
                    return 'G';
                }
            }
        }
        public override bool GetMove(out Tile moveTile)
        {
            int emptyCount = 0;

            for (int i = 0; i < charVision.Length; i++)
            {
                Tile tile = charVision[i];
                if (tile != null && tile is EmptyTile)
                {
                    emptyCount++;
                }

            }
            if (emptyCount == 0)
            {
                moveTile = null;
                return false;
            }
            Tile[] emptyTiles = new Tile[emptyCount];
            int index = 0;
            for (int i = 0; i < charVision.Length; i++)
            {
                Tile tile = charVision[i];
                if (tile != null && tile is EmptyTile)
                {
                    emptyTiles[index] = tile;
                    index++;
                }
            }
            int choice = rand.Next(emptyTiles.Length);
            moveTile = emptyTiles[choice];
             return true;
            
            
        }
        public override CharacterTile[] GetTargets()
        {
            int heroCount = 0;
            for (int i = 0; i < charVision.Length; i++) 
            {
                Tile tile = charVision[i];
                if (tile != null && tile is HeroTile)
                {
                    heroCount++;
                }
            }
            if (heroCount == 0)
            {
                return new CharacterTile[0];
            }
            CharacterTile[] targets = new CharacterTile[heroCount];
            int index = 0;
            for(int i =0; i < charVision.Length; i++)
            {
                Tile tile = charVision[i];
                if (tile != null && tile is HeroTile)
                {
                    targets[index] = (CharacterTile)tile;
                    index++;
                }
                
            }
            return targets;
        }
    }
}
