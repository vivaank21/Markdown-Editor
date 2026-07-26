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
    public partial class Preview : Form
    {
        public Preview()
        {
            InitializeComponent();
        }

        private void CloseApp_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public async Task ShowPreview(string markdown)
        {
            await webView21.EnsureCoreWebView2Async();

            string html = MarkdownHelper.GetHtml(markdown);

            webView21.NavigateToString(html);
        }

        private void Preview_Load(object sender, EventArgs e)
        {

        }
    }
}
