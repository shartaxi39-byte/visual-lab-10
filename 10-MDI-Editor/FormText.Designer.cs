#nullable disable
namespace MdiEditor;

public sealed partial class FormText
{
    private RichTextBox editorBox;

    private void InitializeComponent()
    {
        editorBox = new RichTextBox();
        editorBox.Name = "editorBox";
        SuspendLayout();
        editorBox.Dock = DockStyle.Fill;
        editorBox.AcceptsTab = true;
        editorBox.WordWrap = false;
        editorBox.DetectUrls = false;
        editorBox.HideSelection = false;
        editorBox.TextChanged += EditorTextChanged;
        Controls.Add(editorBox);
        Text = "Шинэ баримт";
        ClientSize = new Size(490, 310);
        Name = "FormText";
        ResumeLayout(false);
        PerformLayout();
    }
}
