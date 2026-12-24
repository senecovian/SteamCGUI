namespace SteamCGUI.Pages
{
    partial class CommandsPage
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
            split = new System.Windows.Forms.SplitContainer();
            listLayout = new System.Windows.Forms.TableLayoutPanel();
            searchBox = new System.Windows.Forms.TextBox();
            refreshButton = new System.Windows.Forms.Button();
            commandTree = new System.Windows.Forms.TreeView();
            editorLayout = new System.Windows.Forms.TableLayoutPanel();
            editor = new SteamCGUI.Controls.CommandEditor();
            buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            runButton = new System.Windows.Forms.Button();
            scriptButton = new System.Windows.Forms.Button();
            copyButton = new System.Windows.Forms.Button();
            outputBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            listLayout.SuspendLayout();
            editorLayout.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            split.Panel1.Controls.Add(listLayout);
            split.Panel2.Controls.Add(editorLayout);
            split.Name = "split";
            split.TabIndex = 0;
            split.Dock = System.Windows.Forms.DockStyle.Fill;
            split.Size = new System.Drawing.Size(960, 540);
            split.SplitterDistance = 290;
            split.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            listLayout.Controls.Add(searchBox, 0, 0);
            listLayout.Controls.Add(refreshButton, 1, 0);
            listLayout.Controls.Add(commandTree, 0, 1);
            listLayout.SetColumnSpan(commandTree, 2);
            listLayout.Name = "listLayout";
            listLayout.TabIndex = 1;
            listLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            listLayout.ColumnCount = 2;
            listLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            listLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            listLayout.RowCount = 2;
            listLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            listLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            listLayout.Padding = new System.Windows.Forms.Padding(6, 6, 0, 6);
            searchBox.Name = "searchBox";
            searchBox.TabIndex = 2;
            searchBox.Dock = System.Windows.Forms.DockStyle.Fill;
            searchBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            searchBox.PlaceholderText = "Search commands";
            searchBox.TextChanged += SearchBox_TextChanged;
            refreshButton.Name = "refreshButton";
            refreshButton.TabIndex = 3;
            refreshButton.AutoSize = true;
            refreshButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            refreshButton.Text = "Refresh";
            refreshButton.Click += RefreshButton_Click;
            commandTree.Name = "commandTree";
            commandTree.TabIndex = 4;
            commandTree.Dock = System.Windows.Forms.DockStyle.Fill;
            commandTree.HideSelection = false;
            commandTree.AfterSelect += CommandTree_AfterSelect;
            editorLayout.Controls.Add(editor, 0, 0);
            editorLayout.Controls.Add(buttonPanel, 0, 1);
            editorLayout.Controls.Add(outputBox, 0, 2);
            editorLayout.Name = "editorLayout";
            editorLayout.TabIndex = 5;
            editorLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            editorLayout.ColumnCount = 1;
            editorLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            editorLayout.RowCount = 3;
            editorLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            editorLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            editorLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            editorLayout.Padding = new System.Windows.Forms.Padding(0, 6, 6, 6);
            editor.Name = "editor";
            editor.TabIndex = 6;
            editor.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.Controls.Add(runButton);
            buttonPanel.Controls.Add(scriptButton);
            buttonPanel.Controls.Add(copyButton);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.TabIndex = 7;
            buttonPanel.AutoSize = true;
            buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            runButton.Name = "runButton";
            runButton.TabIndex = 8;
            runButton.AutoSize = true;
            runButton.Text = "Run";
            runButton.Click += RunButton_Click;
            scriptButton.Name = "scriptButton";
            scriptButton.TabIndex = 9;
            scriptButton.AutoSize = true;
            scriptButton.Text = "Add to script";
            scriptButton.Click += ScriptButton_Click;
            copyButton.Name = "copyButton";
            copyButton.TabIndex = 10;
            copyButton.AutoSize = true;
            copyButton.Text = "Copy";
            copyButton.Click += CopyButton_Click;
            outputBox.Name = "outputBox";
            outputBox.TabIndex = 11;
            outputBox.Dock = System.Windows.Forms.DockStyle.Fill;
            outputBox.Multiline = true;
            outputBox.ReadOnly = true;
            outputBox.WordWrap = false;
            outputBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            outputBox.MaxLength = 0;
            outputBox.Font = new System.Drawing.Font("Consolas", 9F);
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(split);
            Name = "CommandsPage";
            Size = new System.Drawing.Size(960, 540);
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            editorLayout.ResumeLayout(false);
            editorLayout.PerformLayout();
            listLayout.ResumeLayout(false);
            listLayout.PerformLayout();
            split.Panel1.ResumeLayout(false);
            split.Panel1.PerformLayout();
            split.Panel2.ResumeLayout(false);
            split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            split.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.TableLayoutPanel listLayout;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.TreeView commandTree;
        private System.Windows.Forms.TableLayoutPanel editorLayout;
        private SteamCGUI.Controls.CommandEditor editor;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button runButton;
        private System.Windows.Forms.Button scriptButton;
        private System.Windows.Forms.Button copyButton;
        private System.Windows.Forms.TextBox outputBox;
    }
}
