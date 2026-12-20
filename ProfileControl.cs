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
    public partial class ProfileControl : UserControl
    {
        private bool update = false;
        DataBaseManager dataBaseManager = new DataBaseManager();
        DesignManager designManager = new DesignManager();
        Main main;
        public ProfileControl(Main main)
        {
            this.main = main;
            InitializeComponent();
            ProfileView();
            pictureBoxProfileImage.Image = Image.FromFile(CurrentUser.ImagePath);

            designManager.RoundedTextBoxDesign(panelProfileEmail, 15);
            designManager.RoundedTextBoxDesign(panelProfileName, 15);
            designManager.textBoxtDesign(txtProfileEmail);
            designManager.textBoxtDesign(txtProfileName);
            designManager.functionButtonsDesign(btnProfileUpdate);
            designManager.functionButtonsDesign(btnLogOut);

        }

        private void ProfileView()
        {
            txtProfileEmail.Text = CurrentUser.UserEmail;
            txtProfileName.Text = CurrentUser.UserName;
            dtpProfileBirthday.Value = CurrentUser.Birthday;



            txtProfileEmail.Enabled = false;
            txtProfileName.Enabled = false;
            dtpProfileBirthday.Enabled = false;

            btnProfileUpdate.Text = "Update";
        }

        private void ProfileUpdate()
        {
            txtProfileEmail.Enabled = true;
            txtProfileName.Enabled = true;
            dtpProfileBirthday.Enabled = true;

            btnProfileUpdate.Text = "Save";
        }

        private bool ValidateUpdatedProfile()
        {
            if(string.IsNullOrEmpty(txtProfileEmail.Text) || string.IsNullOrEmpty(txtProfileName.Text))
            {
                MessageBox.Show("Don't leavve empty name or email!");
                return false;
            }
            if (!txtProfileEmail.Text.Contains("@") || !txtProfileEmail.Text.Contains(".com"))
            {
                MessageBox.Show("Wrong Email format");
                return false;
            }
            int age = DateTime.Now.Year - dtpProfileBirthday.Value.Year;
            if (age <= 0)
            {
                MessageBox.Show("Invalid birthday");
                return false;
            }
            else if (age >= 1 && age <= 5)
            {
                MessageBox.Show("You can't read, go play some toys!");
                return false;
            }
            else if (age > 100)
            {
                MessageBox.Show("I'm not sure if you're a ghost or dinosaur");
                return false;
            }
            return true;
        }
        private void btnProfileUpdate_Click(object sender, EventArgs e)
        {
            update = !update;

            if (update)
            {
                ProfileUpdate();
            }
            else
            {
                if (ValidateUpdatedProfile())
                {
                    User user = dataBaseManager.UpdateUser(txtProfileName.Text, txtProfileEmail.Text, dtpProfileBirthday.Value);
                    if (user != null)
                    {
                        
                        CurrentUser.SetUser(user);
                        
                    }
                    ProfileView();

                }
                
                
            }

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            main.LogOut();

            CurrentUser.Clear();
            form.Show();
        }
    }
}
