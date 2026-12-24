namespace SteamCGUI.Controls
{
    partial class CommandEditor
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
            descriptionLabel = new System.Windows.Forms.Label();
            propertyGrid = new System.Windows.Forms.PropertyGrid();
            previewBox = new System.Windows.Forms.TextBox();
            layout.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(nameLabel, 0, 0);
            layout.Controls.Add(descriptionLabel, 0, 1);
            layout.Controls.Add(propertyGrid, 0, 2);
            layout.Controls.Add(previewBox, 0, 3);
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
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 1;
            nameLabel.AutoSize = true;
            nameLabel.Text = "Choose a command";
            nameLabel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.TabIndex = 2;
            descriptionLabel.AutoSize = true;
            descriptionLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            propertyGrid.Name = "propertyGrid";
            propertyGrid.TabIndex = 3;
            propertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            propertyGrid.ToolbarVisible = false;
            propertyGrid.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            propertyGrid.PropertyValueChanged += PropertyGrid_PropertyValueChanged;
            previewBox.Name = "previewBox";
            previewBox.TabIndex = 4;
            previewBox.Dock = System.Windows.Forms.DockStyle.Fill;
            previewBox.ReadOnly = true;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "CommandEditor";
            Size = new System.Drawing.Size(520, 420);
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.PropertyGrid propertyGrid;
        private System.Windows.Forms.TextBox previewBox;
    }
}
