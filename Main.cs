using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace StudyBestie
{
    public partial class Main : Form, ControlInterface
    {
        HomeControl homeControl = new HomeControl();

        //StatisticsControl statisticsControl = new StatisticsControl();
        ProfileControl profileControl; 

        DataBaseManager dataBaseManager = new DataBaseManager();

        DesignManager designManager = new DesignManager();

        
        public Main()
        {
            profileControl = new ProfileControl(this);
            InitializeComponent();
            ChangeControllers(homeControl);
            designManager.formDesign(this);
            panel1.BackColor = Color.Transparent;

            designManager.mainButtonsDesign(btnProfile);
            designManager.mainButtonsDesign(btnStatistics);
            designManager.mainButtonsDesign(button1);

            
        }


        


        public void ChangeControllers(UserControl userControl)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(userControl);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeControllers(homeControl);
            
        }

       

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            ChangeControllers(new StatisticsControl());
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            ChangeControllers(profileControl);
        }

        public void LogOut()
        {
            this.Hide();
        }
    }
}
