namespace StudyBestie.HomeControllers
{
    partial class TimerControl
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
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupTimerButtons = new System.Windows.Forms.GroupBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.lblTimer = new System.Windows.Forms.Label();
            this.txtTimer = new System.Windows.Forms.TextBox();
            this.txtTimerHours = new System.Windows.Forms.TextBox();
            this.lblSecons = new System.Windows.Forms.Label();
            this.groupTimerButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupTimerButtons
            // 
            this.groupTimerButtons.Controls.Add(this.btnRestart);
            this.groupTimerButtons.Controls.Add(this.btnStop);
            this.groupTimerButtons.Controls.Add(this.btnPause);
            this.groupTimerButtons.Location = new System.Drawing.Point(91, 166);
            this.groupTimerButtons.Name = "groupTimerButtons";
            this.groupTimerButtons.Size = new System.Drawing.Size(259, 75);
            this.groupTimerButtons.TabIndex = 2;
            this.groupTimerButtons.TabStop = false;
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new System.Drawing.Point(172, 37);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(38, 23);
            this.btnRestart.TabIndex = 2;
            this.btnRestart.Text = "O";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(95, 37);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(39, 23);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(18, 38);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(42, 23);
            this.btnPause.TabIndex = 0;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Location = new System.Drawing.Point(196, 129);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(10, 16);
            this.lblTimer.TabIndex = 3;
            this.lblTimer.Text = ":";
            // 
            // txtTimer
            // 
            this.txtTimer.Location = new System.Drawing.Point(212, 126);
            this.txtTimer.Name = "txtTimer";
            this.txtTimer.Size = new System.Drawing.Size(39, 22);
            this.txtTimer.TabIndex = 4;
            this.txtTimer.TextChanged += new System.EventHandler(this.txtTimer_TextChanged);
            // 
            // txtTimerHours
            // 
            this.txtTimerHours.Location = new System.Drawing.Point(151, 126);
            this.txtTimerHours.Name = "txtTimerHours";
            this.txtTimerHours.Size = new System.Drawing.Size(39, 22);
            this.txtTimerHours.TabIndex = 5;
            // 
            // lblSecons
            // 
            this.lblSecons.AutoSize = true;
            this.lblSecons.Location = new System.Drawing.Point(258, 144);
            this.lblSecons.Name = "lblSecons";
            this.lblSecons.Size = new System.Drawing.Size(21, 16);
            this.lblSecons.TabIndex = 6;
            this.lblSecons.Text = "00";
            // 
            // TimerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblSecons);
            this.Controls.Add(this.txtTimerHours);
            this.Controls.Add(this.txtTimer);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.groupTimerButtons);
            this.Name = "TimerControl";
            this.Size = new System.Drawing.Size(456, 373);
            this.Load += new System.EventHandler(this.TimerControl_Load);
            this.groupTimerButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupTimerButtons;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnRestart;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.TextBox txtTimer;
        private System.Windows.Forms.TextBox txtTimerHours;
        private System.Windows.Forms.Label lblSecons;
    }
}
