namespace MarkdownPreviewer.GUI
{
    partial class Editor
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
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            label5 = new Label();
            pictureBox5 = new PictureBox();
            pnlHTMLExport = new Panel();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            pnlSaveFile = new Panel();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            pnlNewFile = new Panel();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            button1 = new Button();
            label1 = new Label();
            rtContent = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            pnlHTMLExport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            pnlSaveFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlNewFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = Properties.Resources.closeIcon;
            pictureBox1.Location = new Point(1638, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 51, 59);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pnlHTMLExport);
            panel1.Controls.Add(pnlSaveFile);
            panel1.Controls.Add(pnlNewFile);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-3, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1694, 59);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(pictureBox5);
            panel2.Location = new Point(817, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(185, 60);
            panel2.TabIndex = 9;
            panel2.Click += panel2_Click;
            panel2.Paint += panel2_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Baskerville Old Face", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(234, 224, 213);
            label5.Location = new Point(13, 31);
            label5.Name = "label5";
            label5.Size = new Size(166, 26);
            label5.TabIndex = 5;
            label5.Text = "PDF EXPORT";
            // 
            // pictureBox5
            // 
            pictureBox5.BorderStyle = BorderStyle.FixedSingle;
            pictureBox5.Image = Properties.Resources.pdf;
            pictureBox5.Location = new Point(71, 1);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(35, 35);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // pnlHTMLExport
            // 
            pnlHTMLExport.BorderStyle = BorderStyle.FixedSingle;
            pnlHTMLExport.Controls.Add(label4);
            pnlHTMLExport.Controls.Add(pictureBox4);
            pnlHTMLExport.Location = new Point(583, 3);
            pnlHTMLExport.Name = "pnlHTMLExport";
            pnlHTMLExport.Size = new Size(211, 60);
            pnlHTMLExport.TabIndex = 8;
            pnlHTMLExport.Click += pnlHTMLExport_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Baskerville Old Face", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(234, 224, 213);
            label4.Location = new Point(13, 31);
            label4.Name = "label4";
            label4.Size = new Size(193, 26);
            label4.TabIndex = 5;
            label4.Text = "HTML EXPORT";
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Image = Properties.Resources.html1;
            pictureBox4.Location = new Point(93, -1);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(35, 35);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 4;
            pictureBox4.TabStop = false;
            // 
            // pnlSaveFile
            // 
            pnlSaveFile.BorderStyle = BorderStyle.FixedSingle;
            pnlSaveFile.Controls.Add(label3);
            pnlSaveFile.Controls.Add(pictureBox3);
            pnlSaveFile.Location = new Point(391, 1);
            pnlSaveFile.Name = "pnlSaveFile";
            pnlSaveFile.Size = new Size(168, 60);
            pnlSaveFile.TabIndex = 7;
            pnlSaveFile.Click += pnlSaveFile_Click;
            pnlSaveFile.Paint += pnlSaveFile_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Baskerville Old Face", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(234, 224, 213);
            label3.Location = new Point(13, 31);
            label3.Name = "label3";
            label3.Size = new Size(134, 26);
            label3.TabIndex = 5;
            label3.Text = "SAVE FILE";
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = Properties.Resources.Save;
            pictureBox3.Location = new Point(62, -1);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 35);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // pnlNewFile
            // 
            pnlNewFile.BorderStyle = BorderStyle.FixedSingle;
            pnlNewFile.Controls.Add(label2);
            pnlNewFile.Controls.Add(pictureBox2);
            pnlNewFile.Location = new Point(203, 1);
            pnlNewFile.Name = "pnlNewFile";
            pnlNewFile.Size = new Size(168, 60);
            pnlNewFile.TabIndex = 6;
            pnlNewFile.Click += pnlNewFile_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Baskerville Old Face", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(234, 224, 213);
            label2.Location = new Point(13, 31);
            label2.Name = "label2";
            label2.Size = new Size(130, 26);
            label2.TabIndex = 5;
            label2.Text = "NEW FILE";
            label2.Click += label2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = Properties.Resources.New;
            pictureBox2.Location = new Point(62, -1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 35);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(34, 51, 59);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Baskerville Old Face", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(234, 224, 213);
            button1.Location = new Point(1417, 7);
            button1.Name = "button1";
            button1.Size = new Size(215, 45);
            button1.TabIndex = 3;
            button1.Text = "PREVIEW";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Baskerville Old Face", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(234, 224, 213);
            label1.Location = new Point(5, 7);
            label1.Name = "label1";
            label1.Size = new Size(127, 45);
            label1.TabIndex = 1;
            label1.Text = "Editor";
            // 
            // rtContent
            // 
            rtContent.BackColor = Color.FromArgb(234, 224, 213);
            rtContent.BorderStyle = BorderStyle.FixedSingle;
            rtContent.Font = new Font("Bell MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rtContent.ForeColor = Color.FromArgb(34, 51, 59);
            rtContent.Location = new Point(-3, 58);
            rtContent.Name = "rtContent";
            rtContent.Size = new Size(1694, 647);
            rtContent.TabIndex = 3;
            rtContent.Text = "";
            rtContent.TextChanged += rtContent_TextChanged;
            // 
            // Editor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 224, 213);
            ClientSize = new Size(1689, 702);
            Controls.Add(rtContent);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Editor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Editor";
            Load += Editor_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            pnlHTMLExport.ResumeLayout(false);
            pnlHTMLExport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            pnlSaveFile.ResumeLayout(false);
            pnlSaveFile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlNewFile.ResumeLayout(false);
            pnlNewFile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label1;
        private Button button1;
        private RichTextBox rtContent;
        private Panel pnlNewFile;
        private Label label2;
        private PictureBox pictureBox2;
        private Panel pnlSaveFile;
        private Label label3;
        private PictureBox pictureBox3;
        private Panel pnlHTMLExport;
        private Label label4;
        private PictureBox pictureBox4;
        private Panel panel2;
        private Label label5;
        private PictureBox pictureBox5;
    }
}