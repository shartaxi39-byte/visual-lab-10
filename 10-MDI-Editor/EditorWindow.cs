namespace MdiEditor;

public sealed partial class EditorWindow : Form
{
    private FormText? Doc => ActiveMdiChild as FormText;

    public EditorWindow() => InitializeComponent();

    private void NewItemClick(object? sender, EventArgs e) => RunCommand(() => OpenText(null));
    private void OpenItemClick(object? sender, EventArgs e) => RunCommand(() => OpenChooser());
    private void SaveItemClick(object? sender, EventArgs e) => RunCommand(() => Save(false));
    private void SaveAsItemClick(object? sender, EventArgs e) => RunCommand(() => Save(true));
    private void ExitItemClick(object? sender, EventArgs e) => RunCommand(() => Close());
    private void UndoItemClick(object? sender, EventArgs e) => RunCommand(() => Doc?.Editor.Undo());
    private void RedoItemClick(object? sender, EventArgs e) => RunCommand(() => Doc?.Editor.Redo());
    private void CutItemClick(object? sender, EventArgs e) => RunCommand(() => Doc?.Editor.Cut());
    private void CopyItemClick(object? sender, EventArgs e) => RunCommand(() => Doc?.Editor.Copy());
    private void PasteClick(object? sender, EventArgs e) => RunCommand(() => Doc?.Editor.Paste());
    private void SelectAllItemClick(object? sender, EventArgs e) => RunCommand(() => Doc?.Editor.SelectAll());
    private void FindItemClick(object? sender, EventArgs e) => RunCommand(() => Find());
    private void FindNextItemClick(object? sender, EventArgs e) => RunCommand(() => FindNext(null));
    private void FontItemClick(object? sender, EventArgs e) => RunCommand(() => FormatFont());
    private void ColorItemClick(object? sender, EventArgs e) => RunCommand(() => FormatColor());
    private void LeftItemClick(object? sender, EventArgs e) => RunCommand(() => Align(HorizontalAlignment.Left));
    private void CenterItemClick(object? sender, EventArgs e) => RunCommand(() => Align(HorizontalAlignment.Center));
    private void RightItemClick(object? sender, EventArgs e) => RunCommand(() => Align(HorizontalAlignment.Right));
    private void ZoomInItemClick(object? sender, EventArgs e) => RunCommand(() => Zoom(0.2f));
    private void ZoomOutItemClick(object? sender, EventArgs e) => RunCommand(() => Zoom(-0.2f));
    private void IconsItemClick(object? sender, EventArgs e) => RunCommand(() => LayoutMdi(MdiLayout.ArrangeIcons));
    private void CascadeItemClick(object? sender, EventArgs e) => RunCommand(() => LayoutMdi(MdiLayout.Cascade));
    private void HorizontalItemClick(object? sender, EventArgs e) => RunCommand(() => LayoutMdi(MdiLayout.TileHorizontal));
    private void VerticalItemClick(object? sender, EventArgs e) => RunCommand(() => LayoutMdi(MdiLayout.TileVertical));
    private void CloseAllItemClick(object? sender, EventArgs e) => RunCommand(() => CloseAll());

    private void EditMenuOpening(object? sender, EventArgs e) => RunCommand(() => paste.Enabled = Doc is not null && Clipboard.ContainsText());
    private void ChildActivated(object? sender, EventArgs e) => RefreshStatus();
    private void CloseAll()
    {
        foreach (var child in MdiChildren) { child.Close(); if (!child.IsDisposed) break; }
    }

