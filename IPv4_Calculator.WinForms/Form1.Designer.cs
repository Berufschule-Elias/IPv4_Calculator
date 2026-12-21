namespace IPv4_Calculator.WinFormsUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MainTabControl = new TabControl();
            AnalyzeSingleNetworkTabPage = new TabPage();
            AnalyzeNetwork_NetworkDetailsListBox = new ListBox();
            AnalyzeNetwork_AnalyseNetworkButton = new Button();
            AnalyzeNetwork_SNMTextBox = new TextBox();
            AnalyzeNetwork_IPv4AddressTextBox = new TextBox();
            CreateSubnetsBasedOnCountTabPage = new TabPage();
            CreateSubnetsCount_Count = new NumericUpDown();
            CreateSubnetsCount_SubnetsTreeView = new TreeView();
            CreateSubnetsCount_IPv4AddressTextBox = new TextBox();
            CreateSubnetsCount_SNMTextBox = new TextBox();
            CreateSubnetsCount_CreateSubnetsButton = new Button();
            CreateSubnetsBasedOnHostTabPage = new TabPage();
            CreateSubnetsHost_HostCount = new NumericUpDown();
            CreateSubnetsHost_SubnetsTreeView = new TreeView();
            CreateSubnetsHost_SNMTextBox = new TextBox();
            CreateSubnetsHost_CreateSubnetsButton = new Button();
            CreateSubnetsHost_IPv4AddressTextBox = new TextBox();
            MainTabControl.SuspendLayout();
            AnalyzeSingleNetworkTabPage.SuspendLayout();
            CreateSubnetsBasedOnCountTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CreateSubnetsCount_Count).BeginInit();
            CreateSubnetsBasedOnHostTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CreateSubnetsHost_HostCount).BeginInit();
            SuspendLayout();
            // 
            // MainTabControl
            // 
            MainTabControl.Controls.Add(AnalyzeSingleNetworkTabPage);
            MainTabControl.Controls.Add(CreateSubnetsBasedOnCountTabPage);
            MainTabControl.Controls.Add(CreateSubnetsBasedOnHostTabPage);
            MainTabControl.Location = new Point(0, 0);
            MainTabControl.Name = "MainTabControl";
            MainTabControl.SelectedIndex = 0;
            MainTabControl.Size = new Size(1384, 855);
            MainTabControl.TabIndex = 0;
            // 
            // AnalyzeSingleNetworkTabPage
            // 
            AnalyzeSingleNetworkTabPage.Controls.Add(AnalyzeNetwork_NetworkDetailsListBox);
            AnalyzeSingleNetworkTabPage.Controls.Add(AnalyzeNetwork_AnalyseNetworkButton);
            AnalyzeSingleNetworkTabPage.Controls.Add(AnalyzeNetwork_SNMTextBox);
            AnalyzeSingleNetworkTabPage.Controls.Add(AnalyzeNetwork_IPv4AddressTextBox);
            AnalyzeSingleNetworkTabPage.Location = new Point(4, 29);
            AnalyzeSingleNetworkTabPage.Name = "AnalyzeSingleNetworkTabPage";
            AnalyzeSingleNetworkTabPage.Padding = new Padding(3);
            AnalyzeSingleNetworkTabPage.Size = new Size(1376, 822);
            AnalyzeSingleNetworkTabPage.TabIndex = 0;
            AnalyzeSingleNetworkTabPage.Text = "Analyze Single Network";
            AnalyzeSingleNetworkTabPage.UseVisualStyleBackColor = true;
            // 
            // AnalyzeNetwork_NetworkDetailsListBox
            // 
            AnalyzeNetwork_NetworkDetailsListBox.FormattingEnabled = true;
            AnalyzeNetwork_NetworkDetailsListBox.Location = new Point(364, 19);
            AnalyzeNetwork_NetworkDetailsListBox.Name = "AnalyzeNetwork_NetworkDetailsListBox";
            AnalyzeNetwork_NetworkDetailsListBox.Size = new Size(519, 604);
            AnalyzeNetwork_NetworkDetailsListBox.TabIndex = 3;
            // 
            // AnalyzeNetwork_AnalyseNetworkButton
            // 
            AnalyzeNetwork_AnalyseNetworkButton.Location = new Point(23, 85);
            AnalyzeNetwork_AnalyseNetworkButton.Name = "AnalyzeNetwork_AnalyseNetworkButton";
            AnalyzeNetwork_AnalyseNetworkButton.Size = new Size(196, 29);
            AnalyzeNetwork_AnalyseNetworkButton.TabIndex = 2;
            AnalyzeNetwork_AnalyseNetworkButton.Text = "Analyse Network";
            AnalyzeNetwork_AnalyseNetworkButton.UseVisualStyleBackColor = true;
            AnalyzeNetwork_AnalyseNetworkButton.Click += AnalyseNetworkButton_Click;
            // 
            // AnalyzeNetwork_SNMTextBox
            // 
            AnalyzeNetwork_SNMTextBox.Location = new Point(23, 52);
            AnalyzeNetwork_SNMTextBox.Name = "AnalyzeNetwork_SNMTextBox";
            AnalyzeNetwork_SNMTextBox.PlaceholderText = "Subnet Mask";
            AnalyzeNetwork_SNMTextBox.Size = new Size(196, 27);
            AnalyzeNetwork_SNMTextBox.TabIndex = 1;
            // 
            // AnalyzeNetwork_IPv4AddressTextBox
            // 
            AnalyzeNetwork_IPv4AddressTextBox.Location = new Point(23, 19);
            AnalyzeNetwork_IPv4AddressTextBox.Name = "AnalyzeNetwork_IPv4AddressTextBox";
            AnalyzeNetwork_IPv4AddressTextBox.PlaceholderText = "IPv4 Address";
            AnalyzeNetwork_IPv4AddressTextBox.Size = new Size(196, 27);
            AnalyzeNetwork_IPv4AddressTextBox.TabIndex = 0;
            // 
            // CreateSubnetsBasedOnCountTabPage
            // 
            CreateSubnetsBasedOnCountTabPage.Controls.Add(CreateSubnetsCount_Count);
            CreateSubnetsBasedOnCountTabPage.Controls.Add(CreateSubnetsCount_SubnetsTreeView);
            CreateSubnetsBasedOnCountTabPage.Controls.Add(CreateSubnetsCount_IPv4AddressTextBox);
            CreateSubnetsBasedOnCountTabPage.Controls.Add(CreateSubnetsCount_SNMTextBox);
            CreateSubnetsBasedOnCountTabPage.Controls.Add(CreateSubnetsCount_CreateSubnetsButton);
            CreateSubnetsBasedOnCountTabPage.Location = new Point(4, 29);
            CreateSubnetsBasedOnCountTabPage.Name = "CreateSubnetsBasedOnCountTabPage";
            CreateSubnetsBasedOnCountTabPage.Padding = new Padding(3);
            CreateSubnetsBasedOnCountTabPage.Size = new Size(1376, 822);
            CreateSubnetsBasedOnCountTabPage.TabIndex = 1;
            CreateSubnetsBasedOnCountTabPage.Text = "Create Subnets Based On Count";
            CreateSubnetsBasedOnCountTabPage.UseVisualStyleBackColor = true;
            // 
            // CreateSubnetsCount_Count
            // 
            CreateSubnetsCount_Count.Location = new Point(19, 86);
            CreateSubnetsCount_Count.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            CreateSubnetsCount_Count.Name = "CreateSubnetsCount_Count";
            CreateSubnetsCount_Count.Size = new Size(196, 27);
            CreateSubnetsCount_Count.TabIndex = 8;
            // 
            // CreateSubnetsCount_SubnetsTreeView
            // 
            CreateSubnetsCount_SubnetsTreeView.Location = new Point(419, 28);
            CreateSubnetsCount_SubnetsTreeView.Name = "CreateSubnetsCount_SubnetsTreeView";
            CreateSubnetsCount_SubnetsTreeView.Size = new Size(623, 570);
            CreateSubnetsCount_SubnetsTreeView.TabIndex = 7;
            // 
            // CreateSubnetsCount_IPv4AddressTextBox
            // 
            CreateSubnetsCount_IPv4AddressTextBox.Location = new Point(19, 20);
            CreateSubnetsCount_IPv4AddressTextBox.Name = "CreateSubnetsCount_IPv4AddressTextBox";
            CreateSubnetsCount_IPv4AddressTextBox.PlaceholderText = "IPv4 Address";
            CreateSubnetsCount_IPv4AddressTextBox.Size = new Size(196, 27);
            CreateSubnetsCount_IPv4AddressTextBox.TabIndex = 5;
            // 
            // CreateSubnetsCount_SNMTextBox
            // 
            CreateSubnetsCount_SNMTextBox.Location = new Point(19, 53);
            CreateSubnetsCount_SNMTextBox.Name = "CreateSubnetsCount_SNMTextBox";
            CreateSubnetsCount_SNMTextBox.PlaceholderText = "Subnet Mask";
            CreateSubnetsCount_SNMTextBox.Size = new Size(196, 27);
            CreateSubnetsCount_SNMTextBox.TabIndex = 4;
            // 
            // CreateSubnetsCount_CreateSubnetsButton
            // 
            CreateSubnetsCount_CreateSubnetsButton.Location = new Point(19, 119);
            CreateSubnetsCount_CreateSubnetsButton.Name = "CreateSubnetsCount_CreateSubnetsButton";
            CreateSubnetsCount_CreateSubnetsButton.Size = new Size(196, 29);
            CreateSubnetsCount_CreateSubnetsButton.TabIndex = 3;
            CreateSubnetsCount_CreateSubnetsButton.Text = "Create Subnets";
            CreateSubnetsCount_CreateSubnetsButton.UseVisualStyleBackColor = true;
            CreateSubnetsCount_CreateSubnetsButton.Click += CreateSubnetsCount_CreateSubnetsButton_Click;
            // 
            // CreateSubnetsBasedOnHostTabPage
            // 
            CreateSubnetsBasedOnHostTabPage.Controls.Add(CreateSubnetsHost_IPv4AddressTextBox);
            CreateSubnetsBasedOnHostTabPage.Controls.Add(CreateSubnetsHost_HostCount);
            CreateSubnetsBasedOnHostTabPage.Controls.Add(CreateSubnetsHost_SubnetsTreeView);
            CreateSubnetsBasedOnHostTabPage.Controls.Add(CreateSubnetsHost_SNMTextBox);
            CreateSubnetsBasedOnHostTabPage.Controls.Add(CreateSubnetsHost_CreateSubnetsButton);
            CreateSubnetsBasedOnHostTabPage.Location = new Point(4, 29);
            CreateSubnetsBasedOnHostTabPage.Name = "CreateSubnetsBasedOnHostTabPage";
            CreateSubnetsBasedOnHostTabPage.Padding = new Padding(3);
            CreateSubnetsBasedOnHostTabPage.Size = new Size(1376, 822);
            CreateSubnetsBasedOnHostTabPage.TabIndex = 2;
            CreateSubnetsBasedOnHostTabPage.Text = "Create Subnets Based On Host";
            CreateSubnetsBasedOnHostTabPage.UseVisualStyleBackColor = true;
            // 
            // CreateSubnetsHost_HostCount
            // 
            CreateSubnetsHost_HostCount.Location = new Point(17, 83);
            CreateSubnetsHost_HostCount.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            CreateSubnetsHost_HostCount.Name = "CreateSubnetsHost_HostCount";
            CreateSubnetsHost_HostCount.Size = new Size(196, 27);
            CreateSubnetsHost_HostCount.TabIndex = 13;
            // 
            // CreateSubnetsHost_SubnetsTreeView
            // 
            CreateSubnetsHost_SubnetsTreeView.Location = new Point(417, 25);
            CreateSubnetsHost_SubnetsTreeView.Name = "CreateSubnetsHost_SubnetsTreeView";
            CreateSubnetsHost_SubnetsTreeView.Size = new Size(623, 570);
            CreateSubnetsHost_SubnetsTreeView.TabIndex = 12;
            // 
            // CreateSubnetsHost_SNMTextBox
            // 
            CreateSubnetsHost_SNMTextBox.Location = new Point(17, 50);
            CreateSubnetsHost_SNMTextBox.Name = "CreateSubnetsHost_SNMTextBox";
            CreateSubnetsHost_SNMTextBox.PlaceholderText = "Subnet Mask";
            CreateSubnetsHost_SNMTextBox.Size = new Size(196, 27);
            CreateSubnetsHost_SNMTextBox.TabIndex = 10;
            // 
            // CreateSubnetsHost_CreateSubnetsButton
            // 
            CreateSubnetsHost_CreateSubnetsButton.Location = new Point(17, 116);
            CreateSubnetsHost_CreateSubnetsButton.Name = "CreateSubnetsHost_CreateSubnetsButton";
            CreateSubnetsHost_CreateSubnetsButton.Size = new Size(196, 29);
            CreateSubnetsHost_CreateSubnetsButton.TabIndex = 9;
            CreateSubnetsHost_CreateSubnetsButton.Text = "Create Subnets";
            CreateSubnetsHost_CreateSubnetsButton.UseVisualStyleBackColor = true;
            // 
            // CreateSubnetsHost_IPv4AddressTextBox
            // 
            CreateSubnetsHost_IPv4AddressTextBox.Location = new Point(17, 17);
            CreateSubnetsHost_IPv4AddressTextBox.Name = "CreateSubnetsHost_IPv4AddressTextBox";
            CreateSubnetsHost_IPv4AddressTextBox.PlaceholderText = "IPv4 Address";
            CreateSubnetsHost_IPv4AddressTextBox.Size = new Size(196, 27);
            CreateSubnetsHost_IPv4AddressTextBox.TabIndex = 14;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1382, 853);
            Controls.Add(MainTabControl);
            Name = "MainForm";
            Text = "IPv4 Calculator";
            MainTabControl.ResumeLayout(false);
            AnalyzeSingleNetworkTabPage.ResumeLayout(false);
            AnalyzeSingleNetworkTabPage.PerformLayout();
            CreateSubnetsBasedOnCountTabPage.ResumeLayout(false);
            CreateSubnetsBasedOnCountTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CreateSubnetsCount_Count).EndInit();
            CreateSubnetsBasedOnHostTabPage.ResumeLayout(false);
            CreateSubnetsBasedOnHostTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CreateSubnetsHost_HostCount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl MainTabControl;
        private TabPage AnalyzeSingleNetworkTabPage;
        private TabPage CreateSubnetsBasedOnCountTabPage;
        private TabPage CreateSubnetsBasedOnHostTabPage;
        private TextBox AnalyzeNetwork_IPv4AddressTextBox;
        private ListBox AnalyzeNetwork_NetworkDetailsListBox;
        private Button AnalyzeNetwork_AnalyseNetworkButton;
        private TextBox AnalyzeNetwork_SNMTextBox;
        private Button CreateSubnetsCount_CreateSubnetsButton;
        private ListBox listBox1;
        private TextBox CreateSubnetsCount_SNMTextBox;
        private TextBox textBox2;
        private TextBox CreateSubnetsCount_IPv4AddressTextBox;
        private TreeView CreateSubnetsCount_SubnetsTreeView;
        private NumericUpDown CreateSubnetsCount_Count;
        private NumericUpDown CreateSubnetsHost_HostCount;
        private TreeView CreateSubnetsHost_SubnetsTreeView;

        private TextBox textBox1;
        private TextBox CreateSubnetsHost_SNMTextBox;
        private Button CreateSubnetsHost_CreateSubnetsButton;
        private TextBox CreateSubnetsHost_IPv4AddressTextBox;
    }
}
