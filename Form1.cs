using System.Drawing.Text;

namespace Summative_Game_Project
{
    public partial class Form1 : Form
    {
        private GameEngine EngineObj;

        public Form1()

        {

            InitializeComponent();
            EngineObj = new GameEngine(10 , 3);
           // UpdateDisplay();
            this.KeyPreview = true;
            //this.KeyDown +=  Form1_keyDown;
            UpdateDisplay();
        }


        private void Form1_keyDown(object sender, KeyEventArgs e)
        {
            bool moved = false;
            bool actionTaken = false;
            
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
            if (e.KeyCode == Keys.Up)
            {
                 actionTaken = EngineObj.TriggerAttack(Direction.Up);
            }
            else if (e.KeyCode == Keys.Down)
            {
                actionTaken = EngineObj.TriggerAttack(Direction.Down);

            }
            else if (e.KeyCode == Keys.Left)
            {
                actionTaken = EngineObj.TriggerAttack(Direction.Left);
            }
            else if (e.KeyCode == Keys.Right)
            {
                actionTaken = EngineObj.TriggerAttack(Direction.Right);
            }
            if (actionTaken)
            {
                UpdateDisplay();
            }


        }
             private void UpdateDisplay()
        {
            lblDisplay.Text = EngineObj.ToString();
            HpLbl.Text = EngineObj.herostats;
        }
    }
     
    }

