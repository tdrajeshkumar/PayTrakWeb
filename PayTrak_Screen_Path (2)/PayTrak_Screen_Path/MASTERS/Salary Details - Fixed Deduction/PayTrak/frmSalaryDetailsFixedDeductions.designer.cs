namespace PayTrak
{
    partial class frmSalaryDetailsFixedDeductions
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
            this.cmdSearchEmployee.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSearchEmployee.Location = new System.Drawing.Point(839, 345);
            this.cmdSearchEmployee.Name = "cmdSearchEmployee";
            this.cmdSearchEmployee.Size = new System.Drawing.Size(132, 23);
            this.cmdSearchEmployee.TabIndex = 16;
            this.cmdSearchEmployee.Text = "&3.Search in Table";
            this.cmdSearchEmployee.UseVisualStyleBackColor = true;
            this.cmdSearchEmployee.Click += new System.EventHandler(this.cmdSearchEmployee_Click);
            // 
            // lblEmployeeSearch
            // 
            this.lblEmployeeSearch.AutoSize = true;
            this.lblEmployeeSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblEmployeeSearch.Location = new System.Drawing.Point(628, 352);
            this.lblEmployeeSearch.Name = "lblEmployeeSearch";
            this.lblEmployeeSearch.Size = new System.Drawing.Size(44, 13);
            this.lblEmployeeSearch.TabIndex = 44;
            this.lblEmployeeSearch.Text = "Search:";
            // 
            // cmdLoad
            // 
            this.cmdLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLoad.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdLoad.Location = new System.Drawing.Point(982, 178);
            this.cmdLoad.Name = "cmdLoad";
            this.cmdLoad.Size = new System.Drawing.Size(70, 23);
            this.cmdLoad.TabIndex = 12;
            this.cmdLoad.Text = "L&oad";
            this.cmdLoad.UseVisualStyleBackColor = true;
            this.cmdLoad.Click += new System.EventHandler(this.cmdLoad_Click);
            // 
            // cmsSave
            // 
            this.cmsSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmsSave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmsSave.Location = new System.Drawing.Point(982, 149);
            this.cmsSave.Name = "cmsSave";
            this.cmsSave.Size = new System.Drawing.Size(70, 23);
            this.cmsSave.TabIndex = 11;
            this.cmsSave.Text = "&Save";
            this.cmsSave.UseVisualStyleBackColor = true;
            this.cmsSave.Click += new System.EventHandler(this.cmsSave_Click);
            // 
            // cmdOK
            // 
            this.cmdOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdOK.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdOK.Location = new System.Drawing.Point(982, 120);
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
            this.cmdSave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSave.Location = new System.Drawing.Point(982, 241);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(70, 26);
            this.cmdSave.TabIndex = 14;
            this.cmdSave.Text = "&X-Close";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // EmployeeSearch
            // 
            this.EmployeeSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.EmployeeSearch.Location = new System.Drawing.Point(704, 348);
            this.EmployeeSearch.Name = "EmployeeSearch";
            this.EmployeeSearch.Size = new System.Drawing.Size(129, 22);
            this.EmployeeSearch.TabIndex = 15;
            // 
            // cmdRetrieve
            // 
            this.cmdRetrieve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdRetrieve.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdRetrieve.Location = new System.Drawing.Point(612, 64);
            this.cmdRetrieve.Name = "cmdRetrieve";
            this.cmdRetrieve.Size = new System.Drawing.Size(76, 21);
            this.cmdRetrieve.TabIndex = 6;
            this.cmdRetrieve.Text = "&2.Retrieve";
            this.cmdRetrieve.UseVisualStyleBackColor = true;
            this.cmdRetrieve.Click += new System.EventHandler(this.cmdRetrieve_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.Location = new System.Drawing.Point(222, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 13);
            this.label1.TabIndex = 36;
            this.label1.Text = "-";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // WagePeriodTo
            // 
            this.WagePeriodTo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.WagePeriodTo.Location = new System.Drawing.Point(242, 90);
            this.WagePeriodTo.Name = "WagePeriodTo";
            this.WagePeriodTo.ReadOnly = true;
            this.WagePeriodTo.Size = new System.Drawing.Size(111, 22);
            this.WagePeriodTo.TabIndex = 8;
            this.WagePeriodTo.TextChanged += new System.EventHandler(this.WagePeriodTo_TextChanged);
            // 
            // WagePeriodFrom
            // 
            this.WagePeriodFrom.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.WagePeriodFrom.Location = new System.Drawing.Point(105, 90);
            this.WagePeriodFrom.Name = "WagePeriodFrom";
            this.WagePeriodFrom.ReadOnly = true;
            this.WagePeriodFrom.Size = new System.Drawing.Size(111, 22);
            this.WagePeriodFrom.TabIndex = 7;
            this.WagePeriodFrom.TextChanged += new System.EventHandler(this.WagePeriodFrom_TextChanged);
            // 
            // lblWagePeriod
            // 
            this.lblWagePeriod.AutoSize = true;
            this.lblWagePeriod.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblWagePeriod.Location = new System.Drawing.Point(28, 93);
            this.lblWagePeriod.Name = "lblWagePeriod";
            this.lblWagePeriod.Size = new System.Drawing.Size(76, 13);
            this.lblWagePeriod.TabIndex = 33;
            this.lblWagePeriod.Text = "Wage Period:";
            this.lblWagePeriod.Click += new System.EventHandler(this.lblWagePeriod_Click);
            // 
            // lblEntryType
            // 
            this.lblEntryType.AutoSize = true;
            this.lblEntryType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblEntryType.Location = new System.Drawing.Point(434, 68);
            this.lblEntryType.Name = "lblEntryType";
            this.lblEntryType.Size = new System.Drawing.Size(61, 13);
            this.lblEntryType.TabIndex = 32;
            this.lblEntryType.Text = "Entry Type:";
            // 
            // optSelection
            // 
            this.optSelection.AutoSize = true;
            this.optSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.optSelection.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.optSelection.Location = new System.Drawing.Point(537, 66);
            this.optSelection.Name = "optSelection";
            this.optSelection.Size = new System.Drawing.Size(71, 17);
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
            this.optAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.optAll.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.optAll.Location = new System.Drawing.Point(495, 66);
            this.optAll.Name = "optAll";
            this.optAll.Size = new System.Drawing.Size(37, 17);
            this.optAll.TabIndex = 4;
            this.optAll.TabStop = true;
            this.optAll.Text = "All";
            this.optAll.UseVisualStyleBackColor = true;
            this.optAll.CheckedChanged += new System.EventHandler(this.optAll_CheckedChanged);
            // 
            // cmdSearchPayGroup
            // 
            this.cmdSearchPayGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSearchPayGroup.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSearchPayGroup.Location = new System.Drawing.Point(359, 63);
            this.cmdSearchPayGroup.Name = "cmdSearchPayGroup";
            this.cmdSearchPayGroup.Size = new System.Drawing.Size(69, 23);
            this.cmdSearchPayGroup.TabIndex = 3;
            this.cmdSearchPayGroup.Text = "&1.Search";
            this.cmdSearchPayGroup.UseVisualStyleBackColor = true;
            this.cmdSearchPayGroup.Click += new System.EventHandler(this.cmdSearchPayGroup_Click);
            // 
            // PayGroupDescription
            // 
            this.PayGroupDescription.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.PayGroupDescription.Location = new System.Drawing.Point(225, 65);
            this.PayGroupDescription.Name = "PayGroupDescription";
            this.PayGroupDescription.ReadOnly = true;
            this.PayGroupDescription.Size = new System.Drawing.Size(128, 22);
            this.PayGroupDescription.TabIndex = 2;
            this.PayGroupDescription.TextChanged += new System.EventHandler(this.PayGroupDescription_TextChanged);
            // 
            // lblPayGroup
            // 
            this.lblPayGroup.AutoSize = true;
            this.lblPayGroup.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPayGroup.Location = new System.Drawing.Point(28, 68);
            this.lblPayGroup.Name = "lblPayGroup";
            this.lblPayGroup.Size = new System.Drawing.Size(63, 13);
            this.lblPayGroup.TabIndex = 26;
            this.lblPayGroup.Text = "Pay Group:";
            this.lblPayGroup.Click += new System.EventHandler(this.lblPayGroup_Click);
            // 
            // cmbPayGroupId
            // 
            this.cmbPayGroupId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayGroupId.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbPayGroupId.FormattingEnabled = true;
            this.cmbPayGroupId.Location = new System.Drawing.Point(94, 65);
            this.cmbPayGroupId.Name = "cmbPayGroupId";
            this.cmbPayGroupId.Size = new System.Drawing.Size(121, 21);
            this.cmbPayGroupId.TabIndex = 1;
            this.cmbPayGroupId.SelectedIndexChanged += new System.EventHandler(this.cmbPayGroupId_SelectedIndexChanged);
            // 
            // EmpCompFixedDetail
            // 
            this.EmpCompFixedDetail.AllowUserToAddRows = false;
            this.EmpCompFixedDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.EmpCompFixedDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.EmpCompFixedDetail.Location = new System.Drawing.Point(31, 116);
            this.EmpCompFixedDetail.Name = "EmpCompFixedDetail";
            this.EmpCompFixedDetail.ReadOnly = true;
            this.EmpCompFixedDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.EmpCompFixedDetail.Size = new System.Drawing.Size(594, 225);
            this.EmpCompFixedDetail.TabIndex = 52;
            // 
            // GVEmpDetail
            // 
            this.GVEmpDetail.AllowUserToAddRows = false;
            this.GVEmpDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GVEmpDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVEmpDetail.Location = new System.Drawing.Point(631, 116);
            this.GVEmpDetail.Name = "GVEmpDetail";
            this.GVEmpDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GVEmpDetail.Size = new System.Drawing.Size(340, 225);
            this.GVEmpDetail.TabIndex = 51;
            this.GVEmpDetail.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVEmpDetail_CellClick);
            this.GVEmpDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVEmpDetail_CellContentClick);
            this.GVEmpDetail.Click += new System.EventHandler(this.GVEmpDetail_Click);
            // 
            // cmdClear
            // 
            this.cmdClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClear.Location = new System.Drawing.Point(982, 207);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(70, 28);
            this.cmdClear.TabIndex = 13;
            this.cmdClear.Text = "C&lear";
            this.cmdClear.UseVisualStyleBackColor = true;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // chkAllEmployee
            // 
            this.chkAllEmployee.AutoSize = true;
            this.chkAllEmployee.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkAllEmployee.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkAllEmployee.Location = new System.Drawing.Point(892, 93);
            this.chkAllEmployee.Name = "chkAllEmployee";
            this.chkAllEmployee.Size = new System.Drawing.Size(72, 17);
            this.chkAllEmployee.TabIndex = 9;
            this.chkAllEmployee.Text = "Select All";
            this.chkAllEmployee.UseVisualStyleBackColor = true;
            this.chkAllEmployee.CheckedChanged += new System.EventHandler(this.chkAllEmployee_CheckedChanged);
            // 
            // txtEmpCount
            // 
            this.txtEmpCount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtEmpCount.Location = new System.Drawing.Point(704, 385);
            this.txtEmpCount.Name = "txtEmpCount";
            this.txtEmpCount.ReadOnly = true;
            this.txtEmpCount.Size = new System.Drawing.Size(94, 22);
            this.txtEmpCount.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label3.Location = new System.Drawing.Point(625, 388);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 13);
            this.label3.TabIndex = 123;
            this.label3.Text = "Total Records:";
            // 
            // txtLoadrecord
            // 
            this.txtLoadrecord.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtLoadrecord.Location = new System.Drawing.Point(130, 354);
            this.txtLoadrecord.Name = "txtLoadrecord";
            this.txtLoadrecord.ReadOnly = true;
            this.txtLoadrecord.Size = new System.Drawing.Size(117, 22);
            this.txtLoadrecord.TabIndex = 124;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.Location = new System.Drawing.Point(32, 357);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 125;
            this.label2.Text = "Loaded Records:";
            // 
            // selectrecord
            // 
            this.selectrecord.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.selectrecord.Location = new System.Drawing.Point(897, 385);
            this.selectrecord.Name = "selectrecord";
            this.selectrecord.ReadOnly = true;
            this.selectrecord.Size = new System.Drawing.Size(74, 22);
            this.selectrecord.TabIndex = 126;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label4.Location = new System.Drawing.Point(804, 388);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 127;
            this.label4.Text = "Select Records :";
            // 
            // frmSalaryDetailsFixedDeductions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1058, 428);
            this.ControlBox = false;
            this.Controls.Add(this.selectrecord);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtLoadrecord);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.chkAllEmployee);
            this.Controls.Add(this.txtEmpCount);
            this.Controls.Add(this.label3);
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmSalaryDetailsFixedDeductions";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "SALARY DETAILS FIXED DEDUCTIONS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSalaryDetailsFixedDeductions_FormClosing);
            this.Load += new System.EventHandler(this.frmSalaryDetailsFixedDeductions_Load);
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