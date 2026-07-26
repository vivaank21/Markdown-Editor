namespace MarkdownPreviewer.Helper
{
    partial class CustomDialog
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
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            btnCancel = new Button();
            dntSavebtn = new Button();
            Savebtn = new Button();
            lblMessage = new Label();
            lblTitle = new Label();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.customdailog;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(600, 335);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 224, 213);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(dntSavebtn);
            panel1.Controls.Add(Savebtn);
            panel1.Controls.Add(lblMessage);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(93, 85);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 189);
            panel1.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(34, 51, 59);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(234, 224, 213);
            btnCancel.Location = new Point(298, 137);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // dntSavebtn
            // 
            dntSavebtn.BackColor = Color.FromArgb(34, 51, 59);
            dntSavebtn.FlatStyle = FlatStyle.Flat;
            dntSavebtn.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dntSavebtn.ForeColor = Color.FromArgb(234, 224, 213);
            dntSavebtn.Location = new Point(147, 137);
            dntSavebtn.Name = "dntSavebtn";
            dntSavebtn.Size = new Size(120, 29);
            dntSavebtn.TabIndex = 4;
            dntSavebtn.Text = "DON'T SAVE";
            dntSavebtn.UseVisualStyleBackColor = false;
            dntSavebtn.Click += dntSavebtn_Click;
            // 
            // Savebtn
            // 
            Savebtn.BackColor = Color.FromArgb(34, 51, 59);
            Savebtn.FlatStyle = FlatStyle.Flat;
            Savebtn.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Savebtn.ForeColor = Color.FromArgb(234, 224, 213);
            Savebtn.Location = new Point(20, 137);
            Savebtn.Name = "Savebtn";
            Savebtn.Size = new Size(94, 29);
            Savebtn.TabIndex = 3;
            Savebtn.Text = "SAVE";
            Savebtn.UseVisualStyleBackColor = false;
            Savebtn.Click += Savebtn_Click;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = Color.FromArgb(34, 51, 59);
            lblMessage.Location = new Point(54, 52);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(319, 59);
            lblMessage.TabIndex = 2;
            lblMessage.Text = "Do you want to save change you made in your document?";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(34, 51, 59);
            lblTitle.Location = new Point(157, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(149, 23);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Unsaved Changes";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gray;
            panel2.Location = new Point(-1, 35);
            panel2.Name = "panel2";
            panel2.Size = new Size(427, 1);
            panel2.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(234, 224, 213);
            pictureBox2.Image = Properties.Resources.closeIcon;
            pictureBox2.Location = new Point(546, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(54, 43);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // CustomDialog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 291);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Load += CustomDialog_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Label lblMessage;
        private Label lblTitle;
        private Panel panel2;
        private Button btnCancel;
        private Button dntSavebtn;
        private Button Savebtn;
        private PictureBox pictureBox2;
    }
}
