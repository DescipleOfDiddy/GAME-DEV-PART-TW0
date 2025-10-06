using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
    public abstract class EnemyTile : CharacterTile
    {
        public EnemyTile(Position position, int Hp, int Ap, int MaxHp) : base(position, Hp, Ap, MaxHp)
        {

        }
        public abstract bool GetMove(out Tile target);

        public abstract CharacterTile[] GetTargets();
    }

}
