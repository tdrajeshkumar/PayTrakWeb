namespace PayTrak
{
    partial class frmFinancialYear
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
            this.lblExcelFileName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.FirstDate = new System.Windows.Forms.DateTimePicker();
            this.LastDate = new System.Windows.Forms.DateTimePicker();
            this.cmdSearchPayGroup = new System.Windows.Forms.Button();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.cmdClose = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmdEdit = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.lblWageTo = new System.Windows.Forms.Label();
            this.lblWageFrom = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.FyStartYear = new System.Windows.Forms.MaskedTextBox();
            this.FyEndYear = new System.Windows.Forms.MaskedTextBox();
            this.YearFrom = new System.Windows.Forms.Label();
            this.YearTo = new System.Windows.Forms.Label();
            this.btnFetch = new System.Windows.Forms.Button();
            this.grdAllRecord = new System.Windows.Forms.DataGridView();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnMasterSearch = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cmdNextYear = new System.Windows.Forms.Button();
            this.lblstartyear = new System.Windows.Forms.Label();
            this.lblendyear = new System.Windows.Forms.Label();
            this.lblFYFrom = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grdAllRecord)).BeginInit();
            this.SuspendLayout();
            // 
            // lblExcelFileName
            // 
            this.lblExcelFileName.AutoSize = true;
            this.lblExcelFileName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblExcelFileName.Location = new System.Drawing.Point(24, 88);
            this.lblExcelFileName.Name = "lblExcelFileName";
            this.lblExcelFileName.Size = new System.Drawing.Size(62, 13);
            this.lblExcelFileName.TabIndex = 90;
            this.lblExcelFileName.Text = "Year Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.Location = new System.Drawing.Point(23, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 91;
            this.label1.Text = "Financial Year:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.Location = new System.Drawing.Point(114, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 92;
            this.label2.Text = "Date From:";
            // 
            // FirstDate
            // 
            this.FirstDate.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FirstDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FirstDate.Location = new System.Drawing.Point(117, 124);
            this.FirstDate.Name = "FirstDate";
            this.FirstDate.Size = new System.Drawing.Size(111, 22);
            this.FirstDate.TabIndex = 166;
            // 
            // LastDate
            // 
            this.LastDate.Enabled = false;
            this.LastDate.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LastDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.LastDate.Location = new System.Drawing.Point(240, 129);
            this.LastDate.Name = "LastDate";
            this.LastDate.Size = new System.Drawing.Size(111, 22);
            this.LastDate.TabIndex = 167;
            this.LastDate.ValueChanged += new System.EventHandler(this.LastDate_ValueChanged);
            // 
            // cmdSearchPayGroup
            // 
            this.cmdSearchPayGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSearchPayGroup.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSearchPayGroup.Location = new System.Drawing.Point(357, 126);
            this.cmdSearchPayGroup.Name = "cmdSearchPayGroup";
            this.cmdSearchPayGroup.Size = new System.Drawing.Size(68, 23);
            this.cmdSearchPayGroup.TabIndex = 168;
            this.cmdSearchPayGroup.Text = "&1.Refresh";
            this.cmdSearchPayGroup.UseVisualStyleBackColor = true;
            this.cmdSearchPayGroup.Click += new System.EventHandler(this.cmdSearchPayGroup_Click);
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkIsActive.Location = new System.Drawing.Point(131, 159);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(67, 17);
            this.chkIsActive.TabIndex = 170;
            this.chkIsActive.Text = "Is Active";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClose.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClose.Location = new System.Drawing.Point(827, 236);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(75, 23);
            this.cmdClose.TabIndex = 175;
            this.cmdClose.Text = "&X-CLOSE";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // cmdCancel
            // 
            this.cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdCancel.Location = new System.Drawing.Point(269, 196);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(75, 23);
            this.cmdCancel.TabIndex = 174;
            this.cmdCancel.Text = "&CANCEL";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAdd.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdAdd.Location = new System.Drawing.Point(29, 196);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(75, 23);
            this.cmdAdd.TabIndex = 171;
            this.cmdAdd.Text = "&ADD";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // cmdEdit
            // 
            this.cmdEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdEdit.Location = new System.Drawing.Point(109, 196);
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(75, 23);
            this.cmdEdit.TabIndex = 172;
            this.cmdEdit.Text = "&EDIT";
            this.cmdEdit.UseVisualStyleBackColor = true;
            this.cmdEdit.Click += new System.EventHandler(this.cmdEdit_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSave.Location = new System.Drawing.Point(189, 196);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(75, 23);
            this.cmdSave.TabIndex = 173;
            this.cmdSave.Text = "&SAVE";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // lblWageTo
            // 
            this.lblWageTo.AutoSize = true;
            this.lblWageTo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblWageTo.Location = new System.Drawing.Point(259, 130);
            this.lblWageTo.Name = "lblWageTo";
            this.lblWageTo.Size = new System.Drawing.Size(63, 13);
            this.lblWageTo.TabIndex = 176;
            this.lblWageTo.Text = "00/00/0000";
            // 
            // lblWageFrom
            // 
            this.lblWageFrom.AutoSize = true;
            this.lblWageFrom.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblWageFrom.Location = new System.Drawing.Point(114, 130);
            this.lblWageFrom.Name = "lblWageFrom";
            this.lblWageFrom.Size = new System.Drawing.Size(63, 13);
            this.lblWageFrom.TabIndex = 177;
            this.lblWageFrom.Text = "00/00/0000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label4.Location = new System.Drawing.Point(237, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 13);
            this.label4.TabIndex = 178;
            this.label4.Text = "Date To:";
            // 
            // FyStartYear
            // 
            this.FyStartYear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FyStartYear.Location = new System.Drawing.Point(117, 88);
            this.FyStartYear.Mask = "0000";
            this.FyStartYear.Name = "FyStartYear";
            this.FyStartYear.Size = new System.Drawing.Size(47, 22);
            this.FyStartYear.TabIndex = 179;
            this.FyStartYear.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FyStart_KeyPress);
            this.FyStartYear.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FyStart_KeyUp);
            // 
            // FyEndYear
            // 
            this.FyEndYear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FyEndYear.Location = new System.Drawing.Point(191, 88);
            this.FyEndYear.Name = "FyEndYear";
            this.FyEndYear.ReadOnly = true;
            this.FyEndYear.Size = new System.Drawing.Size(47, 22);
            this.FyEndYear.TabIndex = 180;
            // 
            // YearFrom
            // 
            this.YearFrom.AutoSize = true;
            this.YearFrom.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.YearFrom.Location = new System.Drawing.Point(114, 66);
            this.YearFrom.Name = "YearFrom";
            this.YearFrom.Size = new System.Drawing.Size(36, 13);
            this.YearFrom.TabIndex = 181;
            this.YearFrom.Text = "From:";
            this.YearFrom.Click += new System.EventHandler(this.YearFrom_Click);
            // 
            // YearTo
            // 
            this.YearTo.AutoSize = true;
            this.YearTo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.YearTo.Location = new System.Drawing.Point(188, 67);
            this.YearTo.Name = "YearTo";
            this.YearTo.Size = new System.Drawing.Size(21, 13);
            this.YearTo.TabIndex = 182;
            this.YearTo.Text = "To:";
            // 
            // btnFetch
            // 
            this.btnFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFetch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnFetch.Location = new System.Drawing.Point(463, 63);
            this.btnFetch.Name = "btnFetch";
            this.btnFetch.Size = new System.Drawing.Size(90, 23);
            this.btnFetch.TabIndex = 184;
            this.btnFetch.Text = "&1. FETCH ALL";
            this.btnFetch.UseVisualStyleBackColor = true;
            this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
            // 
            // grdAllRecord
            // 
            this.grdAllRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdAllRecord.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grdAllRecord.Location = new System.Drawing.Point(463, 88);
            this.grdAllRecord.Name = "grdAllRecord";
            this.grdAllRecord.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdAllRecord.Size = new System.Drawing.Size(439, 141);
            this.grdAllRecord.TabIndex = 185;
            this.grdAllRecord.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.grdAllRecord_DataBindingComplete);
            this.grdAllRecord.DoubleClick += new System.EventHandler(this.grdAllRecord_DoubleClick);
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(606, 63);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(218, 20);
            this.txtDescription.TabIndex = 186;
            // 
            // btnMasterSearch
            // 
            this.btnMasterSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasterSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnMasterSearch.Location = new System.Drawing.Point(830, 61);
            this.btnMasterSearch.Name = "btnMasterSearch";
            this.btnMasterSearch.Size = new System.Drawing.Size(70, 23);
            this.btnMasterSearch.TabIndex = 187;
            this.btnMasterSearch.Text = "&2. SEARCH";
            this.btnMasterSearch.UseVisualStyleBackColor = true;
            this.btnMasterSearch.Click += new System.EventHandler(this.btnMasterSearch_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label3.Location = new System.Drawing.Point(559, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 188;
            this.label3.Text = "Search";
            // 
            // cmdNextYear
            // 
            this.cmdNextYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdNextYear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdNextYear.Location = new System.Drawing.Point(240, 155);
            this.cmdNextYear.Name = "cmdNextYear";
            this.cmdNextYear.Size = new System.Drawing.Size(77, 23);
            this.cmdNextYear.TabIndex = 193;
            this.cmdNextYear.Text = "&4.Next Year";
            this.cmdNextYear.UseVisualStyleBackColor = true;
            this.cmdNextYear.Click += new System.EventHandler(this.cmdNextYear_Click);
            // 
            // lblstartyear
            // 
            this.lblstartyear.AutoSize = true;
            this.lblstartyear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblstartyear.Location = new System.Drawing.Point(116, 88);
            this.lblstartyear.Name = "lblstartyear";
            this.lblstartyear.Size = new System.Drawing.Size(31, 13);
            this.lblstartyear.TabIndex = 191;
            this.lblstartyear.Text = "0000";
            // 
            // lblendyear
            // 
            this.lblendyear.AutoSize = true;
            this.lblendyear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblendyear.Location = new System.Drawing.Point(188, 88);
            this.lblendyear.Name = "lblendyear";
            this.lblendyear.Size = new System.Drawing.Size(31, 13);
            this.lblendyear.TabIndex = 191;
            this.lblendyear.Text = "0000";
            // 
            // lblFYFrom
            // 
            this.lblFYFrom.AutoSize = true;
            this.lblFYFrom.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFYFrom.Location = new System.Drawing.Point(237, 130);
            this.lblFYFrom.Name = "lblFYFrom";
            this.lblFYFrom.Size = new System.Drawing.Size(63, 13);
            this.lblFYFrom.TabIndex = 192;
            this.lblFYFrom.Text = "00/00/0000";
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.button1.Location = new System.Drawing.Point(349, 196);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 194;
            this.button1.Text = "C&LEAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmFinancialYear
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 272);
            this.ControlBox = false;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmdNextYear);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.cmdSearchPayGroup);
            this.Controls.Add(this.btnMasterSearch);
            this.Controls.Add(this.LastDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblFYFrom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.grdAllRecord);
            this.Controls.Add(this.FirstDate);
            this.Controls.Add(this.FyEndYear);
            this.Controls.Add(this.btnFetch);
            this.Controls.Add(this.lblWageFrom);
            this.Controls.Add(this.FyStartYear);
            this.Controls.Add(this.YearTo);
            this.Controls.Add(this.lblstartyear);
            this.Controls.Add(this.lblendyear);
            this.Controls.Add(this.YearFrom);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.cmdEdit);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblExcelFileName);
            this.Controls.Add(this.lblWageTo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmFinancialYear";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "FINANCIAL YEAR";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmFinancialYear_FormClosing);
            this.Load += new System.EventHandler(this.frmFinancialYear_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdAllRecord)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblExcelFileName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker FirstDate;
        private System.Windows.Forms.DateTimePicker LastDate;
        private System.Windows.Forms.Button cmdSearchPayGroup;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Button cmdCancel;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.Button cmdEdit;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Label lblWageTo;
        private System.Windows.Forms.Label lblWageFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox FyStartYear;
        private System.Windows.Forms.MaskedTextBox FyEndYear;
        private System.Windows.Forms.Label YearFrom;
        private System.Windows.Forms.Label YearTo;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.DataGridView grdAllRecord;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnMasterSearch;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblendyear;
        private System.Windows.Forms.Label lblstartyear;
        private System.Windows.Forms.Label lblFYFrom;
        private System.Windows.Forms.Button cmdNextYear;
        private System.Windows.Forms.Button button1;
    }
}