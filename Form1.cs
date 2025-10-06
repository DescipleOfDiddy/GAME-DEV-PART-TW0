using System.Drawing.Text;

namespace Summative_Game_Project
{
    public partial class Form1 : Form
    {
        private GameEngine EngineObj;

        public Form1()

        {

            InitializeComponent();
            EngineObj = new GameEngine(10);
            UpdateDisplay();
            this.KeyPreview = true;
            //this.KeyDown +=  Form1_keyDown;
            UpdateDisplay();
        }


        private void Form1_keyDown(object sender, KeyEventArgs e)
        {
            bool moved = false;
            
            if (e.KeyCode == Keys.W)
            {
            moved = EngineObj.TriggerMovement(Direction.Up);
            }
            else if (e.KeyCode == Keys.S)
            {
               moved = EngineObj.TriggerMovement(Direction.Down);

            }
            else if (e.KeyCode == Keys.A)
            {
              moved =  EngineObj.TriggerMovement(Direction.Left);
            }
            else if (e.KeyCode == Keys.D)
            {
             moved =   EngineObj.TriggerMovement(Direction.Right);
            }
            if (moved)
            {
                UpdateDisplay();
            }
        }
             private void UpdateDisplay()
        {
            lblDisplay.Text = EngineObj.ToString();
        }
    }
     
    }

