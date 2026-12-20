using NAudio.Utils;
using NAudio.Wave;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace StudyBestie.HomeControllers
{

    public partial class MusicControl : UserControl
    {
        public AudioFileReader audioFile;
        private WaveOutEvent outputDevice;
        private bool IsMusicPlaying;
        private string folderPath = "..\\..\\Resources\\music";
        private string[] files;
        private int MusicId = 0;

        private DesignManager designManager = new DesignManager();
        private string[] GetFiles()
        {
            string[] files = Directory.GetFiles(
                    folderPath,
                    "*.mp3"
                );
            return files;
        }
        
        public MusicControl()
        {
            InitializeComponent();
            IsMusicPlaying = false;
            files = GetFiles();
            
            for (int i = 0; i< files.Length; i++)
            {
                
                string title = Path.GetFileNameWithoutExtension(files[i]);

                CreateMusicCard(i, title, files[i]);
            }
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;

            designManager.flowLayoutPanelDesign(flowLayoutPanel1);
            designManager.functionButtonsDesign(btnStopMusic);

        }
        private void MusicControl_Load(object sender, EventArgs e)
        {
            
        }
        private void btnPlay_Click(object sender, EventArgs e)
        {
            
            if(audioFile != null && outputDevice != null)
            {
                outputDevice.Play();
                IsMusicPlaying = true;
                timer1.Start();
            }
            
        }

        private void PlayMusic(string filePath)
        {
            if(outputDevice != null)
            {
                outputDevice.Stop();
                outputDevice.Dispose();
            }
            else if(audioFile != null)
            {
                audioFile.Dispose();
            }

            audioFile = new AudioFileReader(filePath);
            outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            outputDevice.Play();
            lblCurrentSongTitle.Text = GetSongTitle(files[MusicId]);
            timer1.Start();
        }

        private void btnPauseMusic_Click(object sender, EventArgs e)
        {
            outputDevice?.Pause();
        }

        private void btnStopMusic_Click(object sender, EventArgs e)
        {
            outputDevice?.Stop();
            if (audioFile != null)
                audioFile.CurrentTime = TimeSpan.Zero;

            timer1.Stop();
            progressBar1.Value = 0;
            IsMusicPlaying = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile != null) { 
            
                progressBar1.Maximum = (int)audioFile.TotalTime.TotalSeconds;
                progressBar1.Value = Math.Min((int)audioFile.CurrentTime.TotalSeconds, progressBar1.Maximum);


                if (outputDevice.PlaybackState == PlaybackState.Stopped)
                {
                    timer1.Stop();
                    MusicId++;
                    

                    if (MusicId >= files.Length - 1)
                        MusicId = 0;
                    
                    PlayMusic(files[MusicId]);
                }


            }
        }


        private void CreateMusicCard(int id, string title, string address)
        {
            // Main card
            Panel card = new Panel();
            card.Width = 250;
            card.Height = 30;
            card.BorderStyle = BorderStyle.None;
            card.Margin = new Padding(10);
            card.Padding = new Padding(5);
            card.BackColor = Color.Transparent;


            // Note title
            Label lblTitle = new Label();
            lblTitle.Text = title;
            designManager.labelDesign(lblTitle);
            //lblTitle.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Size = new Size(240, 15);

            


            lblTitle.Click += (sender, e) =>
            {
                lblCurrentSongTitle.Text = title;   
                MusicId = id;
                PlayMusic(address);

            };

            // Add controls to card
            card.Controls.Add(lblTitle);
            //card.Controls.Add(lblArtist);

            // Add card to FlowLayoutPanel
            flowLayoutPanel1.Controls.Add(card);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnChooseFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                folderPath = folderDialog.SelectedPath;

                files = GetFiles();

                flowLayoutPanel1.Controls.Clear();

                for (int i = 0; i < files.Length; i++)
                {
                    string title = GetSongTitle(files[i]);
                    CreateMusicCard(i, title, files[i]);
                }
            }
        }

        private string GetSongTitle(string address)
        {
            string title = Path.GetFileNameWithoutExtension(address);
            return title;
        }

        private void btnNextSong_Click(object sender, EventArgs e)
        {
            MusicId++;
            if (MusicId >= files.Length)
                MusicId = 0;

            PlayMusic(files[MusicId]);
        }

        private void btnPrevSong_Click(object sender, EventArgs e)
        {
            MusicId--;
            if(MusicId <= 0)
                MusicId = files.Length - 1;
            PlayMusic(files[MusicId]);
        }
    }
    
}
