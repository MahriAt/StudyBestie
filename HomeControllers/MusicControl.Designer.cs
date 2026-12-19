namespace StudyBestie.HomeControllers
{
    partial class MusicControl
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
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnPauseMusic = new System.Windows.Forms.Button();
            this.btnStopMusic = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnChooseFolder = new System.Windows.Forms.Button();
            this.lblCurrentSongTitle = new System.Windows.Forms.Label();
            this.btnPrevSong = new System.Windows.Forms.Button();
            this.btnNextSong = new System.Windows.Forms.Button();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPlay
            // 
            this.btnPlay.Location = new System.Drawing.Point(235, 293);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(75, 23);
            this.btnPlay.TabIndex = 4;
            this.btnPlay.Text = "Play";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnPauseMusic
            // 
            this.btnPauseMusic.Location = new System.Drawing.Point(154, 293);
            this.btnPauseMusic.Name = "btnPauseMusic";
            this.btnPauseMusic.Size = new System.Drawing.Size(75, 23);
            this.btnPauseMusic.TabIndex = 5;
            this.btnPauseMusic.Text = "Pause";
            this.btnPauseMusic.UseVisualStyleBackColor = true;
            this.btnPauseMusic.Click += new System.EventHandler(this.btnPauseMusic_Click);
            // 
            // btnStopMusic
            // 
            this.btnStopMusic.Location = new System.Drawing.Point(441, 229);
            this.btnStopMusic.Name = "btnStopMusic";
            this.btnStopMusic.Size = new System.Drawing.Size(75, 23);
            this.btnStopMusic.TabIndex = 6;
            this.btnStopMusic.Text = "Stop";
            this.btnStopMusic.UseVisualStyleBackColor = true;
            this.btnStopMusic.Click += new System.EventHandler(this.btnStopMusic_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(61, 322);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(360, 23);
            this.progressBar1.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnChooseFolder);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(24, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(432, 260);
            this.flowLayoutPanel1.TabIndex = 8;
            // 
            // btnChooseFolder
            // 
            this.btnChooseFolder.Location = new System.Drawing.Point(3, 3);
            this.btnChooseFolder.Name = "btnChooseFolder";
            this.btnChooseFolder.Size = new System.Drawing.Size(129, 23);
            this.btnChooseFolder.TabIndex = 0;
            this.btnChooseFolder.Text = "Choose Folder";
            this.btnChooseFolder.UseVisualStyleBackColor = true;
            this.btnChooseFolder.Click += new System.EventHandler(this.btnChooseFolder_Click);
            // 
            // lblCurrentSongTitle
            // 
            this.lblCurrentSongTitle.AutoSize = true;
            this.lblCurrentSongTitle.Location = new System.Drawing.Point(62, 272);
            this.lblCurrentSongTitle.Name = "lblCurrentSongTitle";
            this.lblCurrentSongTitle.Size = new System.Drawing.Size(15, 16);
            this.lblCurrentSongTitle.TabIndex = 9;
            this.lblCurrentSongTitle.Text = "--";
            // 
            // btnPrevSong
            // 
            this.btnPrevSong.Location = new System.Drawing.Point(61, 293);
            this.btnPrevSong.Name = "btnPrevSong";
            this.btnPrevSong.Size = new System.Drawing.Size(75, 23);
            this.btnPrevSong.TabIndex = 10;
            this.btnPrevSong.Text = "Previous";
            this.btnPrevSong.UseVisualStyleBackColor = true;
            this.btnPrevSong.Click += new System.EventHandler(this.btnPrevSong_Click);
            // 
            // btnNextSong
            // 
            this.btnNextSong.Location = new System.Drawing.Point(346, 293);
            this.btnNextSong.Name = "btnNextSong";
            this.btnNextSong.Size = new System.Drawing.Size(75, 23);
            this.btnNextSong.TabIndex = 11;
            this.btnNextSong.Text = "Next";
            this.btnNextSong.UseVisualStyleBackColor = true;
            this.btnNextSong.Click += new System.EventHandler(this.btnNextSong_Click);
            // 
            // MusicControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.btnNextSong);
            this.Controls.Add(this.btnPrevSong);
            this.Controls.Add(this.lblCurrentSongTitle);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnStopMusic);
            this.Controls.Add(this.btnPauseMusic);
            this.Controls.Add(this.btnPlay);
            this.Name = "MusicControl";
            this.Size = new System.Drawing.Size(519, 383);
            this.Load += new System.EventHandler(this.MusicControl_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPauseMusic;
        private System.Windows.Forms.Button btnStopMusic;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnChooseFolder;
        private System.Windows.Forms.Label lblCurrentSongTitle;
        private System.Windows.Forms.Button btnPrevSong;
        private System.Windows.Forms.Button btnNextSong;
    }
}
