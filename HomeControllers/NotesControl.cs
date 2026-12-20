using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudyBestie.HomeControllers
{
    public partial class NotesControl : UserControl
    {
        Label lblNONotes = new Label();
        DataTable data;
        DataBaseManager dataBaseManager = new DataBaseManager();
        DesignManager designManager = new DesignManager();
        int updatingNoteId = -1;
        public NotesControl()
        {
            InitializeComponent();
            groupBox1.Visible = false;
            ShowAllNotes();
            btnUpdate.Visible = false;
            btnBack.Visible = false;

            designManager.functionButtonsDesign(btnBack);
            designManager.functionButtonsDesign(btnSave);
            designManager.functionButtonsDesign(btnWrite);
        }

        public void ShowAllNotes()
        {
            data = dataBaseManager.GetAllNotes();
            
            if(data.Rows.Count == 0)
            {
                lblNONotes.Text = "No notes yet";
                lblNONotes.Font = new Font("Arial", 12, FontStyle.Bold);
                lblNONotes.ForeColor = Color.Gray;
                lblNONotes.AutoSize = true;
                lblNONotes.Location = new Point((this.Width - lblNONotes.Width) / 2, (this.Height - lblNONotes.Height) / 2);
                
                flowLayoutPanel1.Controls.Add(lblNONotes);
            }
            else
            {
                if (flowLayoutPanel1.Controls.Contains(lblNONotes))
                {
                    flowLayoutPanel1.Controls.Remove(lblNONotes);
                }

                foreach (DataRow row in data.Rows)
                {
                    CreateNoteCard(Convert.ToInt32(row["Id"]), row["NoteTitle"].ToString(), row["NoteContent"].ToString());
                }
                
                // Display notes in a suitable control, e.g., ListBox or DataGridView
            }
        }
        private void btnWrite_Click(object sender, EventArgs e)
        {
            if(groupBox1.Visible)
                groupBox1.Visible = false;
            else
                groupBox1.Visible = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            CreateNoteCard(dataBaseManager.InsertNote(txtTitle.Text, txtNote.Text, DateTime.Now), txtTitle.Text, txtNote.Text);
            lblNONotes.Visible = false;
            groupBox1.Visible = false;
            txtTitle.Text = "";
            txtNote.Text = "";
            

        }
        private void CreateNoteCard(int id, string title, string content)
        {
            // Main card
            Panel card = new Panel();
            card.Width = 250;
            card.Height = 50;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(10);
            card.Padding = new Padding(10);
            designManager.noteCardDesign(card);

            // Note title
            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Size = new Size(120, 15);
            designManager.labelDesign(lblTitle);
            

            // Edit button
            Button btnEdit = new Button();
            btnEdit.Location = new Point(140, 10);
            btnEdit.Size = new Size(30, 20);
            btnEdit.Image = Image.FromFile("..\\..\\Resources\\edit.png");

            // Delete button
            Button btnDelete = new Button();
            btnDelete.Location = new Point(180, 10);
            btnDelete.Size = new Size(30, 20);
            btnDelete.Image = Image.FromFile("..\\..\\Resources\\delete.png");

            btnDelete.Click += (sender, e) => { dataBaseManager.DeleteNote(id); card.Visible = false; };
            lblTitle.Click += (sender, e) =>
            {
                if (!groupBox1.Visible)
                {
                    groupBox1.Visible = true;
                    txtNote.Text = content;
                    txtTitle.Text = title;
                    btnSave.Visible = false;
                    btnBack.Visible = true;
                }
                else
                {
                    groupBox1.Visible = false;
                    txtNote.Text = "";
                    txtTitle.Text = "";
                    btnSave.Visible = true;
                }
                
            };
            btnEdit.Click += (sender, e) =>
            {
                groupBox1.Visible = true;
                txtNote.Text = content;
                txtTitle.Text = title;
                btnSave.Visible = false;
                btnUpdate.Visible = true;
                updatingNoteId = id;


            };


            // Add controls to card
            card.Controls.Add(lblTitle);
            card.Controls.Add(btnEdit);
            card.Controls.Add(btnDelete);

            // Add card to FlowLayoutPanel
            flowLayoutPanel1.Controls.Add(card);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataBaseManager.UpdateNote(updatingNoteId, txtTitle.Text, txtNote.Text))
            {
                MessageBox.Show("Note updated successfully!");
                groupBox1.Visible = false;
                txtTitle.Text = "";
                txtNote.Text = "";
                btnSave.Visible = true;
                btnUpdate.Visible = false;
                updatingNoteId = -1;
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.Controls.Add(btnWrite);
                ShowAllNotes();
            }
            else
            {
                MessageBox.Show("Failed to update note.");

            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
        }
    }
}
