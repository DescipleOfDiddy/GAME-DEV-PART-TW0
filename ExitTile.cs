namespace Summative_Game_Project
{
    class ExitTile : Tile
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
