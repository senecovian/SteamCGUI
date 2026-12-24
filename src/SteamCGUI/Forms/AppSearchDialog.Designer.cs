namespace SteamCGUI.Forms
{
    partial class AppSearchDialog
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
            searchBox = new System.Windows.Forms.TextBox();
            searchButton = new System.Windows.Forms.Button();
            resultsGrid = new SteamCGUI.Controls.ThemedGrid();
            idColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            closeButton = new System.Windows.Forms.Button();
            chooseButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resultsGrid).BeginInit();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(searchBox, 0, 0);
            layout.Controls.Add(searchButton, 1, 0);
            layout.Controls.Add(resultsGrid, 0, 1);
            layout.SetColumnSpan(resultsGrid, 2);
            layout.Controls.Add(buttonPanel, 0, 2);
            layout.SetColumnSpan(buttonPanel, 2);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.RowCount = 3;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            layout.Padding = new System.Windows.Forms.Padding(6);
            searchBox.Name = "searchBox";
            searchBox.TabIndex = 1;
            searchBox.Dock = System.Windows.Forms.DockStyle.Fill;
            searchBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            searchBox.PlaceholderText = "Game or app name";
            searchBox.KeyDown += SearchBox_KeyDown;
            searchButton.Name = "searchButton";
            searchButton.TabIndex = 2;
            searchButton.AutoSize = true;
            searchButton.Text = "Search";
            searchButton.Click += SearchButton_Click;
            resultsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { idColumn, nameColumn });
            resultsGrid.Name = "resultsGrid";
            resultsGrid.TabIndex = 3;
            resultsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            resultsGrid.MultiSelect = false;
            resultsGrid.CellDoubleClick += ResultsGrid_CellDoubleClick;
            idColumn.Name = "idColumn";
            idColumn.HeaderText = "App ID";
            idColumn.DataPropertyName = "AppId";
            idColumn.Width = 100;
            nameColumn.Name = "nameColumn";
            nameColumn.HeaderText = "Name";
            nameColumn.DataPropertyName = "Name";
            nameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(chooseButton);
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
            chooseButton.Name = "chooseButton";
            chooseButton.TabIndex = 6;
            chooseButton.AutoSize = true;
            chooseButton.Text = "Choose";
            chooseButton.Click += ChooseButton_Click;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "AppSearchDialog";
            Text = "Find an app";
            ClientSize = new System.Drawing.Size(520, 400);
            MinimumSize = new System.Drawing.Size(380, 280);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            CancelButton = closeButton;
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)resultsGrid).EndInit();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Button searchButton;
        private SteamCGUI.Controls.ThemedGrid resultsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn idColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button chooseButton;
    }
}
