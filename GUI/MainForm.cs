using MarkdownPreviewer.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MarkdownPreviewer.GUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void CloseApp_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            this.Hide();
            Editor ed = new Editor();
            ed.Show();

        }

        private void btnSava_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtNote.Text))
            {
                MessageBox.Show("PLEASE TAKE NOTES FIRST", "EMPTY NOTES", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                SaveFileDialog SFD = new SaveFileDialog();
                SFD.Title = "Save MyNotes";
                SFD.Filter = "PlainText File|*.txt";

                if (DialogResult.OK == SFD.ShowDialog())
                {
                    if (SFD.FilterIndex == 1)
                    {
                        try
                        {
                            System.IO.File.WriteAllText(SFD.FileName, txtNote.Text);
                            MessageBox.Show("Notes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error saving file:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNote.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           CustomDialog dialog = new CustomDialog();
            dialog.ShowDialog();

        }
    }
}
