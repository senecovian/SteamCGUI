namespace SteamCGUI.Forms
{
    partial class CollectionDialog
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
            titleLabel = new System.Windows.Forms.Label();
            itemsList = new System.Windows.Forms.CheckedListBox();
            toggleButton = new System.Windows.Forms.Button();
            buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            closeButton = new System.Windows.Forms.Button();
            addButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(titleLabel, 0, 0);
            layout.SetColumnSpan(titleLabel, 2);
            layout.Controls.Add(itemsList, 0, 1);
            layout.SetColumnSpan(itemsList, 2);
            layout.Controls.Add(toggleButton, 0, 2);
            layout.Controls.Add(buttonPanel, 1, 2);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowCount = 3;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.Padding = new System.Windows.Forms.Padding(6);
            titleLabel.Name = "titleLabel";
            titleLabel.TabIndex = 1;
            titleLabel.AutoSize = true;
            titleLabel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            itemsList.Name = "itemsList";
            itemsList.TabIndex = 2;
            itemsList.Dock = System.Windows.Forms.DockStyle.Fill;
            itemsList.CheckOnClick = true;
            itemsList.IntegralHeight = false;
            toggleButton.Name = "toggleButton";
            toggleButton.TabIndex = 3;
            toggleButton.AutoSize = true;
            toggleButton.Text = "Invert selection";
            toggleButton.Click += ToggleButton_Click;
            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(addButton);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.TabIndex = 4;
            buttonPanel.AutoSize = true;
            buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 5;
            closeButton.AutoSize = true;
            closeButton.Text = "Cancel";
            closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            addButton.Name = "addButton";
            addButton.TabIndex = 6;
            addButton.AutoSize = true;
            addButton.Text = "Add selected";
            addButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "CollectionDialog";
            Text = "Collection";
            ClientSize = new System.Drawing.Size(560, 480);
            MinimumSize = new System.Drawing.Size(400, 300);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            AcceptButton = addButton;
            CancelButton = closeButton;
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.CheckedListBox itemsList;
        private System.Windows.Forms.Button toggleButton;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button addButton;
    }
}
