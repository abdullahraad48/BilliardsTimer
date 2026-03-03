namespace PoolGame
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrlPoolGame3 = new PoolGame.ctrlPoolGame();
            this.ctrlPoolGame4 = new PoolGame.ctrlPoolGame();
            this.ctrlPoolGame2 = new PoolGame.ctrlPoolGame();
            this.ctrlPoolGame1 = new PoolGame.ctrlPoolGame();
            this.SuspendLayout();
            // 
            // ctrlPoolGame3
            // 
            this.ctrlPoolGame3.BackColor = System.Drawing.Color.Black;
            this.ctrlPoolGame3.HourlyRate = 10F;
            this.ctrlPoolGame3.Location = new System.Drawing.Point(429, 320);
            this.ctrlPoolGame3.Name = "ctrlPoolGame3";
            this.ctrlPoolGame3.PlayerName = "Player";
            this.ctrlPoolGame3.Size = new System.Drawing.Size(429, 321);
            this.ctrlPoolGame3.TabelName = "Tabel";
            this.ctrlPoolGame3.TabIndex = 3;
            this.ctrlPoolGame3.OnTabelComplete += new System.EventHandler<PoolGame.ctrlPoolGame.TabelCompleteEventArgs>(this.ctrlPoolGame1_OnTabelComplete_1);
            // 
            // ctrlPoolGame4
            // 
            this.ctrlPoolGame4.BackColor = System.Drawing.Color.Black;
            this.ctrlPoolGame4.HourlyRate = 10F;
            this.ctrlPoolGame4.Location = new System.Drawing.Point(-2, 320);
            this.ctrlPoolGame4.Name = "ctrlPoolGame4";
            this.ctrlPoolGame4.PlayerName = "Player";
            this.ctrlPoolGame4.Size = new System.Drawing.Size(429, 321);
            this.ctrlPoolGame4.TabelName = "Tabel";
            this.ctrlPoolGame4.TabIndex = 2;
            this.ctrlPoolGame4.OnTabelComplete += new System.EventHandler<PoolGame.ctrlPoolGame.TabelCompleteEventArgs>(this.ctrlPoolGame1_OnTabelComplete_1);
            // 
            // ctrlPoolGame2
            // 
            this.ctrlPoolGame2.BackColor = System.Drawing.Color.Black;
            this.ctrlPoolGame2.HourlyRate = 10F;
            this.ctrlPoolGame2.Location = new System.Drawing.Point(429, 3);
            this.ctrlPoolGame2.Name = "ctrlPoolGame2";
            this.ctrlPoolGame2.PlayerName = "Player";
            this.ctrlPoolGame2.Size = new System.Drawing.Size(429, 321);
            this.ctrlPoolGame2.TabelName = "Tabel";
            this.ctrlPoolGame2.TabIndex = 1;
            this.ctrlPoolGame2.OnTabelComplete += new System.EventHandler<PoolGame.ctrlPoolGame.TabelCompleteEventArgs>(this.ctrlPoolGame1_OnTabelComplete_1);
            // 
            // ctrlPoolGame1
            // 
            this.ctrlPoolGame1.BackColor = System.Drawing.Color.Black;
            this.ctrlPoolGame1.HourlyRate = 10F;
            this.ctrlPoolGame1.Location = new System.Drawing.Point(-2, 3);
            this.ctrlPoolGame1.Name = "ctrlPoolGame1";
            this.ctrlPoolGame1.PlayerName = "Player";
            this.ctrlPoolGame1.Size = new System.Drawing.Size(429, 321);
            this.ctrlPoolGame1.TabelName = "Tabel";
            this.ctrlPoolGame1.TabIndex = 0;
            this.ctrlPoolGame1.OnTabelComplete += new System.EventHandler<PoolGame.ctrlPoolGame.TabelCompleteEventArgs>(this.ctrlPoolGame1_OnTabelComplete_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 653);
            this.Controls.Add(this.ctrlPoolGame3);
            this.Controls.Add(this.ctrlPoolGame4);
            this.Controls.Add(this.ctrlPoolGame2);
            this.Controls.Add(this.ctrlPoolGame1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "BilliardsTimer";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlPoolGame ctrlPoolGame1;
        private ctrlPoolGame ctrlPoolGame2;
        private ctrlPoolGame ctrlPoolGame3;
        private ctrlPoolGame ctrlPoolGame4;
    }
}

