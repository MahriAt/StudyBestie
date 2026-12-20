namespace StudyBestie.HomeControllers
{
    partial class SetTimerControl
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
            this.txtHours = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSetTimer = new System.Windows.Forms.Button();
            this.cbCategoryPick = new System.Windows.Forms.ComboBox();
            this.panelSetTimerHours = new System.Windows.Forms.Panel();
            this.panelSetTimerMinutes = new System.Windows.Forms.Panel();
            this.txtMinutes = new System.Windows.Forms.TextBox();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.panelSetTimerHours.SuspendLayout();
            this.panelSetTimerMinutes.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtHours
            // 
            this.txtHours.Location = new System.Drawing.Point(10, 6);
            this.txtHours.Name = "txtHours";
            this.txtHours.Size = new System.Drawing.Size(24, 22);
            this.txtHours.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(225, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "hh";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(334, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "mm";
            // 
            // btnSetTimer
            // 
            this.btnSetTimer.Location = new System.Drawing.Point(287, 232);
            this.btnSetTimer.Name = "btnSetTimer";
            this.btnSetTimer.Size = new System.Drawing.Size(75, 23);
            this.btnSetTimer.TabIndex = 4;
            this.btnSetTimer.Text = "Start";
            this.btnSetTimer.UseVisualStyleBackColor = true;
            this.btnSetTimer.Click += new System.EventHandler(this.btnSetTimer_Click);
            // 
            // cbCategoryPick
            // 
            this.cbCategoryPick.FormattingEnabled = true;
            this.cbCategoryPick.Location = new System.Drawing.Point(137, 76);
            this.cbCategoryPick.Name = "cbCategoryPick";
            this.cbCategoryPick.Size = new System.Drawing.Size(235, 24);
            this.cbCategoryPick.TabIndex = 5;
            this.cbCategoryPick.SelectedIndexChanged += new System.EventHandler(this.cbCategoryPick_SelectedIndexChanged);
            // 
            // panelSetTimerHours
            // 
            this.panelSetTimerHours.Controls.Add(this.txtHours);
            this.panelSetTimerHours.Location = new System.Drawing.Point(158, 170);
            this.panelSetTimerHours.Name = "panelSetTimerHours";
            this.panelSetTimerHours.Size = new System.Drawing.Size(43, 34);
            this.panelSetTimerHours.TabIndex = 7;
            // 
            // panelSetTimerMinutes
            // 
            this.panelSetTimerMinutes.Controls.Add(this.txtMinutes);
            this.panelSetTimerMinutes.Location = new System.Drawing.Point(275, 170);
            this.panelSetTimerMinutes.Name = "panelSetTimerMinutes";
            this.panelSetTimerMinutes.Size = new System.Drawing.Size(43, 34);
            this.panelSetTimerMinutes.TabIndex = 8;
            // 
            // txtMinutes
            // 
            this.txtMinutes.Location = new System.Drawing.Point(10, 6);
            this.txtMinutes.Name = "txtMinutes";
            this.txtMinutes.Size = new System.Drawing.Size(24, 22);
            this.txtMinutes.TabIndex = 0;
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.Image = global::StudyBestie.Properties.Resources.add_25dp_FCA19D_FILL0_wght400_GRAD0_opsz24;
            this.btnAddCategory.Location = new System.Drawing.Point(353, 106);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(39, 34);
            this.btnAddCategory.TabIndex = 6;
            this.btnAddCategory.UseVisualStyleBackColor = true;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // SetTimerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelSetTimerMinutes);
            this.Controls.Add(this.panelSetTimerHours);
            this.Controls.Add(this.btnAddCategory);
            this.Controls.Add(this.cbCategoryPick);
            this.Controls.Add(this.btnSetTimer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "SetTimerControl";
            this.Size = new System.Drawing.Size(539, 414);
            this.Load += new System.EventHandler(this.SetTimerControl_Load);
            this.panelSetTimerHours.ResumeLayout(false);
            this.panelSetTimerHours.PerformLayout();
            this.panelSetTimerMinutes.ResumeLayout(false);
            this.panelSetTimerMinutes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSetTimer;
        private System.Windows.Forms.ComboBox cbCategoryPick;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Panel panelSetTimerHours;
        private System.Windows.Forms.Panel panelSetTimerMinutes;
        private System.Windows.Forms.TextBox txtMinutes;
    }
}
