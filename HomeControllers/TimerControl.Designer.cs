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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblSecons = new System.Windows.Forms.Label();
            this.lblTimerHours = new System.Windows.Forms.Label();
            this.lblTimerMinutes = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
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
            this.btnRestart.Image = global::StudyBestie.Properties.Resources.replay_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.btnRestart.Location = new System.Drawing.Point(161, 15);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(70, 54);
            this.btnRestart.TabIndex = 2;
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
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
            // lblSecons
            // 
            this.lblSecons.AutoSize = true;
            this.lblSecons.Location = new System.Drawing.Point(271, 147);
            this.lblSecons.Name = "lblSecons";
            this.lblSecons.Size = new System.Drawing.Size(21, 16);
            this.lblSecons.TabIndex = 6;
            this.lblSecons.Text = "00";
            // 
            // lblTimerHours
            // 
            this.lblTimerHours.AutoSize = true;
            this.lblTimerHours.Location = new System.Drawing.Point(145, 129);
            this.lblTimerHours.Name = "lblTimerHours";
            this.lblTimerHours.Size = new System.Drawing.Size(24, 16);
            this.lblTimerHours.TabIndex = 7;
            this.lblTimerHours.Text = "_ _";
            // 
            // lblTimerMinutes
            // 
            this.lblTimerMinutes.AutoSize = true;
            this.lblTimerMinutes.Location = new System.Drawing.Point(225, 129);
            this.lblTimerMinutes.Name = "lblTimerMinutes";
            this.lblTimerMinutes.Size = new System.Drawing.Size(21, 16);
            this.lblTimerMinutes.TabIndex = 8;
            this.lblTimerMinutes.Text = "__";
            // 
            // btnStop
            // 
            this.btnStop.Image = global::StudyBestie.Properties.Resources.timer_off_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.btnStop.Location = new System.Drawing.Point(84, 15);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(71, 54);
            this.btnStop.TabIndex = 1;
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnPause
            // 
            this.btnPause.Image = global::StudyBestie.Properties.Resources.timer_pause_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.btnPause.Location = new System.Drawing.Point(6, 15);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(72, 54);
            this.btnPause.TabIndex = 0;
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // TimerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTimerMinutes);
            this.Controls.Add(this.lblTimerHours);
            this.Controls.Add(this.lblSecons);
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
        private System.Windows.Forms.Label lblSecons;
        private System.Windows.Forms.Label lblTimerHours;
        private System.Windows.Forms.Label lblTimerMinutes;
    }
}
