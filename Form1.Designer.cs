namespace ScottishGlen
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.TextBox txtSystemName;
        private System.Windows.Forms.TextBox txtManufacturer;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtSystemType;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAddAsset;
        private System.Windows.Forms.Button btnDeleteAsset;
        private System.Windows.Forms.Button btnRefreshAssets;
        private System.Windows.Forms.DataGridView dataGridViewAssets;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblManufacturer;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblSystemType;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblNotes;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.txtSystemName = new System.Windows.Forms.TextBox();
            this.txtManufacturer = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtSystemType = new System.Windows.Forms.TextBox();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnAddAsset = new System.Windows.Forms.Button();
            this.btnDeleteAsset = new System.Windows.Forms.Button();
            this.btnRefreshAssets = new System.Windows.Forms.Button();
            this.dataGridViewAssets = new System.Windows.Forms.DataGridView();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblSystemType = new System.Windows.Forms.Label();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnCheckVulnerabilities = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.logouttimer = new System.Windows.Forms.Timer(this.components);
            this.btneditasset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAssets)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.Location = new System.Drawing.Point(450, 180);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(121, 24);
            this.cmbEmployee.TabIndex = 0;
            // 
            // txtSystemName
            // 
            this.txtSystemName.Location = new System.Drawing.Point(150, 20);
            this.txtSystemName.Name = "txtSystemName";
            this.txtSystemName.ReadOnly = true;
            this.txtSystemName.Size = new System.Drawing.Size(100, 22);
            this.txtSystemName.TabIndex = 1;
            // 
            // txtManufacturer
            // 
            this.txtManufacturer.Location = new System.Drawing.Point(150, 50);
            this.txtManufacturer.Name = "txtManufacturer";
            this.txtManufacturer.ReadOnly = true;
            this.txtManufacturer.Size = new System.Drawing.Size(100, 22);
            this.txtManufacturer.TabIndex = 2;
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(150, 80);
            this.txtModel.Name = "txtModel";
            this.txtModel.ReadOnly = true;
            this.txtModel.Size = new System.Drawing.Size(100, 22);
            this.txtModel.TabIndex = 3;
            // 
            // txtSystemType
            // 
            this.txtSystemType.Location = new System.Drawing.Point(150, 110);
            this.txtSystemType.Name = "txtSystemType";
            this.txtSystemType.ReadOnly = true;
            this.txtSystemType.Size = new System.Drawing.Size(100, 22);
            this.txtSystemType.TabIndex = 4;
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(150, 140);
            this.txtIP.Name = "txtIP";
            this.txtIP.ReadOnly = true;
            this.txtIP.Size = new System.Drawing.Size(100, 22);
            this.txtIP.TabIndex = 5;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(150, 180);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(250, 22);
            this.txtNotes.TabIndex = 6;
            // 
            // btnAddAsset
            // 
            this.btnAddAsset.BackColor = System.Drawing.Color.Lime;
            this.btnAddAsset.Location = new System.Drawing.Point(35, 220);
            this.btnAddAsset.Name = "btnAddAsset";
            this.btnAddAsset.Size = new System.Drawing.Size(75, 23);
            this.btnAddAsset.TabIndex = 7;
            this.btnAddAsset.Text = "Add Asset";
            this.btnAddAsset.UseVisualStyleBackColor = false;
            this.btnAddAsset.Click += new System.EventHandler(this.btnAddAsset_Click);
            // 
            // btnDeleteAsset
            // 
            this.btnDeleteAsset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDeleteAsset.Location = new System.Drawing.Point(150, 220);
            this.btnDeleteAsset.Name = "btnDeleteAsset";
            this.btnDeleteAsset.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteAsset.TabIndex = 8;
            this.btnDeleteAsset.Text = "Delete Asset";
            this.btnDeleteAsset.UseVisualStyleBackColor = false;
            this.btnDeleteAsset.Click += new System.EventHandler(this.btnDeleteAsset_Click);
            // 
            // btnRefreshAssets
            // 
            this.btnRefreshAssets.BackColor = System.Drawing.Color.Cyan;
            this.btnRefreshAssets.Location = new System.Drawing.Point(265, 220);
            this.btnRefreshAssets.Name = "btnRefreshAssets";
            this.btnRefreshAssets.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshAssets.TabIndex = 9;
            this.btnRefreshAssets.Text = "Refresh";
            this.btnRefreshAssets.UseVisualStyleBackColor = false;
            this.btnRefreshAssets.Click += new System.EventHandler(this.btnRefreshAssets_Click);
            // 
            // dataGridViewAssets
            // 
            this.dataGridViewAssets.ColumnHeadersHeight = 29;
            this.dataGridViewAssets.Location = new System.Drawing.Point(35, 260);
            this.dataGridViewAssets.Name = "dataGridViewAssets";
            this.dataGridViewAssets.ReadOnly = true;
            this.dataGridViewAssets.RowHeadersWidth = 51;
            this.dataGridViewAssets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewAssets.Size = new System.Drawing.Size(800, 250);
            this.dataGridViewAssets.TabIndex = 10;
            // 
            // lblSystemName
            // 
            this.lblSystemName.Location = new System.Drawing.Point(35, 20);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(100, 23);
            this.lblSystemName.TabIndex = 11;
            this.lblSystemName.Text = "System Name";
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.Location = new System.Drawing.Point(35, 50);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(100, 23);
            this.lblManufacturer.TabIndex = 12;
            this.lblManufacturer.Text = "Manufacturer";
            // 
            // lblModel
            // 
            this.lblModel.Location = new System.Drawing.Point(35, 80);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(100, 23);
            this.lblModel.TabIndex = 13;
            this.lblModel.Text = "Model";
            // 
            // lblSystemType
            // 
            this.lblSystemType.Location = new System.Drawing.Point(35, 110);
            this.lblSystemType.Name = "lblSystemType";
            this.lblSystemType.Size = new System.Drawing.Size(100, 23);
            this.lblSystemType.TabIndex = 14;
            this.lblSystemType.Text = "System Type";
            // 
            // lblIP
            // 
            this.lblIP.Location = new System.Drawing.Point(35, 140);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(100, 23);
            this.lblIP.TabIndex = 15;
            this.lblIP.Text = "IP Address";
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(35, 180);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(100, 23);
            this.lblNotes.TabIndex = 16;
            this.lblNotes.Text = "Notes";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSearch.Location = new System.Drawing.Point(603, 219);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 17;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(603, 180);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 22);
            this.txtSearch.TabIndex = 18;
            // 
            // btnCheckVulnerabilities
            // 
            this.btnCheckVulnerabilities.BackColor = System.Drawing.Color.Red;
            this.btnCheckVulnerabilities.Location = new System.Drawing.Point(733, 219);
            this.btnCheckVulnerabilities.Name = "btnCheckVulnerabilities";
            this.btnCheckVulnerabilities.Size = new System.Drawing.Size(155, 23);
            this.btnCheckVulnerabilities.TabIndex = 19;
            this.btnCheckVulnerabilities.Text = "Check Vulnerabilities";
            this.btnCheckVulnerabilities.UseVisualStyleBackColor = false;
            this.btnCheckVulnerabilities.Click += new System.EventHandler(this.btnCheckVulnerabilities_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(355, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 18);
            this.label1.TabIndex = 20;
            this.label1.Text = "Scottish Glen Admin System - Logged in as Staff!";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(790, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "Auto Log-out in:";
            // 
            // logouttimer
            // 
            this.logouttimer.Enabled = true;
            this.logouttimer.Interval = 30000;
            this.logouttimer.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btneditasset
            // 
            this.btneditasset.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btneditasset.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btneditasset.Location = new System.Drawing.Point(366, 220);
            this.btneditasset.Name = "btneditasset";
            this.btneditasset.Size = new System.Drawing.Size(75, 23);
            this.btneditasset.TabIndex = 22;
            this.btneditasset.Text = "Edit Asset";
            this.btneditasset.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.btneditasset);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCheckVulnerabilities);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.txtSystemName);
            this.Controls.Add(this.txtManufacturer);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.txtSystemType);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnAddAsset);
            this.Controls.Add(this.btnDeleteAsset);
            this.Controls.Add(this.btnRefreshAssets);
            this.Controls.Add(this.dataGridViewAssets);
            this.Controls.Add(this.lblSystemName);
            this.Controls.Add(this.lblManufacturer);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.lblSystemType);
            this.Controls.Add(this.lblIP);
            this.Controls.Add(this.lblNotes);
            this.Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAssets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnCheckVulnerabilities;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer logouttimer;
        private System.Windows.Forms.Button btneditasset;
    }
}
