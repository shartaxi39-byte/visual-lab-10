namespace MdiEditor;

public sealed partial class FindDialog : Form
{
    public FindDialog() => InitializeComponent();
    public string Query => queryBox.Text;
}
