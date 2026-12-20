using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace StudyBestie
{
    internal class DesignManager
    {

        public void formDesign(Form form)
        {
            form.BackgroundImage = Image.FromFile("..\\..\\Resources\\background.jpg");
            form.BackgroundImageLayout = ImageLayout.Stretch;
            form.WindowState = FormWindowState.Normal;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
        }
        public void mainButtonsDesign(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(83, 137, 150);
            btn.ForeColor = Color.White;
            btn.Size = new Size(80, 30);
            btn.Font = new Font("Ravie", 8, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            RoundedButtonDesign(btn, 20);

        }
        

        public void textBoxtDesign (TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.None;
            
            textBox.BackColor = Color.FromArgb(245, 247, 250);
            textBox.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            

        }

        public void labelDesign (Label label)
        {
            label.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            label.ForeColor = Color.FromArgb(10, 39, 48);
            label.BackColor = Color.Transparent;
            label.AutoSize = true;
        }

        public void dropdownDesign (ComboBox cb)
        {
           
        }

        public void lableTimerDesign(Label label)
        {
            label.ForeColor = Color.FromArgb(245, 247, 250);
            label.BackColor = Color.Transparent;
            label.Font = new Font("Ravie", 14, FontStyle.Regular);
        }
        public void buttonTimerDesign(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.FlatAppearance.MouseOverBackColor = btn.BackColor;
            btn.FlatAppearance.MouseDownBackColor = btn.BackColor;
            RoundedButtonDesign(btn, 50);
        }

        public void flowLayoutPanelDesign(FlowLayoutPanel flowLayoutPanel)
        {
            flowLayoutPanel.BackColor = Color.FromArgb(255, 255, 255);
            flowLayoutPanel.BorderStyle = BorderStyle.None;
        }
        public void buttonHomeControlDesign(Button btn)
        {
            
            //RoundedButtonDesign(btn, 50);

        }
        public void pieGraphDesign (Chart chart)
        {

        }

        public void barGraphDesign (Chart chart)
        {

        }
        public void RoundedButtonDesign(Button btn, int radius = 15)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius,
                radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();

            btn.Region = new Region(path);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
        }
        public void RoundedTextBoxDesign(Panel panel, int radius = 15)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius,
                radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();

            panel.Region = new Region(path);

            panel.BackColor = Color.FromArgb(245, 247, 250);
        }


    }
}
