namespace SteamCGUI.Forms
{
    partial class AboutDialog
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
            nameLabel = new System.Windows.Forms.Label();
            noteLabel = new System.Windows.Forms.Label();
            licenseBox = new System.Windows.Forms.TextBox();
            closeButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(nameLabel, 0, 0);
            layout.Controls.Add(noteLabel, 0, 1);
            layout.Controls.Add(licenseBox, 0, 2);
            layout.Controls.Add(closeButton, 0, 3);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowCount = 4;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.Padding = new System.Windows.Forms.Padding(8);
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 1;
            nameLabel.AutoSize = true;
            nameLabel.Text = "SteamCGUI";
            noteLabel.Name = "noteLabel";
            noteLabel.TabIndex = 2;
            noteLabel.AutoSize = true;
            noteLabel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            noteLabel.Text = "Free software under the GNU Lesser General Public License, version 2.1. Not affiliated with Valve.";
            licenseBox.Name = "licenseBox";
            licenseBox.TabIndex = 3;
            licenseBox.Dock = System.Windows.Forms.DockStyle.Fill;
            licenseBox.Multiline = true;
            licenseBox.ReadOnly = true;
            licenseBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            licenseBox.MaxLength = 0;
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 4;
            closeButton.AutoSize = true;
            closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            closeButton.Text = "Close";
            closeButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "AboutDialog";
            Text = "About SteamCGUI";
            ClientSize = new System.Drawing.Size(620, 460);
            MinimumSize = new System.Drawing.Size(420, 300);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            AcceptButton = closeButton;
            CancelButton = closeButton;
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label noteLabel;
        private System.Windows.Forms.TextBox licenseBox;
        private System.Windows.Forms.Button closeButton;
    }
}
