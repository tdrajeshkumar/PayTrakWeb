namespace PayTrak
{
    partial class frmMastersMapping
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
            this.cmbExlsheetname = new System.Windows.Forms.ComboBox();
            this.lblExlsheetname = new System.Windows.Forms.Label();
            this.cmbScreenname = new System.Windows.Forms.ComboBox();
            this.lblScreenName = new System.Windows.Forms.Label();
            this.plScreenMapping = new System.Windows.Forms.Panel();
            this.lblExlName = new System.Windows.Forms.Label();
            this.cmdUpload = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmdEdit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.Chkconfirm = new System.Windows.Forms.CheckBox();
            this.openFileExcel = new System.Windows.Forms.OpenFileDialog();
            this.grdMasterImport = new System.Windows.Forms.DataGridView();
            this.plScreenMapping.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdMasterImport)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbExlsheetname
            // 
            this.cmbExlsheetname.FormattingEnabled = true;
            this.cmbExlsheetname.Location = new System.Drawing.Point(132, 124);
            this.cmbExlsheetname.Name = "cmbExlsheetname";
            this.cmbExlsheetname.Size = new System.Drawing.Size(204, 21);
            this.cmbExlsheetname.TabIndex = 9;
            this.cmbExlsheetname.SelectedIndexChanged += new System.EventHandler(this.cmbExlsheetname_SelectedIndexChanged);
            // 
            // lblExlsheetname
            // 
            this.lblExlsheetname.AutoSize = true;
            this.lblExlsheetname.Location = new System.Drawing.Point(26, 132);
            this.lblExlsheetname.Name = "lblExlsheetname";
            this.lblExlsheetname.Size = new System.Drawing.Size(98, 13);
            this.lblExlsheetname.TabIndex = 8;
            this.lblExlsheetname.Text = "Excel Sheet Name:";
            // 
            // cmbScreenname
            // 
            this.cmbScreenname.FormattingEnabled = true;
            this.cmbScreenname.Items.AddRange(new object[] {
            "FixedSalaryImport",
            "VariableSalaryEarning",
            "VariableSalaryDeduction",
            "VariableSalaryOthers",
            "TaxDeclaration",
            "TaxProof",
            "RentDeclaration",
            "RentProof",
            "EMployeeOtherInformation",
            "TaxAdjustment",
            "MasterImport",
            "LIcDetails",
            "LeaveBalance",
            "LeaveEntry",
            "LossOfPay",
            "LossOfDeletion",
            "LossOfPayRepay",
            "ReimbursementEligiblity",
            "ReimbursementClaim",
            "PreYearBalance",
            "NewJoinee",
            "ExistingEmployee"});
            this.cmbScreenname.Location = new System.Drawing.Point(132, 70);
            this.cmbScreenname.Name = "cmbScreenname";
            this.cmbScreenname.Size = new System.Drawing.Size(204, 21);
            this.cmbScreenname.TabIndex = 7;
            // 
            // lblScreenName
            // 
            this.lblScreenName.AutoSize = true;
            this.lblScreenName.Location = new System.Drawing.Point(26, 78);
            this.lblScreenName.Name = "lblScreenName";
            this.lblScreenName.Size = new System.Drawing.Size(75, 13);
            this.lblScreenName.TabIndex = 6;
            this.lblScreenName.Text = "Screen Name:";
            // 
            // plScreenMapping
            // 
            this.plScreenMapping.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.plScreenMapping.Controls.Add(this.lblExlName);
            this.plScreenMapping.Controls.Add(this.cmdUpload);
            this.plScreenMapping.Controls.Add(this.txtFilePath);
            this.plScreenMapping.Controls.Add(this.lblMessage);
            this.plScreenMapping.Controls.Add(this.cmdAdd);
            this.plScreenMapping.Controls.Add(this.cmdEdit);
            this.plScreenMapping.Controls.Add(this.btnCancel);
            this.plScreenMapping.Controls.Add(this.btnSubmit);
            this.plScreenMapping.Controls.Add(this.Chkconfirm);
            this.plScreenMapping.Location = new System.Drawing.Point(13, 15);
            this.plScreenMapping.Name = "plScreenMapping";
            this.plScreenMapping.Size = new System.Drawing.Size(408, 198);
            this.plScreenMapping.TabIndex = 10;
            // 
            // lblExlName
            // 
            this.lblExlName.AutoSize = true;
            this.lblExlName.Location = new System.Drawing.Point(11, 86);
            this.lblExlName.Name = "lblExlName";
            this.lblExlName.Size = new System.Drawing.Size(61, 13);
            this.lblExlName.TabIndex = 95;
            this.lblExlName.Text = "Excel Path:";
            this.lblExlName.Click += new System.EventHandler(this.lblExlName_Click);
            // 
            // cmdUpload
            // 
            this.cmdUpload.Location = new System.Drawing.Point(326, 79);
            this.cmdUpload.Name = "cmdUpload";
            this.cmdUpload.Size = new System.Drawing.Size(66, 23);
            this.cmdUpload.TabIndex = 4;
            this.cmdUpload.Text = "Upload";
            this.cmdUpload.UseVisualStyleBackColor = true;
            this.cmdUpload.Click += new System.EventHandler(this.cmdUpload_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(117, 81);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(204, 20);
            this.txtFilePath.TabIndex = 94;
            this.txtFilePath.TextChanged += new System.EventHandler(this.txtFilePath_TextChanged);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.Location = new System.Drawing.Point(3, 3);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(151, 20);
            this.lblMessage.TabIndex = 93;
            this.lblMessage.Text = "Masters Mapping:";
            this.lblMessage.Click += new System.EventHandler(this.lblMessage_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.Location = new System.Drawing.Point(117, 156);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(66, 23);
            this.cmdAdd.TabIndex = 9;
            this.cmdAdd.Text = "ADD";
            this.cmdAdd.UseVisualStyleBackColor = true;
            // 
            // cmdEdit
            // 
            this.cmdEdit.Location = new System.Drawing.Point(186, 156);
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(66, 23);
            this.cmdEdit.TabIndex = 8;
            this.cmdEdit.Text = "EDIT";
            this.cmdEdit.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(324, 156);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(66, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(255, 156);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(66, 23);
            this.btnSubmit.TabIndex = 6;
            this.btnSubmit.Text = "SAVE";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // Chkconfirm
            // 
            this.Chkconfirm.AutoSize = true;
            this.Chkconfirm.Location = new System.Drawing.Point(325, 111);
            this.Chkconfirm.Name = "Chkconfirm";
            this.Chkconfirm.Size = new System.Drawing.Size(61, 17);
            this.Chkconfirm.TabIndex = 0;
            this.Chkconfirm.Text = "Confirm";
            this.Chkconfirm.UseVisualStyleBackColor = true;
            // 
            // openFileExcel
            // 
            this.openFileExcel.FileName = "openFileExcel";
            // 
            // grdMasterImport
            // 
            this.grdMasterImport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdMasterImport.Location = new System.Drawing.Point(13, 219);
            this.grdMasterImport.Name = "grdMasterImport";
            this.grdMasterImport.Size = new System.Drawing.Size(408, 176);
            this.grdMasterImport.TabIndex = 11;
            // 
            // frmMastersMapping
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 407);
            this.Controls.Add(this.grdMasterImport);
            this.Controls.Add(this.cmbExlsheetname);
            this.Controls.Add(this.lblExlsheetname);
            this.Controls.Add(this.cmbScreenname);
            this.Controls.Add(this.lblScreenName);
            this.Controls.Add(this.plScreenMapping);
            this.Name = "frmMastersMapping";
            this.Text = "Masters Mapping";
            this.plScreenMapping.ResumeLayout(false);
            this.plScreenMapping.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdMasterImport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbExlsheetname;
        private System.Windows.Forms.Label lblExlsheetname;
        private System.Windows.Forms.ComboBox cmbScreenname;
        private System.Windows.Forms.Label lblScreenName;
        private System.Windows.Forms.Panel plScreenMapping;
        private System.Windows.Forms.Label lblExlName;
        private System.Windows.Forms.Button cmdUpload;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.Button cmdEdit;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.CheckBox Chkconfirm;
        private System.Windows.Forms.OpenFileDialog openFileExcel;
        private System.Windows.Forms.DataGridView grdMasterImport;
    }
}