namespace SnakeGame
{
    partial class Form1
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Timer për lojën
        /// </summary>
        private System.Windows.Forms.Timer gameTimer;

        /// <summary>
        /// Game Over panel dhe kontrolla
        /// </summary>
        private System.Windows.Forms.Panel pnlGameOver;
        private System.Windows.Forms.Label lblGameOver;
        private System.Windows.Forms.Label lblFinalScore;
        private System.Windows.Forms.Button btnRestart;

        /// <summary>
        /// Clean up any resources being used.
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

        private void InitializeComponent()
        {   
            this.components = new System.ComponentModel.Container();

            // Timer
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.gameTimer.Interval = 150;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);

            // Game Over Panel
            this.pnlGameOver = new System.Windows.Forms.Panel();
            this.pnlGameOver.BackColor = System.Drawing.Color.FromArgb(180, 0, 0, 0);
            this.pnlGameOver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGameOver.Visible = false;
              
            // Labels dhe Button
            this.lblGameOver = new System.Windows.Forms.Label();
            this.lblFinalScore = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();

            // lblGameOver
            this.lblGameOver.Text = "GAME OVER";
            this.lblGameOver.ForeColor = System.Drawing.Color.Red;
            this.lblGameOver.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold);
            this.lblGameOver.AutoSize = true;
            this.lblGameOver.Location = new System.Drawing.Point(150, 150);

            // lblFinalScore
            this.lblFinalScore.Text = "Score: 0";
            this.lblFinalScore.ForeColor = System.Drawing.Color.White;
            this.lblFinalScore.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblFinalScore.AutoSize = true;
            this.lblFinalScore.Location = new System.Drawing.Point(220, 250);

            // btnRestart
            this.btnRestart.Text = "Restart";
            this.btnRestart.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.btnRestart.Size = new System.Drawing.Size(150, 50);
            this.btnRestart.Location = new System.Drawing.Point(225, 320);
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);

            //// Shto kontrolla në panel
            this.pnlGameOver.Controls.Add(this.lblGameOver);
            this.pnlGameOver.Controls.Add(this.lblFinalScore);
            this.pnlGameOver.Controls.Add(this.btnRestart);

            //// Form1
            this.ClientSize = new System.Drawing.Size(1000, 1000);
            this.Controls.Add(this.pnlGameOver);
            this.BackColor = System.Drawing.Color.Black;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Snake Game 🐍";
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        #endregion
    }
}