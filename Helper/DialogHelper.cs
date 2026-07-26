using System.Windows.Forms;

namespace MarkdownPreviewer.Helper
{
    public static class DialogHelper
    {
        public static DialogAnswer Show(
            Form owner,
            string title,
            string message)
        {
            using (CustomDialog dialog = new CustomDialog())
            {
                dialog.DialogTitle = title;
                dialog.DialogMessage = message;

                dialog.ShowDialog(owner);

                return dialog.Answer;
            }
        }
    }
}