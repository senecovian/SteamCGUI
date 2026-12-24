namespace SteamCGUI.Pages
{
    partial class ScriptsPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolStrip = new System.Windows.Forms.ToolStrip();
            newButton = new System.Windows.Forms.ToolStripButton();
            openButton = new System.Windows.Forms.ToolStripButton();
            saveButton = new System.Windows.Forms.ToolStripButton();
            saveAsButton = new System.Windows.Forms.ToolStripButton();
            separator = new System.Windows.Forms.ToolStripSeparator();
            runButton = new System.Windows.Forms.ToolStripButton();
            templateButton = new System.Windows.Forms.ToolStripDropDownButton();
            serverItem = new System.Windows.Forms.ToolStripMenuItem();
            workshopItem = new System.Windows.Forms.ToolStripMenuItem();
            buildItem = new System.Windows.Forms.ToolStripMenuItem();
            separator2 = new System.Windows.Forms.ToolStripSeparator();
            copyButton = new System.Windows.Forms.ToolStripButton();
            batchButton = new System.Windows.Forms.ToolStripButton();
            fileLabel = new System.Windows.Forms.ToolStripLabel();
            editorBox = new System.Windows.Forms.TextBox();
            openDialog = new System.Windows.Forms.OpenFileDialog();
            saveDialog = new System.Windows.Forms.SaveFileDialog();
            batchDialog = new System.Windows.Forms.SaveFileDialog();
            toolStrip.SuspendLayout();
            SuspendLayout();
            toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { newButton, openButton, saveButton, saveAsButton, separator, runButton, templateButton, separator2, copyButton, batchButton, fileLabel });
            toolStrip.Name = "toolStrip";
            toolStrip.TabIndex = 0;
            toolStrip.Dock = System.Windows.Forms.DockStyle.Top;
            toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            newButton.Name = "newButton";
            newButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            newButton.Text = "New";
            newButton.Click += NewButton_Click;
            openButton.Name = "openButton";
            openButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            openButton.Text = "Open...";
            openButton.Click += OpenButton_Click;
            saveButton.Name = "saveButton";
            saveButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            saveButton.Text = "Save";
            saveButton.Click += SaveButton_Click;
            saveAsButton.Name = "saveAsButton";
            saveAsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            saveAsButton.Text = "Save as...";
            saveAsButton.Click += SaveAsButton_Click;
            separator.Name = "separator";
            runButton.Name = "runButton";
            runButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            runButton.Text = "Run script";
            runButton.Click += RunButton_Click;
            templateButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { serverItem, workshopItem, buildItem });
            templateButton.Name = "templateButton";
            templateButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            templateButton.Text = "Insert template";
            serverItem.Name = "serverItem";
            serverItem.Text = "Install or update a dedicated server";
            serverItem.Click += ServerItem_Click;
            workshopItem.Name = "workshopItem";
            workshopItem.Text = "Download a Workshop item";
            workshopItem.Click += WorkshopItem_Click;
            buildItem.Name = "buildItem";
            buildItem.Text = "Upload an app build";
            buildItem.Click += BuildItem_Click;
            separator2.Name = "separator2";
            copyButton.Name = "copyButton";
            copyButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            copyButton.Text = "Copy as command line";
            copyButton.Click += CopyButton_Click;
            batchButton.Name = "batchButton";
            batchButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            batchButton.Text = "Export batch file...";
            batchButton.Click += BatchButton_Click;
            fileLabel.Name = "fileLabel";
            fileLabel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            fileLabel.Text = "Unsaved script";
            editorBox.Name = "editorBox";
            editorBox.TabIndex = 1;
            editorBox.Dock = System.Windows.Forms.DockStyle.Fill;
            editorBox.Multiline = true;
            editorBox.AcceptsReturn = true;
            editorBox.AcceptsTab = true;
            editorBox.WordWrap = false;
            editorBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            editorBox.MaxLength = 0;
            editorBox.Font = new System.Drawing.Font("Consolas", 9F);
            editorBox.TextChanged += EditorBox_TextChanged;
            openDialog.Filter = "SteamCMD scripts (*.txt)|*.txt|All files (*.*)|*.*";
            saveDialog.Filter = "SteamCMD scripts (*.txt)|*.txt";
            saveDialog.DefaultExt = "txt";
            batchDialog.Filter = "Batch files (*.bat)|*.bat";
            batchDialog.DefaultExt = "bat";
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(editorBox);
            Controls.Add(toolStrip);
            Name = "ScriptsPage";
            Size = new System.Drawing.Size(960, 540);
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton newButton;
        private System.Windows.Forms.ToolStripButton openButton;
        private System.Windows.Forms.ToolStripButton saveButton;
        private System.Windows.Forms.ToolStripButton saveAsButton;
        private System.Windows.Forms.ToolStripSeparator separator;
        private System.Windows.Forms.ToolStripButton runButton;
        private System.Windows.Forms.ToolStripDropDownButton templateButton;
        private System.Windows.Forms.ToolStripMenuItem serverItem;
        private System.Windows.Forms.ToolStripMenuItem workshopItem;
        private System.Windows.Forms.ToolStripMenuItem buildItem;
        private System.Windows.Forms.ToolStripSeparator separator2;
        private System.Windows.Forms.ToolStripButton copyButton;
        private System.Windows.Forms.ToolStripButton batchButton;
        private System.Windows.Forms.ToolStripLabel fileLabel;
        private System.Windows.Forms.TextBox editorBox;
        private System.Windows.Forms.OpenFileDialog openDialog;
        private System.Windows.Forms.SaveFileDialog saveDialog;
        private System.Windows.Forms.SaveFileDialog batchDialog;
    }
}
