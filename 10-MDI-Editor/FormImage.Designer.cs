#nullable disable
namespace MdiEditor;

public sealed partial class FormImage
{
    private PictureBox viewer;

    private void InitializeComponent()
    {
        viewer = new PictureBox();
        viewer.Name = "viewer";
        SuspendLayout();
        viewer.Dock = DockStyle.Fill;
        viewer.SizeMode = PictureBoxSizeMode.Zoom;
        viewer.BackColor = Color.White;
        Controls.Add(viewer);
        Text = "Зураг";
        ClientSize = new Size(430, 330);
        Name = "FormImage";
        ResumeLayout(false);
        PerformLayout();
    }
}
