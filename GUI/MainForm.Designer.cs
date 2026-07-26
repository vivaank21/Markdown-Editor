namespace MarkdownPreviewer.GUI
{
    partial class MainForm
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
            panel1 = new Panel();
            btnOpen = new Button();
            panel2 = new Panel();
            label1 = new Label();
            CloseApp = new PictureBox();
            txtNote = new TextBox();
            btnSava = new Button();
            btnClear = new Button();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CloseApp).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 51, 59);
            panel1.Controls.Add(btnOpen);
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(228, 711);
            panel1.TabIndex = 3;
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.FromArgb(34, 51, 59);
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Font = new Font("Baskerville Old Face", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpen.ForeColor = Color.FromArgb(234, 224, 213);
            btnOpen.Location = new Point(3, 123);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(225, 66);
            btnOpen.TabIndex = 3;
            btnOpen.Text = "EDITOR";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(34, 51, 59);
            panel2.Location = new Point(232, 76);
            panel2.Name = "panel2";
            panel2.Size = new Size(651, 10);
            panel2.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Baskerville Old Face", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(34, 51, 59);
            label1.Location = new Point(232, 7);
            label1.Name = "label1";
            label1.Size = new Size(655, 69);
            label1.TabIndex = 4;
            label1.Text = "MD FILE PREVIEWER";
            // 
            // CloseApp
            // 
            CloseApp.BorderStyle = BorderStyle.FixedSingle;
            CloseApp.Image = Properties.Resources.closeIcon;
            CloseApp.Location = new Point(1698, 0);
            CloseApp.Name = "CloseApp";
            CloseApp.Size = new Size(53, 53);
            CloseApp.SizeMode = PictureBoxSizeMode.StretchImage;
            CloseApp.TabIndex = 5;
            CloseApp.TabStop = false;
            CloseApp.Click += CloseApp_Click;
            // 
            // txtNote
            // 
            txtNote.BackColor = Color.FromArgb(234, 224, 213);
            txtNote.BorderStyle = BorderStyle.FixedSingle;
            txtNote.Font = new Font("Baskerville Old Face", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNote.ForeColor = Color.FromArgb(34, 51, 59);
            txtNote.Location = new Point(257, 232);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(419, 362);
            txtNote.TabIndex = 7;
            // 
            // btnSava
            // 
            btnSava.BackColor = Color.FromArgb(34, 51, 59);
            btnSava.FlatStyle = FlatStyle.Flat;
            btnSava.Font = new Font("Baskerville Old Face", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSava.ForeColor = Color.FromArgb(234, 224, 213);
            btnSava.Location = new Point(257, 610);
            btnSava.Name = "btnSava";
            btnSava.Size = new Size(159, 53);
            btnSava.TabIndex = 8;
            btnSava.Text = "SAVE";
            btnSava.UseVisualStyleBackColor = false;
            btnSava.Click += btnSava_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(34, 51, 59);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Baskerville Old Face", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(234, 224, 213);
            btnClear.Location = new Point(499, 610);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(175, 53);
            btnClear.TabIndex = 9;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Baskerville Old Face", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(34, 51, 59);
            label2.Location = new Point(330, 172);
            label2.Name = "label2";
            label2.Size = new Size(266, 39);
            label2.TabIndex = 10;
            label2.Text = "QUICK NOTES";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 224, 213);
            ClientSize = new Size(1753, 710);
            Controls.Add(label2);
            Controls.Add(btnClear);
            Controls.Add(btnSava);
            Controls.Add(txtNote);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(CloseApp);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CloseApp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnOpen;
        private Panel panel2;
        private Label label1;
        private PictureBox CloseApp;
        private TextBox txtNote;
        private Button btnSava;
        private Button btnClear;
        private Label label2;
    }
}