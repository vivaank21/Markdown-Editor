using MarkdownPreviewer.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MarkdownPreviewer.GUI
{
    public partial class Editor : Form
    {
        private string currentFilePath = string.Empty;
        private bool isModified = false;
        public Editor()
        {
            InitializeComponent();
        }

        private void Editor_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm main = new MainForm();
            main.Show();
        }

        private void pnlNewFile_Click(object sender, EventArgs e)
        {
            if (isModified && !string.IsNullOrWhiteSpace(rtContent.Text))
            {
                DialogAnswer answer = DialogHelper.Show(
                    this,
                    "Unsaved",
                    "Do you want to save changes you made in your document?");

                switch (answer)
                {
                    case DialogAnswer.Save:
                        SaveFile();

                        // User cancelled SaveFile dialog
                        if (isModified)
                            return;
                        break;

                    case DialogAnswer.DontSave:
                        // Continue creating a new file
                        break;

                    case DialogAnswer.Cancel:
                        return;
                }
            }

            CreateNewFile();
        }

        private void rtContent_TextChanged(object sender, EventArgs e)
        {
            isModified = true;
        }

        private void CreateNewFile()
        {
            rtContent.Clear();

            currentFilePath = string.Empty;
            isModified = false;

            this.Text = "Untitled.md - Markdown Editor";
        }
        //private void SaveFile()
        //{
        //    if (string.IsNullOrEmpty(currentFilePath))
        //    {
        //        SaveFileDialog save = new SaveFileDialog();

        //        save.Filter = "Markdown File (*.md)|*.md";
        //        save.DefaultExt = "md";

        //        if (save.ShowDialog() == DialogResult.OK)
        //        {
        //            currentFilePath = save.FileName;
        //        }
        //        else
        //        {
        //            return;
        //        }
        //    }

        //    File.WriteAllText(currentFilePath, rtContent.Text);

        //    isModified = false;

        //    this.Text = Path.GetFileName(currentFilePath) + " - Markdown Editor";
        //}

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void SaveFile()
        {
            try
            {
                // If it's a new file, ask where to save it.
                if (string.IsNullOrEmpty(currentFilePath))
                {
                    using (SaveFileDialog saveDialog = new SaveFileDialog())
                    {
                        saveDialog.Title = "Save Markdown File";
                        saveDialog.Filter = "Markdown Files (*.md)|*.md|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                        saveDialog.DefaultExt = "md";
                        saveDialog.AddExtension = true;
                        saveDialog.FileName = "Untitled.md";

                        if (saveDialog.ShowDialog() != DialogResult.OK)
                            return;

                        currentFilePath = saveDialog.FileName;
                    }
                }

                File.WriteAllText(currentFilePath, rtContent.Text, Encoding.UTF8);

                isModified = false;

                Text = $"Markdown Previewer - {Path.GetFileName(currentFilePath)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to save file.\n\n{ex.Message}",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void pnlSaveFile_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlSaveFile_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void pnlHTMLExport_Click(object sender, EventArgs e)
        {
            ExportHtml();
        }


        private void ExportHtml()
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "HTML Files (*.html)|*.html";
                saveDialog.Title = "Export HTML";
                saveDialog.FileName = "Document.html";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string html = MarkdownHelper.GetHtml(rtContent.Text);

                    File.WriteAllText(saveDialog.FileName, html);

                    MessageBox.Show(
                        "HTML exported successfully.",
                        "Markdown Previewer",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
        private Preview preview;
        private async void button1_Click(object sender, EventArgs e)
        {
            if (preview == null || preview.IsDisposed)
            {
                preview = new Preview();
            }

            await preview.ShowPreview(rtContent.Text);

            preview.Show();
            preview.BringToFront();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();

            save.Filter = "PDF File (*.pdf)|*.pdf";
            save.FileName = "Document.pdf";

            if (save.ShowDialog() == DialogResult.OK)
            {
                PdfHelper.ExportToPdf(rtContent.Text, save.FileName);

                MessageBox.Show(
                    "PDF exported successfully.",
                    "Markdown Previewer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
