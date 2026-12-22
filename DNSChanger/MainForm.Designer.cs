namespace DNSChanger
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.adapterHeading = new System.Windows.Forms.Label();
            this.adapterLayout = new System.Windows.Forms.TableLayoutPanel();
            this.adapterComboBox = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.currentPanel = new System.Windows.Forms.Panel();
            this.currentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.currentCaptionLabel = new System.Windows.Forms.Label();
            this.currentValueLabel = new System.Windows.Forms.Label();
            this.currentDetailLabel = new System.Windows.Forms.Label();
            this.chooseHeading = new System.Windows.Forms.Label();
            this.automaticRadio = new System.Windows.Forms.RadioButton();
            this.providerRadio = new System.Windows.Forms.RadioButton();
            this.providerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.providerComboBox = new System.Windows.Forms.ComboBox();
            this.providerDetailLabel = new System.Windows.Forms.Label();
            this.customRadio = new System.Windows.Forms.RadioButton();
            this.customLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ipv4ColumnLabel = new System.Windows.Forms.Label();
            this.ipv6ColumnLabel = new System.Windows.Forms.Label();
            this.preferredLabel = new System.Windows.Forms.Label();
            this.alternateLabel = new System.Windows.Forms.Label();
            this.ipv4PreferredTextBox = new System.Windows.Forms.TextBox();
            this.ipv4AlternateTextBox = new System.Windows.Forms.TextBox();
            this.ipv6PreferredTextBox = new System.Windows.Forms.TextBox();
            this.ipv6AlternateTextBox = new System.Windows.Forms.TextBox();
            this.validationLabel = new System.Windows.Forms.Label();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.flushButton = new System.Windows.Forms.Button();
            this.applyButton = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.rootLayout.SuspendLayout();
            this.adapterLayout.SuspendLayout();
            this.currentPanel.SuspendLayout();
            this.currentLayout.SuspendLayout();
            this.providerLayout.SuspendLayout();
            this.customLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();
            //
            // rootLayout
            //
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.titleLabel, 0, 0);
            this.rootLayout.Controls.Add(this.subtitleLabel, 0, 1);
            this.rootLayout.Controls.Add(this.adapterHeading, 0, 2);
            this.rootLayout.Controls.Add(this.adapterLayout, 0, 3);
            this.rootLayout.Controls.Add(this.currentPanel, 0, 4);
            this.rootLayout.Controls.Add(this.chooseHeading, 0, 5);
            this.rootLayout.Controls.Add(this.automaticRadio, 0, 6);
            this.rootLayout.Controls.Add(this.providerRadio, 0, 7);
            this.rootLayout.Controls.Add(this.providerLayout, 0, 8);
            this.rootLayout.Controls.Add(this.customRadio, 0, 9);
            this.rootLayout.Controls.Add(this.customLayout, 0, 10);
            this.rootLayout.Controls.Add(this.validationLabel, 0, 11);
            this.rootLayout.Controls.Add(this.footerLayout, 0, 13);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(24, 18, 24, 16);
            this.rootLayout.RowCount = 14;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.Size = new System.Drawing.Size(584, 621);
            this.rootLayout.TabIndex = 0;
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "DNS Changer";
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subtitleLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 14);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Pick a network adapter, then choose which DNS servers it should use.";
            //
            // adapterHeading
            //
            this.adapterHeading.AutoSize = true;
            this.adapterHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.adapterHeading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.adapterHeading.Name = "adapterHeading";
            this.adapterHeading.TabIndex = 2;
            this.adapterHeading.Text = "&Network adapter";
            //
            // adapterLayout
            //
            this.adapterLayout.AutoSize = true;
            this.adapterLayout.ColumnCount = 2;
            this.adapterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adapterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.adapterLayout.Controls.Add(this.adapterComboBox, 0, 0);
            this.adapterLayout.Controls.Add(this.refreshButton, 1, 0);
            this.adapterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adapterLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.adapterLayout.Name = "adapterLayout";
            this.adapterLayout.RowCount = 1;
            this.adapterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.adapterLayout.TabIndex = 3;
            //
            // adapterComboBox
            //
            this.adapterComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.adapterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.adapterComboBox.FormattingEnabled = true;
            this.adapterComboBox.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.adapterComboBox.Name = "adapterComboBox";
            this.adapterComboBox.TabIndex = 0;
            this.adapterComboBox.SelectedIndexChanged += new System.EventHandler(this.adapterComboBox_SelectedIndexChanged);
            //
            // refreshButton
            //
            this.refreshButton.AutoSize = true;
            this.refreshButton.Margin = new System.Windows.Forms.Padding(0);
            this.refreshButton.MinimumSize = new System.Drawing.Size(88, 30);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.TabIndex = 1;
            this.refreshButton.Text = "&Refresh";
            this.toolTip.SetToolTip(this.refreshButton, "Read the adapters and their DNS servers again (F5)");
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            //
            // currentPanel
            //
            this.currentPanel.AutoSize = true;
            this.currentPanel.Controls.Add(this.currentLayout);
            this.currentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.currentPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.currentPanel.Name = "currentPanel";
            this.currentPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.currentPanel.TabIndex = 4;
            this.currentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.currentPanel_Paint);
            //
            // currentLayout
            //
            this.currentLayout.AutoSize = true;
            this.currentLayout.BackColor = System.Drawing.Color.Transparent;
            this.currentLayout.ColumnCount = 1;
            this.currentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.currentLayout.Controls.Add(this.currentCaptionLabel, 0, 0);
            this.currentLayout.Controls.Add(this.currentValueLabel, 0, 1);
            this.currentLayout.Controls.Add(this.currentDetailLabel, 0, 2);
            this.currentLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.currentLayout.Name = "currentLayout";
            this.currentLayout.RowCount = 3;
            this.currentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.currentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.currentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.currentLayout.TabIndex = 0;
            //
            // currentCaptionLabel
            //
            this.currentCaptionLabel.AutoSize = true;
            this.currentCaptionLabel.Margin = new System.Windows.Forms.Padding(0);
            this.currentCaptionLabel.Name = "currentCaptionLabel";
            this.currentCaptionLabel.TabIndex = 0;
            this.currentCaptionLabel.Text = "Currently using";
            //
            // currentValueLabel
            //
            this.currentValueLabel.AutoSize = true;
            this.currentValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.currentValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.currentValueLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.currentValueLabel.Name = "currentValueLabel";
            this.currentValueLabel.TabIndex = 1;
            this.currentValueLabel.Text = "-";
            //
            // currentDetailLabel
            //
            this.currentDetailLabel.AutoSize = true;
            this.currentDetailLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.currentDetailLabel.Margin = new System.Windows.Forms.Padding(0);
            this.currentDetailLabel.Name = "currentDetailLabel";
            this.currentDetailLabel.TabIndex = 2;
            //
            // chooseHeading
            //
            this.chooseHeading.AutoSize = true;
            this.chooseHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.chooseHeading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.chooseHeading.Name = "chooseHeading";
            this.chooseHeading.TabIndex = 5;
            this.chooseHeading.Text = "Change to";
            //
            // automaticRadio
            //
            this.automaticRadio.AutoSize = true;
            this.automaticRadio.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.automaticRadio.Name = "automaticRadio";
            this.automaticRadio.TabIndex = 6;
            this.automaticRadio.TabStop = true;
            this.automaticRadio.Text = "&Automatic (the servers your network gives out)";
            this.automaticRadio.UseVisualStyleBackColor = true;
            this.automaticRadio.CheckedChanged += new System.EventHandler(this.choice_CheckedChanged);
            //
            // providerRadio
            //
            this.providerRadio.AutoSize = true;
            this.providerRadio.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.providerRadio.Name = "providerRadio";
            this.providerRadio.TabIndex = 7;
            this.providerRadio.TabStop = true;
            this.providerRadio.Text = "A &public DNS service";
            this.providerRadio.UseVisualStyleBackColor = true;
            this.providerRadio.CheckedChanged += new System.EventHandler(this.choice_CheckedChanged);
            //
            // providerLayout
            //
            this.providerLayout.AutoSize = true;
            this.providerLayout.ColumnCount = 1;
            this.providerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.providerLayout.Controls.Add(this.providerComboBox, 0, 0);
            this.providerLayout.Controls.Add(this.providerDetailLabel, 0, 1);
            this.providerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.providerLayout.Margin = new System.Windows.Forms.Padding(22, 0, 0, 4);
            this.providerLayout.Name = "providerLayout";
            this.providerLayout.RowCount = 2;
            this.providerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.providerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.providerLayout.TabIndex = 8;
            //
            // providerComboBox
            //
            this.providerComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.providerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.providerComboBox.FormattingEnabled = true;
            this.providerComboBox.Margin = new System.Windows.Forms.Padding(0);
            this.providerComboBox.MaxDropDownItems = 12;
            this.providerComboBox.Name = "providerComboBox";
            this.providerComboBox.TabIndex = 0;
            this.providerComboBox.SelectedIndexChanged += new System.EventHandler(this.providerComboBox_SelectedIndexChanged);
            //
            // providerDetailLabel
            //
            this.providerDetailLabel.AutoSize = true;
            this.providerDetailLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.providerDetailLabel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.providerDetailLabel.Name = "providerDetailLabel";
            this.providerDetailLabel.TabIndex = 1;
            //
            // customRadio
            //
            this.customRadio.AutoSize = true;
            this.customRadio.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.customRadio.Name = "customRadio";
            this.customRadio.TabIndex = 9;
            this.customRadio.TabStop = true;
            this.customRadio.Text = "&Custom servers";
            this.customRadio.UseVisualStyleBackColor = true;
            this.customRadio.CheckedChanged += new System.EventHandler(this.choice_CheckedChanged);
            //
            // customLayout
            //
            this.customLayout.AutoSize = true;
            this.customLayout.ColumnCount = 3;
            this.customLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.customLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.customLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.customLayout.Controls.Add(this.ipv4ColumnLabel, 1, 0);
            this.customLayout.Controls.Add(this.ipv6ColumnLabel, 2, 0);
            this.customLayout.Controls.Add(this.preferredLabel, 0, 1);
            this.customLayout.Controls.Add(this.ipv4PreferredTextBox, 1, 1);
            this.customLayout.Controls.Add(this.ipv6PreferredTextBox, 2, 1);
            this.customLayout.Controls.Add(this.alternateLabel, 0, 2);
            this.customLayout.Controls.Add(this.ipv4AlternateTextBox, 1, 2);
            this.customLayout.Controls.Add(this.ipv6AlternateTextBox, 2, 2);
            this.customLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customLayout.Margin = new System.Windows.Forms.Padding(22, 0, 0, 4);
            this.customLayout.Name = "customLayout";
            this.customLayout.RowCount = 3;
            this.customLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.customLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.customLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.customLayout.TabIndex = 10;
            //
            // ipv4ColumnLabel
            //
            this.ipv4ColumnLabel.AutoSize = true;
            this.ipv4ColumnLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.ipv4ColumnLabel.Name = "ipv4ColumnLabel";
            this.ipv4ColumnLabel.TabIndex = 0;
            this.ipv4ColumnLabel.Text = "IPv4";
            //
            // ipv6ColumnLabel
            //
            this.ipv6ColumnLabel.AutoSize = true;
            this.ipv6ColumnLabel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 2);
            this.ipv6ColumnLabel.Name = "ipv6ColumnLabel";
            this.ipv6ColumnLabel.TabIndex = 1;
            this.ipv6ColumnLabel.Text = "IPv6 (optional)";
            //
            // preferredLabel
            //
            this.preferredLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.preferredLabel.AutoSize = true;
            this.preferredLabel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 6);
            this.preferredLabel.Name = "preferredLabel";
            this.preferredLabel.TabIndex = 2;
            this.preferredLabel.Text = "Preferred";
            //
            // ipv4PreferredTextBox
            //
            this.ipv4PreferredTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ipv4PreferredTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.ipv4PreferredTextBox.Name = "ipv4PreferredTextBox";
            this.ipv4PreferredTextBox.TabIndex = 3;
            this.ipv4PreferredTextBox.TextChanged += new System.EventHandler(this.customTextBox_TextChanged);
            //
            // ipv6PreferredTextBox
            //
            this.ipv6PreferredTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ipv6PreferredTextBox.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.ipv6PreferredTextBox.Name = "ipv6PreferredTextBox";
            this.ipv6PreferredTextBox.TabIndex = 5;
            this.ipv6PreferredTextBox.TextChanged += new System.EventHandler(this.customTextBox_TextChanged);
            //
            // alternateLabel
            //
            this.alternateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.alternateLabel.AutoSize = true;
            this.alternateLabel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.alternateLabel.Name = "alternateLabel";
            this.alternateLabel.TabIndex = 6;
            this.alternateLabel.Text = "Alternate";
            //
            // ipv4AlternateTextBox
            //
            this.ipv4AlternateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ipv4AlternateTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.ipv4AlternateTextBox.Name = "ipv4AlternateTextBox";
            this.ipv4AlternateTextBox.TabIndex = 4;
            this.ipv4AlternateTextBox.TextChanged += new System.EventHandler(this.customTextBox_TextChanged);
            //
            // ipv6AlternateTextBox
            //
            this.ipv6AlternateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ipv6AlternateTextBox.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.ipv6AlternateTextBox.Name = "ipv6AlternateTextBox";
            this.ipv6AlternateTextBox.TabIndex = 7;
            this.ipv6AlternateTextBox.TextChanged += new System.EventHandler(this.customTextBox_TextChanged);
            //
            // validationLabel
            //
            this.validationLabel.AutoSize = true;
            this.validationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.validationLabel.Margin = new System.Windows.Forms.Padding(22, 2, 0, 0);
            this.validationLabel.Name = "validationLabel";
            this.validationLabel.TabIndex = 11;
            //
            // footerLayout
            //
            this.footerLayout.AutoSize = true;
            this.footerLayout.ColumnCount = 3;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.footerLayout.Controls.Add(this.statusLabel, 0, 0);
            this.footerLayout.Controls.Add(this.flushButton, 1, 0);
            this.footerLayout.Controls.Add(this.applyButton, 2, 0);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.RowCount = 1;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.footerLayout.TabIndex = 13;
            //
            // statusLabel
            //
            this.statusLabel.AutoSize = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TabIndex = 0;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flushButton
            //
            this.flushButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.flushButton.AutoSize = true;
            this.flushButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.flushButton.MinimumSize = new System.Drawing.Size(0, 34);
            this.flushButton.Name = "flushButton";
            this.flushButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.flushButton.TabIndex = 1;
            this.flushButton.Text = "C&lear DNS cache";
            this.toolTip.SetToolTip(this.flushButton, "Make Windows forget the addresses it has looked up, so they are looked up again");
            this.flushButton.Click += new System.EventHandler(this.flushButton_Click);
            //
            // applyButton
            //
            this.applyButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.applyButton.AutoSize = true;
            this.applyButton.Margin = new System.Windows.Forms.Padding(0);
            this.applyButton.MinimumSize = new System.Drawing.Size(96, 34);
            this.applyButton.Name = "applyButton";
            this.applyButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.applyButton.TabIndex = 2;
            this.applyButton.Text = "A&pply";
            this.applyButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.applyButton.Click += new System.EventHandler(this.applyButton_Click);
            //
            // MainForm
            //
            this.AcceptButton = this.applyButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(584, 621);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(520, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CSharpForge DNS Changer";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.rootLayout.ResumeLayout(false);
            this.rootLayout.PerformLayout();
            this.adapterLayout.ResumeLayout(false);
            this.adapterLayout.PerformLayout();
            this.currentPanel.ResumeLayout(false);
            this.currentPanel.PerformLayout();
            this.currentLayout.ResumeLayout(false);
            this.currentLayout.PerformLayout();
            this.providerLayout.ResumeLayout(false);
            this.providerLayout.PerformLayout();
            this.customLayout.ResumeLayout(false);
            this.customLayout.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.footerLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label adapterHeading;
        private System.Windows.Forms.TableLayoutPanel adapterLayout;
        private System.Windows.Forms.ComboBox adapterComboBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Panel currentPanel;
        private System.Windows.Forms.TableLayoutPanel currentLayout;
        private System.Windows.Forms.Label currentCaptionLabel;
        private System.Windows.Forms.Label currentValueLabel;
        private System.Windows.Forms.Label currentDetailLabel;
        private System.Windows.Forms.Label chooseHeading;
        private System.Windows.Forms.RadioButton automaticRadio;
        private System.Windows.Forms.RadioButton providerRadio;
        private System.Windows.Forms.TableLayoutPanel providerLayout;
        private System.Windows.Forms.ComboBox providerComboBox;
        private System.Windows.Forms.Label providerDetailLabel;
        private System.Windows.Forms.RadioButton customRadio;
        private System.Windows.Forms.TableLayoutPanel customLayout;
        private System.Windows.Forms.Label ipv4ColumnLabel;
        private System.Windows.Forms.Label ipv6ColumnLabel;
        private System.Windows.Forms.Label preferredLabel;
        private System.Windows.Forms.Label alternateLabel;
        private System.Windows.Forms.TextBox ipv4PreferredTextBox;
        private System.Windows.Forms.TextBox ipv4AlternateTextBox;
        private System.Windows.Forms.TextBox ipv6PreferredTextBox;
        private System.Windows.Forms.TextBox ipv6AlternateTextBox;
        private System.Windows.Forms.Label validationLabel;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button flushButton;
        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
