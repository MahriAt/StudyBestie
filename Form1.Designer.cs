namespace StudyBestie
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnLogIn = new System.Windows.Forms.Button();
            this.btnSignUp = new System.Windows.Forms.Button();
            this.groupBoxSignUp = new System.Windows.Forms.GroupBox();
            this.panelSignUpBirthday = new System.Windows.Forms.Panel();
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.panelSignUpEmail = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.panelSignUpPassword = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.panelSignUpConfirmPassword = new System.Windows.Forms.Panel();
            this.txtPasswordConfirm = new System.Windows.Forms.TextBox();
            this.panelSignUpName = new System.Windows.Forms.Panel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDefaulPic = new System.Windows.Forms.Label();
            this.lblSignUpConfirmPassword = new System.Windows.Forms.Label();
            this.btnSubmitSİgnUp = new System.Windows.Forms.Button();
            this.btnUploadImage = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblSignUpPassword = new System.Windows.Forms.Label();
            this.lblSignUpEmail = new System.Windows.Forms.Label();
            this.lblSignUpBirthday = new System.Windows.Forms.Label();
            this.lblSignUpName = new System.Windows.Forms.Label();
            this.gbLogIn = new System.Windows.Forms.GroupBox();
            this.panelLogInPassword = new System.Windows.Forms.Panel();
            this.txtLogInPassword = new System.Windows.Forms.TextBox();
            this.panelLogInEmail = new System.Windows.Forms.Panel();
            this.txtLogInEmail = new System.Windows.Forms.TextBox();
            this.lblLogInPassword = new System.Windows.Forms.Label();
            this.lblLogInEmail = new System.Windows.Forms.Label();
            this.btnLogInSubmit = new System.Windows.Forms.Button();
            this.groupBoxSignUp.SuspendLayout();
            this.panelSignUpBirthday.SuspendLayout();
            this.panelSignUpEmail.SuspendLayout();
            this.panelSignUpPassword.SuspendLayout();
            this.panelSignUpConfirmPassword.SuspendLayout();
            this.panelSignUpName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gbLogIn.SuspendLayout();
            this.panelLogInPassword.SuspendLayout();
            this.panelLogInEmail.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Ravie", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.Location = new System.Drawing.Point(90, 54);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(595, 44);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome to study besstie";
            this.lblWelcome.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Harrington", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(295, 204);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(157, 68);
            this.button1.TabIndex = 1;
            this.button1.Text = "Start";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnLogIn
            // 
            this.btnLogIn.Font = new System.Drawing.Font("Harrington", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogIn.Location = new System.Drawing.Point(98, 204);
            this.btnLogIn.Name = "btnLogIn";
            this.btnLogIn.Size = new System.Drawing.Size(157, 68);
            this.btnLogIn.TabIndex = 2;
            this.btnLogIn.Text = "Log In";
            this.btnLogIn.UseVisualStyleBackColor = true;
            this.btnLogIn.Click += new System.EventHandler(this.btnLogIn_Click);
            // 
            // btnSignUp
            // 
            this.btnSignUp.Font = new System.Drawing.Font("Harrington", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignUp.Location = new System.Drawing.Point(528, 204);
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Size = new System.Drawing.Size(157, 68);
            this.btnSignUp.TabIndex = 3;
            this.btnSignUp.Text = "Sign Up";
            this.btnSignUp.UseVisualStyleBackColor = true;
            this.btnSignUp.Click += new System.EventHandler(this.btnSignUp_Click);
            // 
            // groupBoxSignUp
            // 
            this.groupBoxSignUp.Controls.Add(this.panelSignUpBirthday);
            this.groupBoxSignUp.Controls.Add(this.panelSignUpEmail);
            this.groupBoxSignUp.Controls.Add(this.panelSignUpPassword);
            this.groupBoxSignUp.Controls.Add(this.panelSignUpConfirmPassword);
            this.groupBoxSignUp.Controls.Add(this.panelSignUpName);
            this.groupBoxSignUp.Controls.Add(this.lblDefaulPic);
            this.groupBoxSignUp.Controls.Add(this.lblSignUpConfirmPassword);
            this.groupBoxSignUp.Controls.Add(this.btnSubmitSİgnUp);
            this.groupBoxSignUp.Controls.Add(this.btnUploadImage);
            this.groupBoxSignUp.Controls.Add(this.pictureBox1);
            this.groupBoxSignUp.Controls.Add(this.lblSignUpPassword);
            this.groupBoxSignUp.Controls.Add(this.lblSignUpEmail);
            this.groupBoxSignUp.Controls.Add(this.lblSignUpBirthday);
            this.groupBoxSignUp.Controls.Add(this.lblSignUpName);
            this.groupBoxSignUp.Location = new System.Drawing.Point(38, 12);
            this.groupBoxSignUp.Name = "groupBoxSignUp";
            this.groupBoxSignUp.Size = new System.Drawing.Size(734, 417);
            this.groupBoxSignUp.TabIndex = 4;
            this.groupBoxSignUp.TabStop = false;
            // 
            // panelSignUpBirthday
            // 
            this.panelSignUpBirthday.Controls.Add(this.dtpBirthday);
            this.panelSignUpBirthday.Location = new System.Drawing.Point(146, 103);
            this.panelSignUpBirthday.Name = "panelSignUpBirthday";
            this.panelSignUpBirthday.Size = new System.Drawing.Size(200, 27);
            this.panelSignUpBirthday.TabIndex = 17;
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthday.Location = new System.Drawing.Point(10, 3);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(165, 22);
            this.dtpBirthday.TabIndex = 8;
            this.dtpBirthday.ValueChanged += new System.EventHandler(this.dtpBirthday_ValueChanged);
            // 
            // panelSignUpEmail
            // 
            this.panelSignUpEmail.Controls.Add(this.txtEmail);
            this.panelSignUpEmail.Location = new System.Drawing.Point(146, 139);
            this.panelSignUpEmail.Name = "panelSignUpEmail";
            this.panelSignUpEmail.Size = new System.Drawing.Size(200, 27);
            this.panelSignUpEmail.TabIndex = 17;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(10, 5);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(165, 22);
            this.txtEmail.TabIndex = 5;
            // 
            // panelSignUpPassword
            // 
            this.panelSignUpPassword.Controls.Add(this.txtPassword);
            this.panelSignUpPassword.Location = new System.Drawing.Point(146, 181);
            this.panelSignUpPassword.Name = "panelSignUpPassword";
            this.panelSignUpPassword.Size = new System.Drawing.Size(200, 27);
            this.panelSignUpPassword.TabIndex = 17;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(10, 5);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(165, 22);
            this.txtPassword.TabIndex = 7;
            // 
            // panelSignUpConfirmPassword
            // 
            this.panelSignUpConfirmPassword.Controls.Add(this.txtPasswordConfirm);
            this.panelSignUpConfirmPassword.Location = new System.Drawing.Point(146, 214);
            this.panelSignUpConfirmPassword.Name = "panelSignUpConfirmPassword";
            this.panelSignUpConfirmPassword.Size = new System.Drawing.Size(200, 27);
            this.panelSignUpConfirmPassword.TabIndex = 17;
            // 
            // txtPasswordConfirm
            // 
            this.txtPasswordConfirm.Location = new System.Drawing.Point(10, 5);
            this.txtPasswordConfirm.Name = "txtPasswordConfirm";
            this.txtPasswordConfirm.Size = new System.Drawing.Size(165, 22);
            this.txtPasswordConfirm.TabIndex = 13;
            // 
            // panelSignUpName
            // 
            this.panelSignUpName.Controls.Add(this.txtName);
            this.panelSignUpName.Location = new System.Drawing.Point(146, 59);
            this.panelSignUpName.Name = "panelSignUpName";
            this.panelSignUpName.Size = new System.Drawing.Size(200, 27);
            this.panelSignUpName.TabIndex = 16;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(10, 5);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(165, 22);
            this.txtName.TabIndex = 4;
            // 
            // lblDefaulPic
            // 
            this.lblDefaulPic.AutoSize = true;
            this.lblDefaulPic.Location = new System.Drawing.Point(447, 213);
            this.lblDefaulPic.Name = "lblDefaulPic";
            this.lblDefaulPic.Size = new System.Drawing.Size(200, 16);
            this.lblDefaulPic.TabIndex = 14;
            this.lblDefaulPic.Text = "Default image, upload to change";
            // 
            // lblSignUpConfirmPassword
            // 
            this.lblSignUpConfirmPassword.AutoSize = true;
            this.lblSignUpConfirmPassword.Location = new System.Drawing.Point(25, 223);
            this.lblSignUpConfirmPassword.Name = "lblSignUpConfirmPassword";
            this.lblSignUpConfirmPassword.Size = new System.Drawing.Size(115, 16);
            this.lblSignUpConfirmPassword.TabIndex = 12;
            this.lblSignUpConfirmPassword.Text = "Confirm Password";
            // 
            // btnSubmitSİgnUp
            // 
            this.btnSubmitSİgnUp.Font = new System.Drawing.Font("Tempus Sans ITC", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitSİgnUp.Location = new System.Drawing.Point(257, 307);
            this.btnSubmitSİgnUp.Name = "btnSubmitSİgnUp";
            this.btnSubmitSİgnUp.Size = new System.Drawing.Size(223, 61);
            this.btnSubmitSİgnUp.TabIndex = 11;
            this.btnSubmitSİgnUp.Text = "Sign  Up";
            this.btnSubmitSİgnUp.UseVisualStyleBackColor = true;
            this.btnSubmitSİgnUp.Click += new System.EventHandler(this.btnSubmitSİgnUp_Click);
            // 
            // btnUploadImage
            // 
            this.btnUploadImage.Location = new System.Drawing.Point(503, 237);
            this.btnUploadImage.Name = "btnUploadImage";
            this.btnUploadImage.Size = new System.Drawing.Size(75, 23);
            this.btnUploadImage.TabIndex = 10;
            this.btnUploadImage.Text = "Upload";
            this.btnUploadImage.UseVisualStyleBackColor = true;
            this.btnUploadImage.Click += new System.EventHandler(this.btnUploadImage_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::StudyBestie.Properties.Resources.waiting;
            this.pictureBox1.Location = new System.Drawing.Point(409, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(254, 168);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // lblSignUpPassword
            // 
            this.lblSignUpPassword.AutoSize = true;
            this.lblSignUpPassword.Location = new System.Drawing.Point(73, 181);
            this.lblSignUpPassword.Name = "lblSignUpPassword";
            this.lblSignUpPassword.Size = new System.Drawing.Size(67, 16);
            this.lblSignUpPassword.TabIndex = 3;
            this.lblSignUpPassword.Text = "Password";
            // 
            // lblSignUpEmail
            // 
            this.lblSignUpEmail.AutoSize = true;
            this.lblSignUpEmail.Location = new System.Drawing.Point(99, 139);
            this.lblSignUpEmail.Name = "lblSignUpEmail";
            this.lblSignUpEmail.Size = new System.Drawing.Size(41, 16);
            this.lblSignUpEmail.TabIndex = 2;
            this.lblSignUpEmail.Text = "Email";
            // 
            // lblSignUpBirthday
            // 
            this.lblSignUpBirthday.AutoSize = true;
            this.lblSignUpBirthday.Location = new System.Drawing.Point(84, 103);
            this.lblSignUpBirthday.Name = "lblSignUpBirthday";
            this.lblSignUpBirthday.Size = new System.Drawing.Size(56, 16);
            this.lblSignUpBirthday.TabIndex = 1;
            this.lblSignUpBirthday.Text = "Birthday";
            // 
            // lblSignUpName
            // 
            this.lblSignUpName.AutoSize = true;
            this.lblSignUpName.Location = new System.Drawing.Point(96, 67);
            this.lblSignUpName.Name = "lblSignUpName";
            this.lblSignUpName.Size = new System.Drawing.Size(44, 16);
            this.lblSignUpName.TabIndex = 0;
            this.lblSignUpName.Text = "Name";
            // 
            // gbLogIn
            // 
            this.gbLogIn.Controls.Add(this.panelLogInPassword);
            this.gbLogIn.Controls.Add(this.panelLogInEmail);
            this.gbLogIn.Controls.Add(this.lblLogInPassword);
            this.gbLogIn.Controls.Add(this.lblLogInEmail);
            this.gbLogIn.Controls.Add(this.btnLogInSubmit);
            this.gbLogIn.Location = new System.Drawing.Point(12, 12);
            this.gbLogIn.Name = "gbLogIn";
            this.gbLogIn.Size = new System.Drawing.Size(776, 426);
            this.gbLogIn.TabIndex = 15;
            this.gbLogIn.TabStop = false;
            // 
            // panelLogInPassword
            // 
            this.panelLogInPassword.Controls.Add(this.txtLogInPassword);
            this.panelLogInPassword.Location = new System.Drawing.Point(186, 210);
            this.panelLogInPassword.Name = "panelLogInPassword";
            this.panelLogInPassword.Size = new System.Drawing.Size(339, 28);
            this.panelLogInPassword.TabIndex = 6;
            // 
            // txtLogInPassword
            // 
            this.txtLogInPassword.Location = new System.Drawing.Point(30, 4);
            this.txtLogInPassword.Name = "txtLogInPassword";
            this.txtLogInPassword.Size = new System.Drawing.Size(290, 22);
            this.txtLogInPassword.TabIndex = 0;
            // 
            // panelLogInEmail
            // 
            this.panelLogInEmail.Controls.Add(this.txtLogInEmail);
            this.panelLogInEmail.Location = new System.Drawing.Point(186, 112);
            this.panelLogInEmail.Name = "panelLogInEmail";
            this.panelLogInEmail.Size = new System.Drawing.Size(339, 30);
            this.panelLogInEmail.TabIndex = 5;
            // 
            // txtLogInEmail
            // 
            this.txtLogInEmail.Location = new System.Drawing.Point(30, 5);
            this.txtLogInEmail.Name = "txtLogInEmail";
            this.txtLogInEmail.Size = new System.Drawing.Size(290, 22);
            this.txtLogInEmail.TabIndex = 0;
            this.txtLogInEmail.TextChanged += new System.EventHandler(this.txtLogInEmail_TextChanged);
            // 
            // lblLogInPassword
            // 
            this.lblLogInPassword.AutoSize = true;
            this.lblLogInPassword.Location = new System.Drawing.Point(317, 182);
            this.lblLogInPassword.Name = "lblLogInPassword";
            this.lblLogInPassword.Size = new System.Drawing.Size(67, 16);
            this.lblLogInPassword.TabIndex = 4;
            this.lblLogInPassword.Text = "Password";
            // 
            // lblLogInEmail
            // 
            this.lblLogInEmail.AutoSize = true;
            this.lblLogInEmail.Location = new System.Drawing.Point(330, 70);
            this.lblLogInEmail.Name = "lblLogInEmail";
            this.lblLogInEmail.Size = new System.Drawing.Size(41, 16);
            this.lblLogInEmail.TabIndex = 3;
            this.lblLogInEmail.Text = "Email";
            // 
            // btnLogInSubmit
            // 
            this.btnLogInSubmit.Font = new System.Drawing.Font("Tempus Sans ITC", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogInSubmit.Location = new System.Drawing.Point(232, 249);
            this.btnLogInSubmit.Name = "btnLogInSubmit";
            this.btnLogInSubmit.Size = new System.Drawing.Size(245, 74);
            this.btnLogInSubmit.TabIndex = 2;
            this.btnLogInSubmit.Text = "Log In";
            this.btnLogInSubmit.UseVisualStyleBackColor = true;
            this.btnLogInSubmit.Click += new System.EventHandler(this.btnLogInSubmit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbLogIn);
            this.Controls.Add(this.groupBoxSignUp);
            this.Controls.Add(this.btnSignUp);
            this.Controls.Add(this.btnLogIn);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblWelcome);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBoxSignUp.ResumeLayout(false);
            this.groupBoxSignUp.PerformLayout();
            this.panelSignUpBirthday.ResumeLayout(false);
            this.panelSignUpEmail.ResumeLayout(false);
            this.panelSignUpEmail.PerformLayout();
            this.panelSignUpPassword.ResumeLayout(false);
            this.panelSignUpPassword.PerformLayout();
            this.panelSignUpConfirmPassword.ResumeLayout(false);
            this.panelSignUpConfirmPassword.PerformLayout();
            this.panelSignUpName.ResumeLayout(false);
            this.panelSignUpName.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gbLogIn.ResumeLayout(false);
            this.gbLogIn.PerformLayout();
            this.panelLogInPassword.ResumeLayout(false);
            this.panelLogInPassword.PerformLayout();
            this.panelLogInEmail.ResumeLayout(false);
            this.panelLogInEmail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnLogIn;
        private System.Windows.Forms.Button btnSignUp;
        private System.Windows.Forms.GroupBox groupBoxSignUp;
        private System.Windows.Forms.Label lblSignUpPassword;
        private System.Windows.Forms.Label lblSignUpEmail;
        private System.Windows.Forms.Label lblSignUpBirthday;
        private System.Windows.Forms.Label lblSignUpName;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPasswordConfirm;
        private System.Windows.Forms.Label lblSignUpConfirmPassword;
        private System.Windows.Forms.Button btnSubmitSİgnUp;
        private System.Windows.Forms.Button btnUploadImage;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblDefaulPic;
        private System.Windows.Forms.GroupBox gbLogIn;
        private System.Windows.Forms.Label lblLogInPassword;
        private System.Windows.Forms.Label lblLogInEmail;
        private System.Windows.Forms.Button btnLogInSubmit;
        private System.Windows.Forms.TextBox txtLogInEmail;
        private System.Windows.Forms.Panel panelLogInEmail;
        private System.Windows.Forms.Panel panelLogInPassword;
        private System.Windows.Forms.TextBox txtLogInPassword;
        private System.Windows.Forms.Panel panelSignUpBirthday;
        private System.Windows.Forms.Panel panelSignUpEmail;
        private System.Windows.Forms.Panel panelSignUpPassword;
        private System.Windows.Forms.Panel panelSignUpConfirmPassword;
        private System.Windows.Forms.Panel panelSignUpName;
    }
}

