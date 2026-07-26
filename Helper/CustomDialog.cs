using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace MarkdownPreviewer.Helper
{
    public partial class CustomDialog : Form
    {
        public CustomDialog()
        {
            InitializeComponent();
        }
#pragma warning disable WFO1000 // Missing code serialization configuration for property content
        public string DialogTitle
#pragma warning restore WFO1000 // Missing code serialization configuration for property content
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

#pragma warning disable WFO1000 // Missing code serialization configuration for property content
        public string DialogMessage
#pragma warning restore WFO1000 // Missing code serialization configuration for property content
        {
            get => lblMessage.Text;
            set => lblMessage.Text = value;
        }

        public DialogAnswer Answer { get; private set; }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void CustomDialog_Load(object sender, EventArgs e)
        {

        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            Answer = DialogAnswer.Save;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void dntSavebtn_Click(object sender, EventArgs e)
        {
            Answer = DialogAnswer.DontSave;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Answer = DialogAnswer.Cancel;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Answer = DialogAnswer.Cancel;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
