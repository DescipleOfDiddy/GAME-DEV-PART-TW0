using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    public class Level
    {
        private Tile[,] TileArr;
        private EnemyTile[] Enemies;
        private PickupTile[] pickups;
        private int Width;
        private int Height;
        private Random rand = new Random();
        private HeroTile hero;
        private ExitTile exit;

        public Tile[,] GetTileArr
        {
            get { return TileArr; }
        }
        public HeroTile GetHero
        {
            get { return hero; }
        }
        public ExitTile GetExit
        {
            get { return exit; }
        }
        public EnemyTile[] GetEnemies
        {
            get { return Enemies; }

        }
        public PickupTile[] GetPickups
        {
            get { return pickups; }
        }

        public int GetWidth
        {
            get { return Width; }
        }
        public int GetHeight
        {
            get { return Height; }
        }


        // game object enums
        public enum TileType
        {
            Empty,
            Wall,
            Hero,
            Exit,
            Enemy,
            Pickup
        }


        public Level(int Width, int Height, int NumEnimies,int numPickups, HeroTile existiinghero = null)
        {
            this.Width = Width;

            this.Height = Height;


            TileArr = new Tile[Width, Height];
            InitializeTiles();
            // places hero
            if(existiinghero != null )
            hero = existiinghero;

            Position heroPos = GetRandomPosition();
            Tile heroTile = CreateTile(TileType.Hero, heroPos, hero);
            hero = (HeroTile)heroTile;
            TileArr[heroPos.getX(), heroPos.GetY()] = heroTile;


            // place exit
            Position exitpos = GetRandomPosition();
            Tile exitTile = CreateTile(TileType.Exit, exitpos);
            exit = (ExitTile)exitTile;
            TileArr[exitpos.getX(), exitpos.GetY()] = exitTile;
            // PLACE ENEMIES
            Enemies = new EnemyTile[NumEnimies];
            for (int i = 0; i < NumEnimies; i++)
            {
                Position enempos = GetRandomPosition();
                Tile enemytile = CreateTile(TileType.Enemy, enempos);
                Enemies[i] = (EnemyTile)enemytile;
                TileArr[enempos.getX(), enempos.GetY()] = enemytile;
            }
            // places pickups
            pickups = new PickupTile[numPickups];
            for (int i = 0; i < numPickups; i++)
            {
                Position pickuppos = GetRandomPosition();
                Tile pickuptile = CreateTile(TileType.Pickup, pickuppos);
                pickups[i] = (PickupTile)pickuptile;
                TileArr[pickuppos.getX(), pickuppos.GetY()] = pickuptile;
            }
        }


        private Tile CreateTile(TileType TypeOfTyle, Position position, HeroTile existinghero = null)
        {
            Tile tile = null; ;
            switch (TypeOfTyle)
            {
                case TileType.Empty:
                    tile = new EmptyTile(position);
                    break;
                case TileType.Wall:
                    tile = new WallTile(position);
                    break;
                case TileType.Hero:
                    if (existinghero == null)
                    {
                        return new HeroTile(position);
                    }
                    else
                    {
                        existinghero.position = position;
                        return
                        existinghero;
                    }
                    break;
                case TileType.Exit:
                    tile = new ExitTile(position);
                    break;
                case TileType.Enemy:
                    tile = new GruntTile(position);
                    break;
                case TileType.Pickup:
                    tile = new HealthPickupTile(position);
                    break;
                default:
                    throw new ArgumentException("upnsopurted tile type");
            }

            TileArr[position.getX(), position.GetY()] = tile;
            return tile;
        }



        private Tile CreateTile(TileType TypeOfTyle, int x, int y)
        {
            Position position = new Position(x, y);
            return CreateTile(TypeOfTyle, position);

        }
        private void InitializeTiles() // SETS UP  TILE 
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    //  CreateTile(TileType.Empty, x, y);

                    if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                    {
                        CreateTile(TileType.Wall, x, y);
                    }
                    else
                    {
                        CreateTile(TileType.Empty, x, y);
                    }


                }
            }
        }
        private Position GetRandomPosition()
        {
            Position pos = null;
            int x, y;

            while (true)
            {
                x = rand.Next(1, Width - 1);
                y = rand.Next(1, Height - 1);
                if (TileArr[x, y] is EmptyTile)
                {
                    return new Position(x, y);

                }

            }
            return pos;

        }
        public override string ToString() // PUTS THE CONTENTS OF THE LEVEL INTO ONE LONG STRING
        {
            var levelBuilder = new System.Text.StringBuilder();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    levelBuilder.Append(TileArr[x, y].Display);
                }
                levelBuilder.Append("\n");
            }
            return levelBuilder.ToString();
        }

        public void SwopTiles(Position a, Position b)
        {
            // Store references to title
            Tile Temp = TileArr[a.getX(), a.GetY()];
            TileArr[a.getX(), a.GetY()] = TileArr[b.getX(), b.GetY()];
            TileArr[b.getX(), b.GetY()] = Temp;
            // swap them
            TileArr[a.getX(), a.GetY()].position = a;
            TileArr[b.getX(), b.GetY()].position = b;





        }
        public void ReplaceTile(Position pos, Tile newtile)
        {
            TileArr[pos.getX(), pos.GetY()] = newtile;
          
        }
        public void UpdateVission()
        {
            hero?.UpdateVision(this);
            if (hero != null)
            {
                for (int i = 0; i < Enemies.Length; i++)
                {
                    Enemies[i]?.UpdateVision(this);
                }
            }


        }
    }
}
