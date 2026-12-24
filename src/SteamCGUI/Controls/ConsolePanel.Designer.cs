namespace SteamCGUI.Controls
{
    partial class ConsolePanel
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
            layout = new System.Windows.Forms.TableLayoutPanel();
            logBox = new System.Windows.Forms.TextBox();
            inputBox = new System.Windows.Forms.ComboBox();
            sendButton = new System.Windows.Forms.Button();
            clearButton = new System.Windows.Forms.Button();
            flushTimer = new System.Windows.Forms.Timer(components);
            layout.SuspendLayout();
            SuspendLayout();
            layout.Controls.Add(logBox, 0, 0);
            layout.SetColumnSpan(logBox, 3);
            layout.Controls.Add(inputBox, 0, 1);
            layout.Controls.Add(sendButton, 1, 1);
            layout.Controls.Add(clearButton, 2, 1);
            layout.Name = "layout";
            layout.TabIndex = 0;
            layout.Dock = System.Windows.Forms.DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            layout.RowCount = 2;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            logBox.Name = "logBox";
            logBox.TabIndex = 1;
            logBox.Dock = System.Windows.Forms.DockStyle.Fill;
            logBox.Multiline = true;
            logBox.ReadOnly = true;
            logBox.WordWrap = false;
            logBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            logBox.MaxLength = 0;
            logBox.Font = new System.Drawing.Font("Consolas", 9F);
            inputBox.Name = "inputBox";
            inputBox.TabIndex = 2;
            inputBox.Dock = System.Windows.Forms.DockStyle.Fill;
            inputBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            inputBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            inputBox.KeyDown += InputBox_KeyDown;
            sendButton.Name = "sendButton";
            sendButton.TabIndex = 3;
            sendButton.AutoSize = true;
            sendButton.Text = "Send";
            sendButton.Click += SendButton_Click;
            clearButton.Name = "clearButton";
            clearButton.TabIndex = 4;
            clearButton.AutoSize = true;
            clearButton.Text = "Clear";
            clearButton.Click += ClearButton_Click;
            flushTimer.Interval = 100;
            flushTimer.Tick += FlushTimer_Tick;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(layout);
            Name = "ConsolePanel";
            Size = new System.Drawing.Size(900, 220);
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.TextBox logBox;
        private System.Windows.Forms.ComboBox inputBox;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Timer flushTimer;
    }
}
