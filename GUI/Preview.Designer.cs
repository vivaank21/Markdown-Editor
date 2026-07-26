namespace MarkdownPreviewer.GUI
{
    partial class Preview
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
            CloseApp = new PictureBox();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CloseApp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 51, 59);
            panel1.Controls.Add(CloseApp);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1583, 63);
            panel1.TabIndex = 0;
            // 
            // CloseApp
            // 
            CloseApp.BorderStyle = BorderStyle.FixedSingle;
            CloseApp.Image = Properties.Resources.closeIcon;
            CloseApp.Location = new Point(1525, 4);
            CloseApp.Name = "CloseApp";
            CloseApp.Size = new Size(53, 53);
            CloseApp.SizeMode = PictureBoxSizeMode.StretchImage;
            CloseApp.TabIndex = 6;
            CloseApp.TabStop = false;
            CloseApp.Click += CloseApp_Click;
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(0, 63);
            webView21.Name = "webView21";
            webView21.Size = new Size(1583, 640);
            webView21.TabIndex = 1;
            webView21.ZoomFactor = 1D;
            // 
            // Preview
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 224, 213);
            ClientSize = new Size(1582, 702);
            Controls.Add(webView21);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Preview";
            Text = "Preview";
            Load += Preview_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CloseApp).EndInit();
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox CloseApp;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
    }
}