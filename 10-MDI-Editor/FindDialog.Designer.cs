#nullable disable
namespace MdiEditor;

public sealed partial class FindDialog
{
    private TextBox queryBox;
    private Button okButton;
    private Button cancelAction;

    private void InitializeComponent()
    {
        queryBox = new TextBox();
        queryBox.Name = "queryBox";
        okButton = new Button();
        okButton.Name = "okButton";
        cancelAction = new Button();
        cancelAction.Name = "cancelAction";
        SuspendLayout();
        queryBox.Location = new Point(12, 12);
        queryBox.Width = 320;
        okButton.Text = "Хайх";
        okButton.DialogResult = DialogResult.OK;
        okButton.Location = new Point(172, 50);
        cancelAction.Text = "Болих";
        cancelAction.DialogResult = DialogResult.Cancel;
        cancelAction.Location = new Point(257, 50);
        Controls.Add(queryBox);
        Controls.Add(okButton);
        Controls.Add(cancelAction);
        AcceptButton = okButton;
        CancelButton = cancelAction;
        Text = "Хайх";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(345, 95);
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FindDialog";
        ResumeLayout(false);
        PerformLayout();
    }
}
