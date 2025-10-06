namespace Summative_Game_Project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDisplay = new Label();
            HpLbl = new Label();
            SuspendLayout();
            // 
            // lblDisplay
            // 
            lblDisplay.Anchor = AnchorStyles.None;
            lblDisplay.AutoSize = true;
            lblDisplay.BorderStyle = BorderStyle.FixedSingle;
            lblDisplay.Font = new Font("Courier New", 12F);
            lblDisplay.Location = new Point(270, 9);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(84, 24);
            lblDisplay.TabIndex = 0;
            lblDisplay.Text = "label1";
            // 
            // HpLbl
            // 
            HpLbl.AutoSize = true;
            HpLbl.Location = new Point(683, 37);
            HpLbl.Name = "HpLbl";
            HpLbl.Size = new Size(50, 20);
            HpLbl.TabIndex = 1;
            HpLbl.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(HpLbl);
            Controls.Add(lblDisplay);
            Name = "Form1";
            Text = "Form1";
            KeyDown += Form1_keyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDisplay;
        private Label HpLbl;
    }
}
