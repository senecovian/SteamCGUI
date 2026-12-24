namespace SteamCGUI.Pages
{
    partial class WorkshopPage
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
            navigationLayout = new System.Windows.Forms.TableLayoutPanel();
            backButton = new System.Windows.Forms.Button();
            forwardButton = new System.Windows.Forms.Button();
            reloadButton = new System.Windows.Forms.Button();
            addressBox = new System.Windows.Forms.TextBox();
            homeButton = new System.Windows.Forms.Button();
            gameButton = new System.Windows.Forms.Button();
            queueButton = new System.Windows.Forms.Button();
            downloadButton = new System.Windows.Forms.Button();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            navigationLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            SuspendLayout();
            navigationLayout.Controls.Add(backButton, 0, 0);
            navigationLayout.Controls.Add(forwardButton, 1, 0);
            navigationLayout.Controls.Add(reloadButton, 2, 0);
            navigationLayout.Controls.Add(addressBox, 3, 0);
            navigationLayout.Controls.Add(homeButton, 4, 0);
            navigationLayout.Controls.Add(gameButton, 5, 0);
            navigationLayout.Controls.Add(queueButton, 6, 0);
            navigationLayout.Controls.Add(downloadButton, 7, 0);
            navigationLayout.Name = "navigationLayout";
            navigationLayout.TabIndex = 0;
            navigationLayout.Dock = System.Windows.Forms.DockStyle.Top;
            navigationLayout.AutoSize = true;
            navigationLayout.ColumnCount = 8;
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            navigationLayout.RowCount = 1;
            navigationLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            navigationLayout.Padding = new System.Windows.Forms.Padding(6, 6, 6, 3);
            backButton.Name = "backButton";
            backButton.TabIndex = 1;
            backButton.AutoSize = true;
            backButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            backButton.Text = "Back";
            backButton.Click += BackButton_Click;
            forwardButton.Name = "forwardButton";
            forwardButton.TabIndex = 2;
            forwardButton.AutoSize = true;
            forwardButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            forwardButton.Text = "Forward";
            forwardButton.Click += ForwardButton_Click;
            reloadButton.Name = "reloadButton";
            reloadButton.TabIndex = 3;
            reloadButton.AutoSize = true;
            reloadButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            reloadButton.Text = "Reload";
            reloadButton.Click += ReloadButton_Click;
            addressBox.Name = "addressBox";
            addressBox.TabIndex = 4;
            addressBox.Dock = System.Windows.Forms.DockStyle.Fill;
            addressBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            addressBox.KeyDown += AddressBox_KeyDown;
            homeButton.Name = "homeButton";
            homeButton.TabIndex = 5;
            homeButton.AutoSize = true;
            homeButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            homeButton.Text = "Workshop home";
            homeButton.Click += HomeButton_Click;
            gameButton.Name = "gameButton";
            gameButton.TabIndex = 6;
            gameButton.AutoSize = true;
            gameButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            gameButton.Text = "Choose game...";
            gameButton.Click += GameButton_Click;
            queueButton.Name = "queueButton";
            queueButton.TabIndex = 7;
            queueButton.AutoSize = true;
            queueButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            queueButton.Text = "Add to queue";
            queueButton.Enabled = false;
            queueButton.Click += QueueButton_Click;
            downloadButton.Name = "downloadButton";
            downloadButton.TabIndex = 8;
            downloadButton.AutoSize = true;
            downloadButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            downloadButton.Text = "Download now";
            downloadButton.Enabled = false;
            downloadButton.Click += DownloadButton_Click;
            webView.Name = "webView";
            webView.TabIndex = 9;
            webView.Dock = System.Windows.Forms.DockStyle.Fill;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(webView);
            Controls.Add(navigationLayout);
            Name = "WorkshopPage";
            Size = new System.Drawing.Size(960, 540);
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            navigationLayout.ResumeLayout(false);
            navigationLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel navigationLayout;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button forwardButton;
        private System.Windows.Forms.Button reloadButton;
        private System.Windows.Forms.TextBox addressBox;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button gameButton;
        private System.Windows.Forms.Button queueButton;
        private System.Windows.Forms.Button downloadButton;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}
