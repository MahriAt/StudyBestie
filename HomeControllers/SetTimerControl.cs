using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudyBestie.HomeControllers
{
    public partial class SetTimerControl : UserControl
    {
        DataBaseManager dataBaseManager = new DataBaseManager();
        DesignManager designManager = new DesignManager();
        DataTable categories;
        DataTable colors;
        int hours = 0;
        int minutes = 0;
        string category = "";
        bool timerSet = false;
        private HomeControl homeControl;
        public SetTimerControl(HomeControl homeControl)
        {
            InitializeComponent();
            this.homeControl = homeControl;


            designManager.RoundedTextBoxDesign(panelSetTimerHours, 15);
            designManager.RoundedTextBoxDesign(panelSetTimerMinutes, 15);
            designManager.textBoxtDesign(txtHours);
            designManager.textBoxtDesign(txtMinutes);
            designManager.functionButtonsDesign(btnSetTimer);

            designManager.comboBoxDesign(cbCategoryPick);

            LoadCategories();


        }
        public void LoadCategories()
        {
            categories = dataBaseManager.GetCategories();
            if (categories.Rows.Count > 0)
            {

                cbCategoryPick.DataSource = categories;
                cbCategoryPick.DisplayMember = "CategoryName"; // What user sees /
                cbCategoryPick.ValueMember = "Id";     // The underlying value /
            }
            else
            {
                cbCategoryPick.Items.Add("No categories yet — click to add");
                cbCategoryPick.SelectedIndex = 0;
            }
            cbCategoryPick.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private bool ValidateTimer()
        {
            if(!int.TryParse(txtHours.Text, out int hours)){
                txtHours.Focus();
                return false;
            }
            if (!int.TryParse(txtMinutes.Text, out int minutes))
            {
                txtMinutes.Focus();
                return false;
            }


            return true;
        }

        private void btnSetTimer_Click(object sender, EventArgs e)
        {
            if (!ValidateTimer()) return;
            hours = txtHours.Text == "" ? 0 : Convert.ToInt32(txtHours.Text);
            minutes = Convert.ToInt32(txtMinutes.Text);
            timerSet = true;
            homeControl.SetTimerData(this.hours, this.minutes, this.category);
            homeControl.SetTimerControllShow();
            int timerTime = (hours * 60) + minutes;
            dataBaseManager.InsertTimer(timerTime, Convert.ToInt32(cbCategoryPick.SelectedValue), DateTime.Now);
            
        }

        public int GetHours()
        {
            return hours;
        }
        public int GetMinutes()
        {
            return minutes;
        }
        public string GetCategory()
        {
            return category;
        }
        public bool CheckTimerSet()
        {
            return timerSet;
        }

        private void cbCategoryPick_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cbCategoryPick.SelectedValue != null && cbCategoryPick.SelectedValue is int)
            {
                int selectedCategoryId = (int)cbCategoryPick.SelectedValue;
                
            }

        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            homeControl.ChangeControllers(new AddCategory(homeControl));
        }

        private void SetTimerControl_Load(object sender, EventArgs e)
        {

        }
    }
}
