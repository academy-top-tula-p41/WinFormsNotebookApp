namespace WinFormsNotebookApp
{
    public partial class NotebookForm : Form
    {
        static int pages = 0;
        List<TabEditor> tabEditors = new();
        public NotebookForm()
        {
            InitializeComponent();

            CreateNewTab();

            string filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.Filter = filter;
            saveFileDialog.Filter = filter;

            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;
            saveFileDialog.InitialDirectory = @"D:\";
            saveFileDialog.CreatePrompt = false;
            saveFileDialog.OverwritePrompt = false;

            fontDialog.ShowColor = true;
            
            colorDialog.FullOpen = true;
        }

        private void CreateNewTab()
        {

            TabEditor tabEditor = new(this, "noname " + (++pages));
            tabEditors.Add(tabEditor);
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewTab();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            var filePath = openFileDialog.FileName;
            TabEditor tabEditor = new(this, filePath);
            tabEditor.IsNew = false;
            tabEditor.Editor.Text = File.ReadAllText(filePath);
            tabEditors.Add(tabEditor);

            tabControlEditors.SelectedTab = tabEditor.Page;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabEditor currentTabEditor = tabEditors.FirstOrDefault(
                te => te.Page == tabControlEditors.SelectedTab)!;

            if (currentTabEditor.IsSave) return;

            string filePath;
            if (currentTabEditor.IsNew)
            {
                if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
                    return;
                filePath = saveFileDialog.FileName;
            }
            else
                filePath = currentTabEditor.FilePath;

            File.WriteAllText(filePath, currentTabEditor.Editor.Text);

            if (currentTabEditor.IsNew)
            {
                currentTabEditor.FilePath = filePath;
                currentTabEditor.Page.Text
                    = filePath.Substring(filePath.LastIndexOf('\\') + 1);
                currentTabEditor.IsNew = false;
            }
            else
            {
                string header = currentTabEditor.Page.Text;
                currentTabEditor.Page.Text = header.Remove(header.Length - 2);
            }

            currentTabEditor.IsSave = true;
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
                return;

            TabEditor currentTabEditor = tabEditors.FirstOrDefault(
                te => te.Page == tabControlEditors.SelectedTab)!;

            File.WriteAllText(saveFileDialog.FileName, currentTabEditor.Editor.Text);
            currentTabEditor.FilePath = saveFileDialog.FileName;

            if (!currentTabEditor.IsSave)
            {
                string header = currentTabEditor.Page.Text;
                currentTabEditor.Page.Text = header.Remove(header.Length - 2);
            }

            currentTabEditor.IsSave = true;
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabEditor currentTabEditor = tabEditors.FirstOrDefault(
                te => te.Page == tabControlEditors.SelectedTab)!;

            if (!currentTabEditor.IsSave)
            {
                var result = MessageBox.Show(
                    $"File {currentTabEditor.Page.Text} not saved. Save?",
                    "File not saved",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel)
                    return;

                if (result == DialogResult.Yes)
                {
                    string filePath;
                    if (currentTabEditor.IsNew)
                    {
                        if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
                            return;
                        filePath = saveFileDialog.FileName;
                    }
                    else
                        filePath = currentTabEditor.FilePath;

                    File.WriteAllText(filePath, currentTabEditor.Editor.Text);
                }

                tabEditors.Remove(currentTabEditor);
                tabControlEditors.Controls.Remove(currentTabEditor.Page);
            }
        }

        private void eToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (TabEditor currentTabEditor in tabEditors)
                if (!currentTabEditor.IsSave)
                    saveAsToolStripMenuItem_Click(null, null);
            this.Close();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog.ShowDialog() != DialogResult.OK)
                return;

            TabEditor currentTabEditor = tabEditors.FirstOrDefault(
                te => te.Page == tabControlEditors.SelectedTab)!;

            currentTabEditor.Editor.Font = fontDialog.Font;
            currentTabEditor.Editor.ForeColor = fontDialog.Color;
        }

        private void backgroundToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() != DialogResult.OK)
                return;

            TabEditor currentTabEditor = tabEditors.FirstOrDefault(
                te => te.Page == tabControlEditors.SelectedTab)!;

            currentTabEditor.Editor.BackColor = colorDialog.Color;
        }

        private void autoWrapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabEditor currentTabEditor = tabEditors.FirstOrDefault(
                te => te.Page == tabControlEditors.SelectedTab)!;

            if(sender is ToolStripMenuItem toolStripMenuItem)
            {
                currentTabEditor.Editor.WordWrap = toolStripMenuItem.Checked;
            }
        }
    }
}
