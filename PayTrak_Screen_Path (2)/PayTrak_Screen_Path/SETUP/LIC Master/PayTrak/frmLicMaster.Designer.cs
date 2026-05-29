namespace PayTrak
{
    partial class frmLicMaster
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
            this.dtLicPeriodTo = new System.Windows.Forms.DateTimePicker();
            this.dtLicPeriodFrom = new System.Windows.Forms.DateTimePicker();
            this.lblLeavePeriodTo = new System.Windows.Forms.Label();
            this.lblLeavePeriodFrom = new System.Windows.Forms.Label();
            this.cmdDescriptionSearch = new System.Windows.Forms.Button();
            this.Description = new System.Windows.Forms.TextBox();
            this.ShortName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblShortName = new System.Windows.Forms.Label();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.cmdEdit = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdClose = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnMasterSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.grdAllRecord = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grdAllRecord)).BeginInit();
            this.SuspendLayout();
            // 
            // dtLicPeriodTo
            // 
            this.dtLicPeriodTo.CustomFormat = "dd-MMM-yyyy";
            this.dtLicPeriodTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtLicPeriodTo.Location = new System.Drawing.Point(342, 109);
            this.dtLicPeriodTo.Name = "dtLicPeriodTo";
            this.dtLicPeriodTo.ShowUpDown = true;
            this.dtLicPeriodTo.Size = new System.Drawing.Size(88, 22);
            this.dtLicPeriodTo.TabIndex = 4;
            // 
            // dtLicPeriodFrom
            // 
            this.dtLicPeriodFrom.CustomFormat = "dd-MMM-yyyy";
            this.dtLicPeriodFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtLicPeriodFrom.Location = new System.Drawing.Point(144, 109);
            this.dtLicPeriodFrom.Name = "dtLicPeriodFrom";
            this.dtLicPeriodFrom.ShowUpDown = true;
            this.dtLicPeriodFrom.Size = new System.Drawing.Size(88, 22);
            this.dtLicPeriodFrom.TabIndex = 3;
            // 
            // lblLeavePeriodTo
            // 
            this.lblLeavePeriodTo.AutoSize = true;
            this.lblLeavePeriodTo.Location = new System.Drawing.Point(249, 113);
            this.lblLeavePeriodTo.Name = "lblLeavePeriodTo";
            this.lblLeavePeriodTo.Size = new System.Drawing.Size(88, 13);
            this.lblLeavePeriodTo.TabIndex = 45;
            this.lblLeavePeriodTo.Text = "Leave Period To:";
            // 
            // lblLeavePeriodFrom
            // 
            this.lblLeavePeriodFrom.AutoSize = true;
            this.lblLeavePeriodFrom.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblLeavePeriodFrom.Location = new System.Drawing.Point(39, 113);
            this.lblLeavePeriodFrom.Name = "lblLeavePeriodFrom";
            this.lblLeavePeriodFrom.Size = new System.Drawing.Size(103, 13);
            this.lblLeavePeriodFrom.TabIndex = 44;
            this.lblLeavePeriodFrom.Text = "Leave Period From:";
            // 
            // cmdDescriptionSearch
            // 
            this.cmdDescriptionSearch.Location = new System.Drawing.Point(83, 224);
            this.cmdDescriptionSearch.Name = "cmdDescriptionSearch";
            this.cmdDescriptionSearch.Size = new System.Drawing.Size(25, 25);
            this.cmdDescriptionSearch.TabIndex = 43;
            this.cmdDescriptionSearch.Text = "...";
            this.cmdDescriptionSearch.UseVisualStyleBackColor = true;
            this.cmdDescriptionSearch.Visible = false;
            this.cmdDescriptionSearch.Click += new System.EventHandler(this.cmdDescriptionSearch_Click);
            // 
            // Description
            // 
            this.Description.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.Description.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.Description.Location = new System.Drawing.Point(144, 85);
            this.Description.MaxLength = 60;
            this.Description.Name = "Description";
            this.Description.Size = new System.Drawing.Size(315, 22);
            this.Description.TabIndex = 2;
            this.Description.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Description_KeyPress);
            // 
            // ShortName
            // 
            this.ShortName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ShortName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ShortName.Location = new System.Drawing.Point(144, 61);
            this.ShortName.MaxLength = 10;
            this.ShortName.Name = "ShortName";
            this.ShortName.Size = new System.Drawing.Size(153, 22);
            this.ShortName.TabIndex = 1;
            this.ShortName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ShortName_KeyPress);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDescription.Location = new System.Drawing.Point(39, 89);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(69, 13);
            this.lblDescription.TabIndex = 40;
            this.lblDescription.Text = "Description:";
            // 
            // lblShortName
            // 
            this.lblShortName.AutoSize = true;
            this.lblShortName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblShortName.Location = new System.Drawing.Point(39, 65);
            this.lblShortName.Name = "lblShortName";
            this.lblShortName.Size = new System.Drawing.Size(70, 13);
            this.lblShortName.TabIndex = 39;
            this.lblShortName.Text = "Short Name:";
            // 
            // cmdCancel
            // 
            this.cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdCancel.Location = new System.Drawing.Point(306, 146);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(75, 23);
            this.cmdCancel.TabIndex = 8;
            this.cmdCancel.Text = "&CANCEL";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSave.Location = new System.Drawing.Point(226, 146);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(75, 23);
            this.cmdSave.TabIndex = 7;
            this.cmdSave.Text = "&SAVE";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdEdit
            // 
            this.cmdEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdEdit.Location = new System.Drawing.Point(144, 146);
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(75, 23);
            this.cmdEdit.TabIndex = 6;
            this.cmdEdit.Text = "&EDIT";
            this.cmdEdit.UseVisualStyleBackColor = true;
            this.cmdEdit.Click += new System.EventHandler(this.cmdEdit_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAdd.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdAdd.Location = new System.Drawing.Point(63, 146);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(75, 23);
            this.cmdAdd.TabIndex = 5;
            this.cmdAdd.Text = "&ADD";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(42, 224);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(17, 22);
            this.txtSearch.TabIndex = 52;
            this.txtSearch.Visible = false;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(24, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(9, 13);
            this.label4.TabIndex = 101;
            this.label4.Text = "*";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(24, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(9, 13);
            this.label3.TabIndex = 100;
            this.label3.Text = "*";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(24, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(9, 13);
            this.label2.TabIndex = 99;
            this.label2.Text = "*";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmdClose
            // 
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClose.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClose.Location = new System.Drawing.Point(834, 212);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(75, 23);
            this.cmdClose.TabIndex = 9;
            this.cmdClose.Text = "&X-CLOSE";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnSearch.Location = new System.Drawing.Point(479, 60);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "&1.Fetch All";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtDescription
            // 
            this.txtDescription.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtDescription.Location = new System.Drawing.Point(639, 61);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(189, 22);
            this.txtDescription.TabIndex = 11;
            // 
            // btnMasterSearch
            // 
            this.btnMasterSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasterSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnMasterSearch.Location = new System.Drawing.Point(834, 60);
            this.btnMasterSearch.Name = "btnMasterSearch";
            this.btnMasterSearch.Size = new System.Drawing.Size(75, 23);
            this.btnMasterSearch.TabIndex = 12;
            this.btnMasterSearch.Text = "&2.Search";
            this.btnMasterSearch.UseVisualStyleBackColor = true;
            this.btnMasterSearch.Click += new System.EventHandler(this.btnMasterSearch_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.Location = new System.Drawing.Point(560, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 143;
            this.label1.Text = "Search Name";
            // 
            // grdAllRecord
            // 
            this.grdAllRecord.AllowUserToAddRows = false;
            this.grdAllRecord.AllowUserToResizeColumns = false;
            this.grdAllRecord.AllowUserToResizeRows = false;
            this.grdAllRecord.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.grdAllRecord.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.grdAllRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdAllRecord.Location = new System.Drawing.Point(479, 85);
            this.grdAllRecord.Name = "grdAllRecord";
            this.grdAllRecord.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdAllRecord.Size = new System.Drawing.Size(430, 121);
            this.grdAllRecord.TabIndex = 126;
            this.grdAllRecord.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.grdAllRecord_DataBindingComplete);
            this.grdAllRecord.DoubleClick += new System.EventHandler(this.grdAllRecord_DoubleClick);
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.button1.Location = new System.Drawing.Point(385, 146);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 144;
            this.button1.Text = "C&LEAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmLicMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(934, 264);
            this.ControlBox = false;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnMasterSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.grdAllRecord);
            this.Controls.Add(this.ShortName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblShortName);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.cmdDescriptionSearch);
            this.Controls.Add(this.Description);
            this.Controls.Add(this.dtLicPeriodFrom);
            this.Controls.Add(this.cmdEdit);
            this.Controls.Add(this.dtLicPeriodTo);
            this.Controls.Add(this.lblLeavePeriodFrom);
            this.Controls.Add(this.lblLeavePeriodTo);
            this.Controls.Add(this.cmdAdd);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmLicMaster";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "LIC MASTER";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmLicMaster_FormClosing);
            this.Load += new System.EventHandler(this.frmLicMaster_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdAllRecord)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtLicPeriodTo;
        private System.Windows.Forms.DateTimePicker dtLicPeriodFrom;
        private System.Windows.Forms.Label lblLeavePeriodTo;
        private System.Windows.Forms.Label lblLeavePeriodFrom;
        private System.Windows.Forms.Button cmdDescriptionSearch;
        private System.Windows.Forms.TextBox Description;
        private System.Windows.Forms.TextBox ShortName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblShortName;
        private System.Windows.Forms.Button cmdCancel;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Button cmdEdit;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnMasterSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grdAllRecord;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
    }
}