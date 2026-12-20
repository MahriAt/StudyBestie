namespace StudyBestie
{
    partial class HomeControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.btnNotes = new System.Windows.Forms.Button();
            this.btnTimer = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(38, 32);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(519, 383);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button3
            // 
            this.button3.Image = global::StudyBestie.Properties.Resources.music_note_2_50dp_FCA19D_FILL0_wght400_GRAD0_opsz48;
            this.button3.Location = new System.Drawing.Point(580, 54);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 58);
            this.button3.TabIndex = 2;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnNotes
            // 
            this.btnNotes.Image = global::StudyBestie.Properties.Resources.stylus_note_50dp_FCA19D_FILL0_wght400_GRAD0_opsz48;
            this.btnNotes.Location = new System.Drawing.Point(580, 214);
            this.btnNotes.Name = "btnNotes";
            this.btnNotes.Size = new System.Drawing.Size(75, 66);
            this.btnNotes.TabIndex = 1;
            this.btnNotes.UseVisualStyleBackColor = true;
            this.btnNotes.Click += new System.EventHandler(this.btnNotes_Click);
            // 
            // btnTimer
            // 
            this.btnTimer.Image = global::StudyBestie.Properties.Resources.timer_50dp_FCA19D_FILL0_wght400_GRAD0_opsz48;
            this.btnTimer.Location = new System.Drawing.Point(580, 136);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.Size = new System.Drawing.Size(75, 61);
            this.btnTimer.TabIndex = 0;
            this.btnTimer.UseVisualStyleBackColor = true;
            this.btnTimer.Click += new System.EventHandler(this.btnTimer_Click);
            // 
            // HomeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnNotes);
            this.Controls.Add(this.btnTimer);
            this.Name = "HomeControl";
            this.Size = new System.Drawing.Size(702, 456);
            this.Load += new System.EventHandler(this.HomeControl_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTimer;
        private System.Windows.Forms.Button btnNotes;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panel1;
    }
}
