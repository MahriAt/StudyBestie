namespace StudyBestie
{
    partial class ProfileControl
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
            this.pictureBoxProfileImage = new System.Windows.Forms.PictureBox();
            this.txtProfileName = new System.Windows.Forms.TextBox();
            this.txtProfileEmail = new System.Windows.Forms.TextBox();
            this.dtpProfileBirthday = new System.Windows.Forms.DateTimePicker();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.lblProfileEmail = new System.Windows.Forms.Label();
            this.lblProfileBirthday = new System.Windows.Forms.Label();
            this.btnProfileUpdate = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.panelProfileName = new System.Windows.Forms.Panel();
            this.panelProfileEmail = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProfileImage)).BeginInit();
            this.panelProfileName.SuspendLayout();
            this.panelProfileEmail.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxProfileImage
            // 
            this.pictureBoxProfileImage.Image = global::StudyBestie.Properties.Resources.download;
            this.pictureBoxProfileImage.Location = new System.Drawing.Point(166, 23);
            this.pictureBoxProfileImage.Name = "pictureBoxProfileImage";
            this.pictureBoxProfileImage.Size = new System.Drawing.Size(266, 133);
            this.pictureBoxProfileImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProfileImage.TabIndex = 0;
            this.pictureBoxProfileImage.TabStop = false;
            // 
            // txtProfileName
            // 
            this.txtProfileName.Location = new System.Drawing.Point(34, 0);
            this.txtProfileName.Name = "txtProfileName";
            this.txtProfileName.Size = new System.Drawing.Size(194, 22);
            this.txtProfileName.TabIndex = 1;
            // 
            // txtProfileEmail
            // 
            this.txtProfileEmail.Location = new System.Drawing.Point(34, 0);
            this.txtProfileEmail.Name = "txtProfileEmail";
            this.txtProfileEmail.Size = new System.Drawing.Size(194, 22);
            this.txtProfileEmail.TabIndex = 2;
            // 
            // dtpProfileBirthday
            // 
            this.dtpProfileBirthday.Location = new System.Drawing.Point(166, 302);
            this.dtpProfileBirthday.Name = "dtpProfileBirthday";
            this.dtpProfileBirthday.Size = new System.Drawing.Size(266, 22);
            this.dtpProfileBirthday.TabIndex = 5;
            // 
            // lblProfileName
            // 
            this.lblProfileName.AutoSize = true;
            this.lblProfileName.Location = new System.Drawing.Point(88, 206);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Size = new System.Drawing.Size(44, 16);
            this.lblProfileName.TabIndex = 7;
            this.lblProfileName.Text = "Name";
            // 
            // lblProfileEmail
            // 
            this.lblProfileEmail.AutoSize = true;
            this.lblProfileEmail.Location = new System.Drawing.Point(88, 257);
            this.lblProfileEmail.Name = "lblProfileEmail";
            this.lblProfileEmail.Size = new System.Drawing.Size(41, 16);
            this.lblProfileEmail.TabIndex = 8;
            this.lblProfileEmail.Text = "Email";
            // 
            // lblProfileBirthday
            // 
            this.lblProfileBirthday.AutoSize = true;
            this.lblProfileBirthday.Location = new System.Drawing.Point(76, 308);
            this.lblProfileBirthday.Name = "lblProfileBirthday";
            this.lblProfileBirthday.Size = new System.Drawing.Size(56, 16);
            this.lblProfileBirthday.TabIndex = 9;
            this.lblProfileBirthday.Text = "Birthday";
            // 
            // btnProfileUpdate
            // 
            this.btnProfileUpdate.Font = new System.Drawing.Font("High Tower Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfileUpdate.Location = new System.Drawing.Point(482, 273);
            this.btnProfileUpdate.Name = "btnProfileUpdate";
            this.btnProfileUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnProfileUpdate.TabIndex = 11;
            this.btnProfileUpdate.Text = "Update";
            this.btnProfileUpdate.UseVisualStyleBackColor = true;
            this.btnProfileUpdate.Click += new System.EventHandler(this.btnProfileUpdate_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.Location = new System.Drawing.Point(482, 308);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(75, 23);
            this.btnLogOut.TabIndex = 12;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // panelProfileName
            // 
            this.panelProfileName.Controls.Add(this.txtProfileName);
            this.panelProfileName.Location = new System.Drawing.Point(166, 190);
            this.panelProfileName.Name = "panelProfileName";
            this.panelProfileName.Size = new System.Drawing.Size(266, 22);
            this.panelProfileName.TabIndex = 13;
            // 
            // panelProfileEmail
            // 
            this.panelProfileEmail.Controls.Add(this.txtProfileEmail);
            this.panelProfileEmail.Location = new System.Drawing.Point(166, 251);
            this.panelProfileEmail.Name = "panelProfileEmail";
            this.panelProfileEmail.Size = new System.Drawing.Size(266, 22);
            this.panelProfileEmail.TabIndex = 14;
            // 
            // ProfileControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelProfileEmail);
            this.Controls.Add(this.panelProfileName);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.btnProfileUpdate);
            this.Controls.Add(this.lblProfileBirthday);
            this.Controls.Add(this.lblProfileEmail);
            this.Controls.Add(this.lblProfileName);
            this.Controls.Add(this.dtpProfileBirthday);
            this.Controls.Add(this.pictureBoxProfileImage);
            this.Name = "ProfileControl";
            this.Size = new System.Drawing.Size(654, 448);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProfileImage)).EndInit();
            this.panelProfileName.ResumeLayout(false);
            this.panelProfileName.PerformLayout();
            this.panelProfileEmail.ResumeLayout(false);
            this.panelProfileEmail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxProfileImage;
        private System.Windows.Forms.TextBox txtProfileName;
        private System.Windows.Forms.TextBox txtProfileEmail;
        private System.Windows.Forms.DateTimePicker dtpProfileBirthday;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.Label lblProfileEmail;
        private System.Windows.Forms.Label lblProfileBirthday;
        private System.Windows.Forms.Button btnProfileUpdate;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Panel panelProfileName;
        private System.Windows.Forms.Panel panelProfileEmail;
    }
}
