using Markdig;
using System.Reflection;

namespace MarkdownPreviewer.Helper
{
    public static class MarkdownHelper
    {
        public static string GetHtml(string markdown)
        {
            var pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();
            string body = Markdown.ToHtml(markdown,pipeline);

            return $@"
                <!DOCTYPE html>
                    <html>
                        <head>

                        <meta charset='UTF-8'>

                        <style>

                            body
                            {{
                                font-family:'Segoe UI';
                                margin:40px;
                                line-height:1.8;
                                background:white;
                                color:#222;
                            }}

                            img
                            {{
                                max-width:100%;
                            }}

                            pre
                            {{
                                background:#f5f5f5;
                                padding:15px;
                                border-radius:8px;
                            }}

                            code
                            {{
                                background:#efefef;
                                padding:2px 5px;
                            }}

                            table
                            {{
                                border-collapse:collapse;
                                width:100%;
                            }}

                            th,td
                            {{
                                border:1px solid #ccc;
                                padding:8px;
                            }}

                            blockquote
                            {{
                                border - left:5px solid #3b82f6;
                                padding-left:15px;
                                color:#666;
                            }}

                    </style>

                </head>

            <body>

                {body}
                <script type=""module"">
                    import mermaid from 'https://cdn.jsdelivr.net/npm/mermaid@11/dist/mermaid.esm.min.mjs';
                    mermaid.initialize({{ startOnLoad: true }});
                </script>   

            </body>

    </html>";
        }
    }
}