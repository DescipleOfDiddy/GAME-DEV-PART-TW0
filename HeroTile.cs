using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game_Project
{
 public   class HeroTile : CharacterTile
    {
        public HeroTile(Position position) : base(position, 40, 5, 40)
        {
        }
        public override char Display
        {
            get
            {
                if (isDead == false)
                {
                    return '▼';
                }
                else
                {
                    return 'X';
                }

               
            }

        }
       

    }
}