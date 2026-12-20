using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace StudyBestie
{
    public partial class Form1 : Form
    {
        private bool SignUp = false;
        private bool LogIn = false;
        private DataBaseManager dataBaseManager = new DataBaseManager();
        private string imagePath = "..\\..\\Resources\\waiting.gif";

        private DesignManager designManager = new DesignManager();
        public Form1()
        {
            InitializeComponent();
            dataBaseManager.CreateDatabaseAndTable();
            
            btnLogIn.Visible = false;
            btnSignUp.Visible = false;
            groupBoxSignUp.Visible = false;
            gbLogIn.Visible = false;
            pictureBox1.Image = Image.FromFile(imagePath);
            designManager.formDesign(this);
            lblWelcome.BackColor = Color.Transparent;
            groupBoxSignUp.BackColor = Color.Transparent;
            
            gbLogIn.FlatStyle = FlatStyle.Flat;
            gbLogIn.BackColor = Color.Transparent;
            gbLogIn.ForeColor = Color.FromArgb(45, 45, 55);

            txtLogInPassword.UseSystemPasswordChar = true;
            txtPassword.UseSystemPasswordChar = true;
            txtPasswordConfirm.UseSystemPasswordChar = true;

            /*------SignUp design --------*/
            designManager.RoundedTextBoxDesign(panelSignUpName, 15);
            designManager.RoundedTextBoxDesign(panelSignUpBirthday, 15);
            designManager.RoundedTextBoxDesign(panelSignUpEmail, 15);
            designManager.RoundedTextBoxDesign(panelSignUpPassword, 15);
            designManager.RoundedTextBoxDesign(panelSignUpConfirmPassword, 15);
            designManager.textBoxtDesign(txtEmail);
            designManager.textBoxtDesign(txtName);
            designManager.textBoxtDesign(txtPassword);
            designManager.textBoxtDesign(txtPasswordConfirm);
            designManager.labelDesign(lblDefaulPic);
            designManager.labelDesign(lblSignUpBirthday);
            designManager.labelDesign(lblSignUpName);
            designManager.labelDesign(lblSignUpEmail);
            designManager.labelDesign(lblSignUpPassword);
            designManager.labelDesign(lblSignUpConfirmPassword);
            designManager.functionButtonsDesign(btnUploadImage);
            designManager.dateTimePickerDesign(dtpBirthday);

            


            /*--------LogIn design--------*/
            designManager.textBoxtDesign(txtLogInEmail);
            designManager.textBoxtDesign(txtLogInPassword);
            designManager.RoundedTextBoxDesign(panelLogInEmail, 15);
            designManager.RoundedTextBoxDesign(panelLogInPassword, 15);
            designManager.labelDesign(lblLogInEmail);
            designManager.labelDesign(lblLogInPassword);


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Visible= false;
            

            btnLogIn.Visible = true;
            btnSignUp.Visible = true;
            
            
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            LogIn = true;
            btnLogIn.Visible = false;
            btnSignUp.Visible = false;
            
            gbLogIn.Visible = true;

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignUp = true;
            btnLogIn.Visible = false;
            btnSignUp.Visible = false;

            groupBoxSignUp.Visible = true;

        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog chooseImage = new OpenFileDialog();
            chooseImage.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            chooseImage.Title = "Choose an Image";
            if (chooseImage.ShowDialog() == DialogResult.OK)
            {
                lblDefaulPic.Visible = false;
                
                string folder = Path.Combine(
                    Application.StartupPath,
                    "Images"
                );

                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(chooseImage.FileName);

                imagePath = Path.Combine(folder, fileName);

                File.Copy(chooseImage.FileName, imagePath);

                pictureBox1.Image?.Dispose();

                using (Image img = Image.FromFile(imagePath))
                {
                    pictureBox1.Image = new Bitmap(img);
                }
            }
        }

        private bool ValidateInput()
        {
            ArrayList form = new ArrayList();
            form.Add(txtName.Text);
            form.Add(txtEmail.Text);
            form.Add(txtPassword.Text);
            form.Add(txtPasswordConfirm.Text);


            foreach (string formValue in form)
            {
                if (string.IsNullOrEmpty(formValue))
                {
                    MessageBox.Show("All fields must be filled");
                    return false;
                }
            }
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains(".com"))
            {
                MessageBox.Show("Wrong Email format");
                return false;
            }
            if(txtPassword.Text.Length != 5)
            {
                MessageBox.Show("Password must be at least 5 characters");
                return false;
            }
            if(txtPassword.Text != txtPasswordConfirm.Text)
            {
                MessageBox.Show("Password confirmation failed");
                return false;
            }
            int age = DateTime.Now.Year - dtpBirthday.Value.Year;
            if(age <= 0)
            {
                MessageBox.Show("Invalid birthday");
                return false;
            }
            else if(age >= 1 && age <= 5)
            {
                MessageBox.Show("You can't read, go play some toys!");
                return false;
            }
            else if(age > 100)
            {
                MessageBox.Show("I'm not sure if you're a ghost or dinosaur");
                return false;
            }
            return true;

        }

        private bool ValidateLogIn()
        {
            if(string.IsNullOrEmpty(txtLogInEmail.Text) || string.IsNullOrEmpty(txtLogInPassword.Text))
            {
                MessageBox.Show("Fill in your email and password");
                return false;
            }
            if(!txtLogInEmail.Text.Contains("@") && !txtLogInPassword.Text.Contains(".com"))
            {
                MessageBox.Show("Email is incorrect");
                return false;
            }
            if(txtLogInPassword.Text.Length < 5)
            {
                MessageBox.Show("Password or Email is incorrect");
                return false;
            }

            return true;
        }
        private void btnSubmitSİgnUp_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                int UserId = dataBaseManager.InsertUser(txtName.Text, txtEmail.Text, dtpBirthday.Value, txtPassword.Text, imagePath);
                if (UserId != -1)
                {
                    MessageBox.Show("Sign up successfull. Please Log In!");
                    groupBoxSignUp.Visible = false;
                    btnSignUp.Visible = true;
                    btnLogIn.Visible = true;
                    /*
                    Main mainForm = new Main();
                    mainForm.Show();
                    this.Hide();*/
                }
                else
                {
                    MessageBox.Show("Sign Up failed, try again");
                }
            }
        }

        private void btnLogInSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateLogIn())
            {
                User user = dataBaseManager.LogInUser(txtLogInEmail.Text, txtLogInPassword.Text);
                if (user != null)
                {
                    CurrentUser.SetUser(user);
                    Main mainForm = new Main();
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                    
                }
                else
                {
                    MessageBox.Show("Password or Email is wrong");
                }
            }
        }

        private void txtLogInEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpBirthday_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
