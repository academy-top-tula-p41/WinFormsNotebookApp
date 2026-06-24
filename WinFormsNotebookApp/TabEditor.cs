using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsNotebookApp
{
    public class TabEditor
    {
        public TabPage Page { get; private set; } = null!;
        public TextBox Editor { get; private set; } = null!;
        public string FilePath { get; set; } = string.Empty;
        
        string fileName = string.Empty;

        public bool IsNew { get; set; } = true;
        public bool IsSave { get; set; } = true;

        public TabEditor(NotebookForm form, string filePath = "")
        {

            Editor = new TextBox();
            Editor.Multiline = true;
            Editor.Dock = DockStyle.Fill;
            Editor.WordWrap = true;
            Editor.ScrollBars = ScrollBars.Both;

            Editor.ContextMenuStrip = form.contextMenuStripTabEditor;
            Editor.TextChanged += (sender, e) =>
            {
                if(IsSave)
                {
                    Page.Text += " *";
                    IsSave = false;
                }
            };

            Editor.MouseWheel += (sender, e) =>
            {
                if((Control.ModifierKeys & Keys.Control) == Keys.Control)
                {
                    if(e.Delta > 0)
                    {
                        float fontSize = Editor.Font.Size;
                        Editor.Font = new Font(Editor.Font.FontFamily,
                                                fontSize * 1.1f,
                                                Editor.Font.Style);
                    }
                    else
                    {
                        float fontSize = Editor.Font.Size;
                        Editor.Font = new Font(Editor.Font.FontFamily,
                                                fontSize * 0.9f,
                                                Editor.Font.Style);
                    }
                        
                }
            };

            Page = new TabPage();
            Page.Dock = DockStyle.Fill;

            Page.Controls.Add(Editor);
            form.tabControlEditors.TabPages.Add(Page);

            FilePath = filePath;
            fileName = filePath.Substring(filePath.LastIndexOf('\\') + 1);
            Page.Text = fileName;

        }
    }
}
