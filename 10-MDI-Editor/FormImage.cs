namespace MdiEditor;
public sealed partial class FormImage : Form
{
    public FormImage() => InitializeComponent();
    public FormImage(string path) : this()
    {
        using Image original = Image.FromFile(path);
        viewer.Image = new Bitmap(original);
        Text = Path.GetFileName(path);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing) { viewer.Image?.Dispose(); viewer.Image = null; }
        base.Dispose(disposing);
    }
}
