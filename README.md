# Markdown Previewer

A lightweight Windows desktop app for writing Markdown and instantly previewing it as styled HTML — built with **C# / .NET (Windows Forms)**. Write notes or documents in a distraction-free editor, preview them live in an embedded browser, and export the result to **HTML** or **PDF**.

## Features

- **Rich Markdown editor** — a dedicated editor window for writing `.md` content, with unsaved-changes protection (prompts to Save / Don't Save / Cancel via a custom dialog).
- **Live HTML preview** — renders Markdown to HTML using [Markdig](https://github.com/xoofx/markdig) (with advanced extensions: tables, footnotes, task lists, etc.) and displays it in an embedded **WebView2** browser control.
- **Mermaid diagram support** — the preview page loads Mermaid.js so fenced diagram blocks render as flowcharts/graphs.
- **File save/load** — save your work as `.md` or `.txt` files.
- **Export to HTML** — save the rendered output as a standalone `.html` file.
- **Export to PDF** — generate a PDF of your document using PDFsharp.
- **Quick notes panel** — a simple notes area on the main screen for jotting down plain text and saving it separately.
- **Custom styled dialogs** — a themed confirmation dialog (Save / Don't Save / Cancel) instead of the default Windows message box.

## Tech Stack

| Component | Technology |
|---|---|
| UI Framework | .NET (net10.0-windows), Windows Forms |
| Markdown → HTML | [Markdig](https://www.nuget.org/packages/Markdig) |
| HTML Rendering | [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) (WPF/WinForms control) |
| PDF Export | [PDFsharp-MigraDoc-GDI](https://www.nuget.org/packages/PDFsharp-MigraDoc-GDI) |
| Diagrams | Mermaid.js (loaded via CDN in the preview HTML) |

## Project Structure

```
MarkdownPreviewer/
├── Program.cs                 # App entry point
├── GUI/
│   ├── MainForm.cs/.resx      # Landing screen (notes, launch editor)
│   ├── Editor.cs/.resx        # Markdown editor (new/save/export actions)
│   └── Preview.cs/.resx       # WebView2-based live preview window
├── Helper/
│   ├── MarkdownHelper.cs      # Markdown → styled HTML conversion
│   ├── PDFHelper.cs           # Plain-text-to-PDF export via PDFsharp
│   ├── CustomDialog.cs/.resx  # Custom Save/Don't Save/Cancel dialog
│   ├── DialogHelper.cs        # Helper to show the custom dialog
│   └── DialogAnswer.cs        # Enum: Save / DontSave / Cancel
├── Resources/                 # Icons and images (New, Save, HTML, PDF, close, etc.)
└── MarkdownPreviewer.csproj
```

## Requirements

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or later, matching `net10.0-windows`)
- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) (usually preinstalled on modern Windows; the app depends on it for the live preview)

## Getting Started

1. Clone or download this repository.
2. Open `MarkdownPreviewer.slnx` in Visual Studio (2022+ recommended), or build from the CLI:
   ```bash
   dotnet build
   ```
3. Run the app:
   ```bash
   dotnet run --project MarkdownPreviewer
   ```
4. From the main screen, click **Open Editor** to start writing Markdown.
5. Use the toolbar in the editor to:
   - **New** — start a fresh document (prompts to save unsaved changes)
   - **Save** — save as `.md`/`.txt`
   - **Preview** — open the live HTML preview
   - **Export HTML** — save the rendered output as `.html`
   - **Export PDF** — save the document as `.pdf`

## Notes

- The PDF export currently renders the raw Markdown text (monospace, paginated) rather than the fully styled HTML — useful as a quick plain-text export, with room to grow into a fully styled PDF renderer.
- The live preview and HTML export use the same Markdown-to-HTML pipeline, so what you see in the preview matches the exported HTML.
