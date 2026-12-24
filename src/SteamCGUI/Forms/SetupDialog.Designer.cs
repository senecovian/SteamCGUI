namespace SteamCGUI.Forms
{
    partial class SetupDialog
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
            statusLabel = new System.Windows.Forms.Label();
            progressBar = new System.Windows.Forms.ProgressBar();
            closeButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(statusLabel, 0, 0);
            layout.Controls.Add(progressBar, 0, 1);
            layout.Controls.Add(closeButton, 0, 2);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.AutoSize = true;
            layout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 420F));
            layout.RowCount = 3;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.Padding = new System.Windows.Forms.Padding(8);
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 1;
            statusLabel.AutoSize = true;
            statusLabel.Text = "Downloading SteamCMD from Valve";
            progressBar.Name = "progressBar";
            progressBar.TabIndex = 2;
            progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            progressBar.Size = new System.Drawing.Size(400, 20);
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 3;
            closeButton.AutoSize = true;
            closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            closeButton.Text = "Cancel";
            closeButton.Click += CloseButton_Click;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "SetupDialog";
            Text = "Set up SteamCMD";
            ClientSize = new System.Drawing.Size(440, 110);
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            CancelButton = closeButton;
            Shown += SetupDialog_Shown;
            FormClosing += SetupDialog_FormClosing;
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button closeButton;
    }
}
