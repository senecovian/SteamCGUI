namespace SteamCGUI.Forms
{
    partial class PromptDialog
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
            promptLabel = new System.Windows.Forms.Label();
            inputBox = new System.Windows.Forms.TextBox();
            buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            closeButton = new System.Windows.Forms.Button();
            submitButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(promptLabel, 0, 0);
            layout.Controls.Add(inputBox, 0, 1);
            layout.Controls.Add(buttonPanel, 0, 2);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.AutoSize = true;
            layout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            layout.RowCount = 3;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.Padding = new System.Windows.Forms.Padding(8);
            promptLabel.Name = "promptLabel";
            promptLabel.TabIndex = 1;
            promptLabel.AutoSize = true;
            promptLabel.MaximumSize = new System.Drawing.Size(374, 0);
            inputBox.Name = "inputBox";
            inputBox.TabIndex = 2;
            inputBox.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(submitButton);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.TabIndex = 3;
            buttonPanel.AutoSize = true;
            buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 4;
            closeButton.AutoSize = true;
            closeButton.Text = "Cancel";
            closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            submitButton.Name = "submitButton";
            submitButton.TabIndex = 5;
            submitButton.AutoSize = true;
            submitButton.Text = "Continue";
            submitButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "PromptDialog";
            Text = "Steam sign-in";
            ClientSize = new System.Drawing.Size(400, 120);
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            AcceptButton = submitButton;
            CancelButton = closeButton;
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label promptLabel;
        private System.Windows.Forms.TextBox inputBox;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button submitButton;
    }
}
