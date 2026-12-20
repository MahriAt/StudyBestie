using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudyBestie.HomeControllers
{
    
    public partial class TimerControl : UserControl
    {
        int[] initialTime;
        int seconsds = 00;
        int minutes;
        int hours;
        string category;
        bool paused = false;
        private HomeControl homeControl;
        private DesignManager designManager = new DesignManager();

        public TimerControl(int hours, int minutes, string category, HomeControl homeControl)
        {
            initialTime = new int[] { hours, minutes, seconsds };
            this.hours = hours;
            this.minutes = minutes;
            if(minutes >= 60)
            {
                hours += minutes / 60;
                minutes %= 60;
            }
            this.category = category;
            InitializeComponent();
            designManager.lableTimerDesign(lblTimerMinutes);
            designManager.lableTimerDesign(lblTimerHours);
            designManager.lableTimerDesign(lblSecons);
            designManager.buttonTimerDesign(btnRestart);
            designManager.buttonTimerDesign(btnStop);
            designManager.buttonTimerDesign(btnPause);
            lblTimerHours.Text = hours.ToString();
            lblTimerMinutes.Text = minutes.ToString();
            
            timer1.Interval = 1000;
            timer1.Tick += Timer_Tick;
            this.homeControl = homeControl;
            timer1.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            
            
            seconsds--;
            if (seconsds <= 0)
            {
                if (minutes > 0)
                {
                    minutes--;
                    seconsds = 59;

                }
                else if (minutes == 0 && hours > 0)
                {
                    hours--;
                    minutes = 59;
                    seconsds = 60;
                }
                else
                {
                    timer1.Stop();
                    homeControl.RemoveTimerData();
                    
                    MessageBox.Show("Time's up!");
                    homeControl.SetTimerControllShow();
                }
                if (minutes >= 60)
                {
                    hours += minutes / 60;
                    minutes %= 60;
                }
                lblTimerHours.Text = hours.ToString();
                lblTimerMinutes.Text = minutes.ToString();
                
            }
            lblSecons.Text = seconsds.ToString();

        }

        

        private void btnStop_Click(object sender, EventArgs e)
        {
            groupTimerButtons.Hide();
            
            timer1.Stop();
            seconsds = 60;
            lblSecons.Text = seconsds.ToString();
            homeControl.RemoveTimerData();
            homeControl.SetTimerControllShow();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!paused)
            {
                timer1.Stop();
                paused = true;
                btnPause.Text = "Continue";
            }
            else
            {
                timer1.Start();
                paused = false;
                btnPause.Text = "Pause";
            }

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            hours = initialTime[0];
            minutes = initialTime[1];   
            seconsds = initialTime[2];
            if (minutes >= 60)
            {
                hours += minutes / 60;
                minutes %= 60;
            }
            lblTimerHours.Text = hours.ToString();
            lblTimerMinutes.Text = minutes.ToString();
            
            lblSecons.Text = seconsds.ToString();
            timer1.Start();
        }

       

        private void TimerControl_Load(object sender, EventArgs e)
        {

        }
    }
}
