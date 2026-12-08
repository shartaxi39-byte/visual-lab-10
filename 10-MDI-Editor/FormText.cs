namespace MdiEditor;

public sealed partial class FormText : Form
{
    public RichTextBox Editor => editorBox;
    public string? FileName { get; private set; }
    private string? find;
    public FormText() => InitializeComponent();
    private void EditorTextChanged(object? sender, EventArgs e) => UpdateTitle();
    public void LoadPath(string path)
    {
        if (IsRtf(path)) Editor.LoadFile(path, RichTextBoxStreamType.RichText);
        else Editor.Text = File.ReadAllText(path);
        FileName = path;
        Editor.Modified = false;
        UpdateTitle();
    }
    public void SavePath(string path)
    {
        if (IsRtf(path)) Editor.SaveFile(path, RichTextBoxStreamType.RichText);
        else File.WriteAllText(path, Editor.Text);
        FileName = path;
        Editor.Modified = false;
        UpdateTitle();
    }
    private static bool IsRtf(string path) => ".rtf".Equals(Path.GetExtension(path), StringComparison.OrdinalIgnoreCase);
    public bool Search(string? query)
    {
        if (!string.IsNullOrWhiteSpace(query)) find = query;
        if (string.IsNullOrEmpty(find)) return false;
        int start = Math.Min(Editor.TextLength, Editor.SelectionStart + Editor.SelectionLength);
        int pos = Editor.Text.IndexOf(find, start, StringComparison.CurrentCultureIgnoreCase);
        if (pos < 0 && start > 0) pos = Editor.Text.IndexOf(find, StringComparison.CurrentCultureIgnoreCase);
        if (pos < 0) return false;
        Editor.Select(pos, find.Length);
        Editor.ScrollToCaret();
        return true;
    }
    public string Status()
    {
        int position = Editor.SelectionStart;
        int line = Editor.GetLineFromCharIndex(position);
        int prefix = Math.Max(0, Editor.GetFirstCharIndexFromLine(line));
        return $"Мөр {line+1}, багана {position-prefix+1}   |   Тэмдэгт: {Editor.TextLength}";
    }
    private void UpdateTitle()
    {
        Text = (FileName is null ? "Шинэ баримт" : Path.GetFileName(FileName)) + (Editor.Modified ? " *" : "");
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Editor.Modified && MessageBox.Show(this,"Хадгалаагүй өөрчлөлтийг хаях уу?","Баримт хаах",
            MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) e.Cancel=true;
        base.OnFormClosing(e);
    }
}
