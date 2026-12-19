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
    public partial class AddCategory : UserControl
    {
        DataBaseManager dataBaseManager = new DataBaseManager();
        HomeControl homeControl;
        public AddCategory(HomeControl homeControl)
        {
            InitializeComponent();
            this.homeControl = homeControl;
            
            colorDialog1.AllowFullOpen = true;
            colorDialog1.AnyColor = true;
            colorDialog1.SolidColorOnly = false;
            colorDialog1.Color = Color.Red;
            btnColor.BackColor = colorDialog1.Color;

        }

        private void txtCategoryName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            Color selectedColor = colorDialog1.Color;
            int colorCode = selectedColor.ToArgb();
            int colorId = dataBaseManager.InsertColor(colorCode);
            dataBaseManager.InsertCategory(txtCategoryName.Text, colorId);
            homeControl.ChangeControllers(new HomeControllers.SetTimerControl(homeControl));
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            colorDialog1.FullOpen = true;
            btnColor.BackColor = colorDialog1.Color;
        }
    }
}
