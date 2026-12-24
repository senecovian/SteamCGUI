namespace SteamCGUI.Forms
{
    partial class CommandDialog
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
            layout = new System.Windows.Forms.TableLayoutPanel();
            editor = new SteamCGUI.Controls.CommandEditor();
            buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            closeButton = new System.Windows.Forms.Button();
            runButton = new System.Windows.Forms.Button();
            scriptButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(editor, 0, 0);
            layout.Controls.Add(buttonPanel, 0, 1);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowCount = 2;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.Padding = new System.Windows.Forms.Padding(6);
            editor.Name = "editor";
            editor.TabIndex = 1;
            editor.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(runButton);
            buttonPanel.Controls.Add(scriptButton);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.TabIndex = 2;
            buttonPanel.AutoSize = true;
            buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 3;
            closeButton.AutoSize = true;
            closeButton.Text = "Cancel";
            closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            runButton.Name = "runButton";
            runButton.TabIndex = 4;
            runButton.AutoSize = true;
            runButton.Text = "Run";
            runButton.Click += RunButton_Click;
            scriptButton.Name = "scriptButton";
            scriptButton.TabIndex = 5;
            scriptButton.AutoSize = true;
            scriptButton.Text = "Add to script";
            scriptButton.Click += ScriptButton_Click;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "CommandDialog";
            Text = "Command";
            ClientSize = new System.Drawing.Size(560, 440);
            MinimumSize = new System.Drawing.Size(420, 340);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            AcceptButton = runButton;
            CancelButton = closeButton;
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private SteamCGUI.Controls.CommandEditor editor;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button runButton;
        private System.Windows.Forms.Button scriptButton;
    }
}
