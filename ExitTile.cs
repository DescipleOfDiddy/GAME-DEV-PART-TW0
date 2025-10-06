namespace Summative_Game_Project
{
   public class ExitTile : Tile
    {
        public ExitTile(Position position) : base(position)
        {
        }
        public override char Display
        {
            get { return '#'; }
        }

    }
}
