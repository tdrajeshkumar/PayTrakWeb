namespace PayTrak
{
    partial class frmSalaryDetailsFixedOthers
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
            this.cmdSearchEmployee = new System.Windows.Forms.Button();
            this.lblEmployeeSearch = new System.Windows.Forms.Label();
            this.cmdLoad = new System.Windows.Forms.Button();
            this.cmsSave = new System.Windows.Forms.Button();
            this.cmdOK = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.EmployeeSearch = new System.Windows.Forms.TextBox();
            this.cmdRetrieve = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.WagePeriodTo = new System.Windows.Forms.TextBox();
            this.WagePeriodFrom = new System.Windows.Forms.TextBox();
            this.lblWagePeriod = new System.Windows.Forms.Label();
            this.lblEntryType = new System.Windows.Forms.Label();
            this.optSelection = new System.Windows.Forms.RadioButton();
            this.optAll = new System.Windows.Forms.RadioButton();
            this.cmdSearchPayGroup = new System.Windows.Forms.Button();
            this.PayGroupDescription = new System.Windows.Forms.TextBox();
            this.lblPayGroup = new System.Windows.Forms.Label();
            this.cmbPayGroupId = new System.Windows.Forms.ComboBox();
            this.EmpCompFixedDetail = new System.Windows.Forms.DataGridView();
            this.GVEmpDetail = new System.Windows.Forms.DataGridView();
            this.cmdClear = new System.Windows.Forms.Button();
            this.chkAllEmployee = new System.Windows.Forms.CheckBox();
            this.txtEmpCount = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLoadrecord = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.selectrecord = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.EmpCompFixedDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVEmpDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdSearchEmployee
            // 
            this.cmdSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSearchEmployee.Location = new System.Drawing.Point(869, 343);
            this.cmdSearchEmployee.Name = "cmdSearchEmployee";
            this.cmdSearchEmployee.Size = new System.Drawing.Size(103, 23);
            this.cmdSearchEmployee.TabIndex = 16;
            this.cmdSearchEmployee.Text = "&3.Search in Table ";
            this.cmdSearchEmployee.UseVisualStyleBackColor = true;
            this.cmdSearchEmployee.Click += new System.EventHandler(this.cmdSearchEmployee_Click);
            // 
            // lblEmployeeSearch
            // 
            this.lblEmployeeSearch.AutoSize = true;
            this.lblEmployeeSearch.Location = new System.Drawing.Point(634, 349);
            this.lblEmployeeSearch.Name = "lblEmployeeSearch";
            this.lblEmployeeSearch.Size = new System.Drawing.Size(44, 13);
            this.lblEmployeeSearch.TabIndex = 44;
            this.lblEmployeeSearch.Text = "Search:";
            // 
            // cmdLoad
            // 
            this.cmdLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLoad.Location = new System.Drawing.Point(983, 180);
            this.cmdLoad.Name = "cmdLoad";
            this.cmdLoad.Size = new System.Drawing.Size(70, 23);
            this.cmdLoad.TabIndex = 12;
            this.cmdLoad.Text = "Load";
            this.cmdLoad.UseVisualStyleBackColor = true;
            this.cmdLoad.Click += new System.EventHandler(this.cmdLoad_Click);
            // 
            // cmsSave
            // 
            this.cmsSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmsSave.Location = new System.Drawing.Point(983, 151);
            this.cmsSave.Name = "cmsSave";
            this.cmsSave.Size = new System.Drawing.Size(70, 23);
            this.cmsSave.TabIndex = 11;
            this.cmsSave.Text = "Save";
            this.cmsSave.UseVisualStyleBackColor = true;
            this.cmsSave.Click += new System.EventHandler(this.cmsSave_Click);
            // 
            // cmdOK
            // 
            this.cmdOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdOK.Location = new System.Drawing.Point(983, 122);
            this.cmdOK.Name = "cmdOK";
            this.cmdOK.Size = new System.Drawing.Size(70, 23);
            this.cmdOK.TabIndex = 10;
            this.cmdOK.Text = "&4.OK";
            this.cmdOK.UseVisualStyleBackColor = true;
            this.cmdOK.Click += new System.EventHandler(this.cmdOK_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSave.Location = new System.Drawing.Point(983, 240);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(70, 22);
            this.cmdSave.TabIndex = 14;
            this.cmdSave.Text = "&X-Close";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // EmployeeSearch
            // 
            this.EmployeeSearch.Location = new System.Drawing.Point(710, 346);
            this.EmployeeSearch.Name = "EmployeeSearch";
            this.EmployeeSearch.Size = new System.Drawing.Size(153, 22);
            this.EmployeeSearch.TabIndex = 15;
            // 
            // cmdRetrieve
            // 
            this.cmdRetrieve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdRetrieve.Location = new System.Drawing.Point(607, 66);
            this.cmdRetrieve.Name = "cmdRetrieve";
            this.cmdRetrieve.Size = new System.Drawing.Size(71, 21);
            this.cmdRetrieve.TabIndex = 6;
            this.cmdRetrieve.Text = "&2.Retrieve";
            this.cmdRetrieve.UseVisualStyleBackColor = true;
            this.cmdRetrieve.Click += new System.EventHandler(this.cmdRetrieve_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(221, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 13);
            this.label1.TabIndex = 36;
            this.label1.Text = "-";
            // 
            // WagePeriodTo
            // 
            this.WagePeriodTo.Location = new System.Drawing.Point(241, 92);
            this.WagePeriodTo.Name = "WagePeriodTo";
            this.WagePeriodTo.ReadOnly = true;
            this.WagePeriodTo.Size = new System.Drawing.Size(111, 22);
            this.WagePeriodTo.TabIndex = 8;
            // 
            // WagePeriodFrom
            // 
            this.WagePeriodFrom.Location = new System.Drawing.Point(104, 92);
            this.WagePeriodFrom.Name = "WagePeriodFrom";
            this.WagePeriodFrom.ReadOnly = true;
            this.WagePeriodFrom.Size = new System.Drawing.Size(111, 22);
            this.WagePeriodFrom.TabIndex = 7;
            // 
            // lblWagePeriod
            // 
            this.lblWagePeriod.AutoSize = true;
            this.lblWagePeriod.Location = new System.Drawing.Point(27, 95);
            this.lblWagePeriod.Name = "lblWagePeriod";
            this.lblWagePeriod.Size = new System.Drawing.Size(76, 13);
            this.lblWagePeriod.TabIndex = 33;
            this.lblWagePeriod.Text = "Wage Period:";
            // 
            // lblEntryType
            // 
            this.lblEntryType.AutoSize = true;
            this.lblEntryType.Location = new System.Drawing.Point(429, 70);
            this.lblEntryType.Name = "lblEntryType";
            this.lblEntryType.Size = new System.Drawing.Size(61, 13);
            this.lblEntryType.TabIndex = 32;
            this.lblEntryType.Text = "Entry Type:";
            // 
            // optSelection
            // 
            this.optSelection.AutoSize = true;
            this.optSelection.Location = new System.Drawing.Point(532, 68);
            this.optSelection.Name = "optSelection";
            this.optSelection.Size = new System.Drawing.Size(72, 17);
            this.optSelection.TabIndex = 5;
            this.optSelection.TabStop = true;
            this.optSelection.Text = "Selection";
            this.optSelection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.optSelection.UseVisualStyleBackColor = true;
            this.optSelection.CheckedChanged += new System.EventHandler(this.optSelection_CheckedChanged);
            // 
            // optAll
            // 
            this.optAll.AutoSize = true;
            this.optAll.Location = new System.Drawing.Point(490, 68);
            this.optAll.Name = "optAll";
            this.optAll.Size = new System.Drawing.Size(38, 17);
            this.optAll.TabIndex = 4;
            this.optAll.TabStop = true;
            this.optAll.Text = "All";
            this.optAll.UseVisualStyleBackColor = true;
            this.optAll.CheckedChanged += new System.EventHandler(this.optAll_CheckedChanged);
            // 
            // cmdSearchPayGroup
            // 
            this.cmdSearchPayGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSearchPayGroup.Location = new System.Drawing.Point(358, 65);
            this.cmdSearchPayGroup.Name = "cmdSearchPayGroup";
            this.cmdSearchPayGroup.Size = new System.Drawing.Size(65, 23);
            this.cmdSearchPayGroup.TabIndex = 3;
            this.cmdSearchPayGroup.Text = "&1.Search";
            this.cmdSearchPayGroup.UseVisualStyleBackColor = true;
            this.cmdSearchPayGroup.Click += new System.EventHandler(this.cmdSearchPayGroup_Click);
            // 
            // PayGroupDescription
            // 
            this.PayGroupDescription.Location = new System.Drawing.Point(236, 67);
            this.PayGroupDescription.Name = "PayGroupDescription";
            this.PayGroupDescription.ReadOnly = true;
            this.PayGroupDescription.Size = new System.Drawing.Size(116, 22);
            this.PayGroupDescription.TabIndex = 2;
            // 
            // lblPayGroup
            // 
            this.lblPayGroup.AutoSize = true;
            this.lblPayGroup.Location = new System.Drawing.Point(27, 70);
            this.lblPayGroup.Name = "lblPayGroup";
            this.lblPayGroup.Size = new System.Drawing.Size(63, 13);
            this.lblPayGroup.TabIndex = 26;
            this.lblPayGroup.Text = "Pay Group:";
            // 
            // cmbPayGroupId
            // 
            this.cmbPayGroupId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayGroupId.FormattingEnabled = true;
            this.cmbPayGroupId.Location = new System.Drawing.Point(103, 66);
            this.cmbPayGroupId.Name = "cmbPayGroupId";
            this.cmbPayGroupId.Size = new System.Drawing.Size(127, 21);
            this.cmbPayGroupId.TabIndex = 1;
            // 
            // EmpCompFixedDetail
            // 
            this.EmpCompFixedDetail.AllowUserToAddRows = false;
            this.EmpCompFixedDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.EmpCompFixedDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.EmpCompFixedDetail.Location = new System.Drawing.Point(30, 118);
            this.EmpCompFixedDetail.Name = "EmpCompFixedDetail";
            this.EmpCompFixedDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.EmpCompFixedDetail.Size = new System.Drawing.Size(596, 220);
            this.EmpCompFixedDetail.TabIndex = 52;
            // 
            // GVEmpDetail
            // 
            this.GVEmpDetail.AllowUserToAddRows = false;
            this.GVEmpDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GVEmpDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVEmpDetail.Location = new System.Drawing.Point(632, 118);
            this.GVEmpDetail.Name = "GVEmpDetail";
            this.GVEmpDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GVEmpDetail.Size = new System.Drawing.Size(340, 220);
            this.GVEmpDetail.TabIndex = 51;
            // 
            // cmdClear
            // 
            this.cmdClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClear.Location = new System.Drawing.Point(983, 209);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(70, 25);
            this.cmdClear.TabIndex = 13;
            this.cmdClear.Text = "C&lear";
            this.cmdClear.UseVisualStyleBackColor = true;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // chkAllEmployee
            // 
            this.chkAllEmployee.AutoSize = true;
            this.chkAllEmployee.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkAllEmployee.Location = new System.Drawing.Point(865, 95);
            this.chkAllEmployee.Name = "chkAllEmployee";
            this.chkAllEmployee.Size = new System.Drawing.Size(72, 17);
            this.chkAllEmployee.TabIndex = 9;
            this.chkAllEmployee.Text = "Select All";
            this.chkAllEmployee.UseVisualStyleBackColor = true;
            this.chkAllEmployee.CheckedChanged += new System.EventHandler(this.chkAllEmployee_CheckedChanged);
            // 
            // txtEmpCount
            // 
            this.txtEmpCount.Location = new System.Drawing.Point(711, 377);
            this.txtEmpCount.Name = "txtEmpCount";
            this.txtEmpCount.Size = new System.Drawing.Size(96, 22);
            this.txtEmpCount.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(634, 383);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 13);
            this.label3.TabIndex = 122;
            this.label3.Text = "Total Records:";
            // 
            // txtLoadrecord
            // 
            this.txtLoadrecord.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtLoadrecord.Location = new System.Drawing.Point(122, 346);
            this.txtLoadrecord.Name = "txtLoadrecord";
            this.txtLoadrecord.ReadOnly = true;
            this.txtLoadrecord.Size = new System.Drawing.Size(129, 22);
            this.txtLoadrecord.TabIndex = 123;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.Location = new System.Drawing.Point(32, 349);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 124;
            this.label2.Text = "Loaded Records:";
            // 
            // selectrecord
            // 
            this.selectrecord.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.selectrecord.Location = new System.Drawing.Point(906, 377);
            this.selectrecord.Name = "selectrecord";
            this.selectrecord.ReadOnly = true;
            this.selectrecord.Size = new System.Drawing.Size(66, 22);
            this.selectrecord.TabIndex = 128;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label4.Location = new System.Drawing.Point(813, 380);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 129;
            this.label4.Text = "Select Records :";
            // 
            // frmSalaryDetailsFixedOthers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 410);
            this.ControlBox = false;
            this.Controls.Add(this.selectrecord);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtLoadrecord);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtEmpCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.chkAllEmployee);
            this.Controls.Add(this.cmdClear);
            this.Controls.Add(this.EmpCompFixedDetail);
            this.Controls.Add(this.GVEmpDetail);
            this.Controls.Add(this.cmbPayGroupId);
            this.Controls.Add(this.cmdSearchEmployee);
            this.Controls.Add(this.lblEmployeeSearch);
            this.Controls.Add(this.cmdLoad);
            this.Controls.Add(this.cmsSave);
            this.Controls.Add(this.cmdOK);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.EmployeeSearch);
            this.Controls.Add(this.cmdRetrieve);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.WagePeriodTo);
            this.Controls.Add(this.WagePeriodFrom);
            this.Controls.Add(this.lblWagePeriod);
            this.Controls.Add(this.lblEntryType);
            this.Controls.Add(this.optSelection);
            this.Controls.Add(this.optAll);
            this.Controls.Add(this.cmdSearchPayGroup);
            this.Controls.Add(this.PayGroupDescription);
            this.Controls.Add(this.lblPayGroup);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmSalaryDetailsFixedOthers";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "SALARY DETAILS FIXED OTHERS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSalaryDetailsFixedOthers_FormClosing);
            this.Load += new System.EventHandler(this.frmSalaryDetailsFixedOthers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EmpCompFixedDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVEmpDetail)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdSearchEmployee;
        private System.Windows.Forms.Label lblEmployeeSearch;
        private System.Windows.Forms.Button cmdLoad;
        private System.Windows.Forms.Button cmsSave;
        private System.Windows.Forms.Button cmdOK;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.TextBox EmployeeSearch;
        private System.Windows.Forms.Button cmdRetrieve;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox WagePeriodTo;
        private System.Windows.Forms.TextBox WagePeriodFrom;
        private System.Windows.Forms.Label lblWagePeriod;
        private System.Windows.Forms.Label lblEntryType;
        private System.Windows.Forms.RadioButton optSelection;
        private System.Windows.Forms.RadioButton optAll;
        private System.Windows.Forms.Button cmdSearchPayGroup;
        private System.Windows.Forms.TextBox PayGroupDescription;
        private System.Windows.Forms.Label lblPayGroup;
        private System.Windows.Forms.ComboBox cmbPayGroupId;
        private System.Windows.Forms.DataGridView EmpCompFixedDetail;
        private System.Windows.Forms.DataGridView GVEmpDetail;
        private System.Windows.Forms.Button cmdClear;
        private System.Windows.Forms.CheckBox chkAllEmployee;
        private System.Windows.Forms.TextBox txtEmpCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLoadrecord;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox selectrecord;
        private System.Windows.Forms.Label label4;
    }
}