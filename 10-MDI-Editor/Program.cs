namespace MdiEditor;
static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new EditorWindow();
        if (args is ["--verify", var folder]) { form.Verify(folder); return; }
        Application.Run(form);
    }
}