    private void RunCommand(Action action)
    {
        try { action(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or System.Runtime.InteropServices.ExternalException)
        { MessageBox.Show(this, e.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private FormText OpenText(string? path)
    {
        var form = new FormText();
        try
        {
            if(path is not null) form.LoadPath(path);
            form.MdiParent = this;
            form.Editor.SelectionChanged += (_,_) => RefreshStatus();
            form.Editor.TextChanged += (_,_) => RefreshStatus();
            form.Show();
            RefreshStatus();
            return form;
        }
        catch { form.Dispose(); throw; }
    }

    private void OpenChooser()
    {
        using var dialog = new OpenFileDialog {
            Filter="Дэмжих файлууд|*.txt;*.rtf;*.md;*.png;*.jpg;*.jpeg;*.bmp;*.gif|Текст|*.txt;*.rtf;*.md|Зураг|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Бүх файл|*.*"
        };
        if (dialog.ShowDialog(this)!=DialogResult.OK) return;
        string extension=Path.GetExtension(dialog.FileName).ToLowerInvariant();
        if (extension is ".png" or ".jpg" or ".jpeg" or ".bmp" or ".gif") OpenImage(dialog.FileName);
        else OpenText(dialog.FileName);
    }

    private FormImage OpenImage(string path)
    {
        var image = new FormImage(path) { MdiParent = this };
        image.Show();
        return image;
    }

    private void Save(bool choosePath)
    {
        if (Doc is not { } doc) return;
        if (!choosePath && doc.FileName is { } existing) { doc.SavePath(existing); return; }
        using var dialog = new SaveFileDialog {
            FileName=doc.FileName is null ? "document.rtf" : Path.GetFileName(doc.FileName),
            Filter="Rich Text|*.rtf|Энгийн текст|*.txt|Markdown|*.md", DefaultExt="rtf", AddExtension=true
        };
        if (dialog.ShowDialog(this)==DialogResult.OK) doc.SavePath(dialog.FileName);
    }

    private void FormatFont()
    {
        if(Doc is not { } doc) return;
        using var dialog = new FontDialog {Font=doc.Editor.SelectionFont ?? doc.Editor.Font};
        if(dialog.ShowDialog(this)==DialogResult.OK) doc.Editor.SelectionFont=dialog.Font;
    }

    private void FormatColor()
    {
        if(Doc is not { } doc) return;
        using var dialog = new ColorDialog {Color=doc.Editor.SelectionColor};
        if(dialog.ShowDialog(this)==DialogResult.OK) doc.Editor.SelectionColor=dialog.Color;
    }

    private void Align(HorizontalAlignment align) { if(Doc is { } doc) doc.Editor.SelectionAlignment=align; }
    private void Zoom(float delta) { if(Doc is { } doc) doc.Editor.ZoomFactor=Math.Clamp(doc.Editor.ZoomFactor+delta,.4f,4f); }
    private void RefreshStatus() => status.Text = Doc?.Status() ?? (ActiveMdiChild is FormImage ? "Зураг" : "Баримт нээгээгүй");
    private void Find()
    {
        if(Doc is null) return;
        using var prompt = new FindDialog();
        if (prompt.ShowDialog(this)==DialogResult.OK && !string.IsNullOrWhiteSpace(prompt.Query)) FindNext(prompt.Query);
    }
    private void FindNext(string? text)
    {
        if(Doc is { } doc && !doc.Search(text)) status.Text="Илэрц олдсонгүй";
    }

    internal void Verify(string folder)
    {
        Directory.CreateDirectory(folder);
        Show();
        var a=OpenText(null);
        a.Editor.Text="Монгол текст\nХайх үг. Хайх үг.";
        string txt=Path.Combine(folder,"Жишээ.txt");
        string rtf=Path.Combine(folder,"Жишээ.rtf");
        a.SavePath(txt); a.SavePath(rtf);
        var b=OpenText(txt);
        if(b.Editor.Text!=a.Editor.Text || !b.Text.Contains("Жишээ.txt")) throw new InvalidOperationException("Text open/save");
        var c=OpenText(rtf);
        c.Editor.Select(0,0);
        if (!c.Search("хайх") || c.Editor.SelectionStart <= 0) throw new InvalidOperationException("Find");
        int first=c.Editor.SelectionStart;
        if (!c.Search(null) || c.Editor.SelectionStart<=first || !c.Status().Contains("Мөр 2")) throw new InvalidOperationException("Find Next/status");
        using(var sample = new Bitmap(300,160))
        {
            using var g=Graphics.FromImage(sample);
            g.Clear(Color.White);
            using var paint=new SolidBrush(Color.DarkCyan);
            g.FillEllipse(paint,30,20,125,125);
            g.FillRectangle(Brushes.RoyalBlue,165,32,95,95);
            sample.Save(Path.Combine(folder,"Жишээ.png"));
        }
        OpenImage(Path.Combine(folder,"Жишээ.png"));
        foreach(var layout in new[] {MdiLayout.ArrangeIcons, MdiLayout.Cascade, MdiLayout.TileHorizontal, MdiLayout.TileVertical}) LayoutMdi(layout);
        if(MdiChildren.Length!=4 || !MdiChildren.Any(f=>f is FormImage)) throw new InvalidOperationException("MDI children");
        Application.DoEvents();
        using var screenshot=new Bitmap(Width,Height);
        DrawToBitmap(screenshot,new Rectangle(0,0,Width,Height));
        screenshot.Save(Path.Combine(folder,"MdiEditor-Run.png"));
        a.Editor.Modified=false; b.Editor.Modified=false; c.Editor.Modified=false;
        Close();
    }
}
