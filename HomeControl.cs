using StudyBestie.HomeControllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudyBestie
{
    public partial class HomeControl : UserControl , ControlInterface
    {
        MusicControl musicControl = new MusicControl();
        SetTimerControl SetTimer;
        TimerControl timerControl;
        private DesignManager designManager = new DesignManager();

        //HomeControllers.SetTimerControl setTimer = new SetTimerControl(this);
        public HomeControl()
        {
            InitializeComponent();
            SetTimer = new SetTimerControl(this);
            designManager.buttonHomeControlDesign(btnNotes);
            designManager.buttonHomeControlDesign(btnTimer);

        }

        public void ChangeControllers(UserControl userControl)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(userControl);
        }

        private void HomeControl_Load(object sender, EventArgs e)
        {
            SetTimerControllShow();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangeControllers(musicControl);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }
        public void SetTimerControllShow()
        {
            if(timerControl == null)
                ChangeControllers(new SetTimerControl(this));
            else
            {
                ChangeControllers(timerControl);
            }
        }

        public void SetTimerData ( int hours, int minutes, string category)
        {
            timerControl = new TimerControl(hours, minutes, category, this);
        }
        public void RemoveTimerData()
        {
            timerControl = null;
        }
        private void btnNotes_Click(object sender, EventArgs e)
        {
            HomeControllers.NotesControl notesControl = new HomeControllers.NotesControl();
            ChangeControllers(notesControl);
        }

        private void btnTimer_Click(object sender, EventArgs e)
        {
            SetTimerControllShow();
        }
    }
}
