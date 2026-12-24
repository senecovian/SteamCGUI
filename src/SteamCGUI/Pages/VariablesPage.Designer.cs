namespace SteamCGUI.Pages
{
    partial class VariablesPage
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
            changedBox = new System.Windows.Forms.CheckBox();
            refreshButton = new System.Windows.Forms.Button();
            variablesGrid = new SteamCGUI.Controls.ThemedGrid();
            nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            valueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            defaultColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            startupColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            descriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            nameLabel = new System.Windows.Forms.Label();
            valueBox = new System.Windows.Forms.TextBox();
            startupBox = new System.Windows.Forms.CheckBox();
            setButton = new System.Windows.Forms.Button();
            defaultButton = new System.Windows.Forms.Button();
            layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)variablesGrid).BeginInit();
            SuspendLayout();
            layout.Controls.Add(searchBox, 0, 0);
            layout.SetColumnSpan(searchBox, 2);
            layout.Controls.Add(changedBox, 2, 0);
            layout.SetColumnSpan(changedBox, 2);
            layout.Controls.Add(refreshButton, 4, 0);
            layout.SetColumnSpan(refreshButton, 2);
            layout.Controls.Add(variablesGrid, 0, 1);
            layout.SetColumnSpan(variablesGrid, 6);
            layout.Controls.Add(nameLabel, 0, 2);
            layout.Controls.Add(valueBox, 1, 2);
            layout.Controls.Add(startupBox, 2, 2);
            layout.Controls.Add(setButton, 3, 2);
            layout.Controls.Add(defaultButton, 4, 2);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 6;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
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
            searchBox.PlaceholderText = "Search names and descriptions";
            searchBox.TextChanged += SearchBox_TextChanged;
            changedBox.Name = "changedBox";
            changedBox.TabIndex = 2;
            changedBox.AutoSize = true;
            changedBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            changedBox.Text = "Changed or kept only";
            changedBox.CheckedChanged += ChangedBox_CheckedChanged;
            refreshButton.Name = "refreshButton";
            refreshButton.TabIndex = 3;
            refreshButton.AutoSize = true;
            refreshButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            refreshButton.Text = "Read from SteamCMD";
            refreshButton.Click += RefreshButton_Click;
            variablesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { nameColumn, valueColumn, defaultColumn, startupColumn, descriptionColumn });
            variablesGrid.Name = "variablesGrid";
            variablesGrid.TabIndex = 4;
            variablesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            variablesGrid.MultiSelect = false;
            variablesGrid.SelectionChanged += VariablesGrid_SelectionChanged;
            nameColumn.Name = "nameColumn";
            nameColumn.HeaderText = "Variable";
            nameColumn.DataPropertyName = "Name";
            nameColumn.Width = 330;
            valueColumn.Name = "valueColumn";
            valueColumn.HeaderText = "Value";
            valueColumn.DataPropertyName = "Value";
            valueColumn.Width = 130;
            defaultColumn.Name = "defaultColumn";
            defaultColumn.HeaderText = "Default";
            defaultColumn.DataPropertyName = "DefaultValue";
            defaultColumn.Width = 130;
            startupColumn.Name = "startupColumn";
            startupColumn.HeaderText = "Kept";
            startupColumn.DataPropertyName = "ApplyAtStartup";
            startupColumn.Width = 60;
            descriptionColumn.Name = "descriptionColumn";
            descriptionColumn.HeaderText = "Description";
            descriptionColumn.DataPropertyName = "Description";
            descriptionColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 5;
            nameLabel.AutoSize = true;
            nameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            nameLabel.Text = "Value";
            valueBox.Name = "valueBox";
            valueBox.TabIndex = 6;
            valueBox.Dock = System.Windows.Forms.DockStyle.Fill;
            valueBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            valueBox.KeyDown += ValueBox_KeyDown;
            startupBox.Name = "startupBox";
            startupBox.TabIndex = 7;
            startupBox.AutoSize = true;
            startupBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            startupBox.Text = "Apply at every start";
            setButton.Name = "setButton";
            setButton.TabIndex = 8;
            setButton.AutoSize = true;
            setButton.Text = "Set";
            setButton.Click += SetButton_Click;
            defaultButton.Name = "defaultButton";
            defaultButton.TabIndex = 9;
            defaultButton.AutoSize = true;
            defaultButton.Text = "Use default";
            defaultButton.Click += DefaultButton_Click;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "VariablesPage";
            Size = new System.Drawing.Size(960, 540);
            ((System.ComponentModel.ISupportInitialize)variablesGrid).EndInit();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.CheckBox changedBox;
        private System.Windows.Forms.Button refreshButton;
        private SteamCGUI.Controls.ThemedGrid variablesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn defaultColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn startupColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionColumn;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox valueBox;
        private System.Windows.Forms.CheckBox startupBox;
        private System.Windows.Forms.Button setButton;
        private System.Windows.Forms.Button defaultButton;
    }
}
