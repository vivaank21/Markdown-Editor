using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace MarkdownPreviewer.Helper
{
    public static class PdfHelper
    {
        public static void ExportToPdf(string text, string filePath)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Markdown Document";

            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont font = new XFont("Consolas", 11);

            double margin = 40;
            double y = margin;
            double lineHeight = 18;

            foreach (string line in text.Replace("\r", "").Split('\n'))
            {
                if (y > page.Height - margin)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    y = margin;
                }

                gfx.DrawString(
                    line,
                    font,
                    XBrushes.Black,
                    new XPoint(margin, y));

                y += lineHeight;
            }

            document.Save(filePath);
        }
    }
}