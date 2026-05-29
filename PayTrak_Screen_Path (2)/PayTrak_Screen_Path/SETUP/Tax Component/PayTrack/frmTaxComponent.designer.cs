namespace PayTrak
{
    partial class frmTaxComponent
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
            this.cmbComponentType = new System.Windows.Forms.ComboBox();
            this.lblComponentType = new System.Windows.Forms.Label();
            this.Description = new System.Windows.Forms.TextBox();
            this.ShortName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblShortName = new System.Windows.Forms.Label();
            this.lblComponentValue = new System.Windows.Forms.Label();
            this.cmbEntryType = new System.Windows.Forms.ComboBox();
            this.lblEntryType = new System.Windows.Forms.Label();
            this.SequenceOrder = new System.Windows.Forms.TextBox();
            this.lblSequenceOrder = new System.Windows.Forms.Label();
            this.chkShowInTaskRegister = new System.Windows.Forms.CheckBox();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.cmdEdit = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();
            this.btnFetch = new System.Windows.Forms.Button();
            this.grdListOfValues = new System.Windows.Forms.DataGridView();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnMasterSearch = new System.Windows.Forms.Button();
            this.txtformulla = new System.Windows.Forms.TextBox();
            this.txtNDecl = new System.Windows.Forms.TextBox();
            this.lblNDeclaration = new System.Windows.Forms.Label();
            this.dtComp = new System.Windows.Forms.DateTimePicker();
            this.chkStatusYes = new System.Windows.Forms.CheckBox();
            this.chkStatusNo = new System.Windows.Forms.CheckBox();
            this.ComponentValue = new System.Windows.Forms.TextBox();
            this.cmdFormula = new System.Windows.Forms.Button();
            this.chkIsFormulaReq = new System.Windows.Forms.CheckBox();
            this.cmdClear = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbRoundOff = new System.Windows.Forms.ComboBox();
            this.lblRoundedOffTo = new System.Windows.Forms.Label();
            this.txtRoundOff = new System.Windows.Forms.TextBox();
            this.lblValue = new System.Windows.Forms.Label();
            this.TaxAdjustmentChk = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.grdListOfValues)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbComponentType
            // 
            this.cmbComponentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbComponentType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbComponentType.FormattingEnabled = true;
            this.cmbComponentType.Items.AddRange(new object[] {
            "USER ENTRY",
            "FORMULA",
            "STRING"});
            this.cmbComponentType.Location = new System.Drawing.Point(125, 120);
            this.cmbComponentType.Name = "cmbComponentType";
            this.cmbComponentType.Size = new System.Drawing.Size(152, 21);
            this.cmbComponentType.TabIndex = 3;
            this.cmbComponentType.SelectedIndexChanged += new System.EventHandler(this.cmbComponentType_SelectedIndexChanged);
            // 
            // lblComponentType
            // 
            this.lblComponentType.AutoSize = true;
            this.lblComponentType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblComponentType.Location = new System.Drawing.Point(26, 125);
            this.lblComponentType.Name = "lblComponentType";
            this.lblComponentType.Size = new System.Drawing.Size(96, 13);
            this.lblComponentType.TabIndex = 42;
            this.lblComponentType.Text = "Component Type:";
            // 
            // Description
            // 
            this.Description.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.Description.Location = new System.Drawing.Point(124, 92);
            this.Description.Name = "Description";
            this.Description.Size = new System.Drawing.Size(290, 22);
            this.Description.TabIndex = 2;
            this.Description.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Description_KeyPress);
            // 
            // ShortName
            // 
            this.ShortName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ShortName.Location = new System.Drawing.Point(124, 65);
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
            this.lblDescription.Location = new System.Drawing.Point(26, 100);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(69, 13);
            this.lblDescription.TabIndex = 38;
            this.lblDescription.Text = "Description:";
            // 
            // lblShortName
            // 
            this.lblShortName.AutoSize = true;
            this.lblShortName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblShortName.Location = new System.Drawing.Point(26, 69);
            this.lblShortName.Name = "lblShortName";
            this.lblShortName.Size = new System.Drawing.Size(70, 13);
            this.lblShortName.TabIndex = 37;
            this.lblShortName.Text = "Short Name:";
            // 
            // lblComponentValue
            // 
            this.lblComponentValue.AutoSize = true;
            this.lblComponentValue.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblComponentValue.Location = new System.Drawing.Point(26, 154);
            this.lblComponentValue.Name = "lblComponentValue";
            this.lblComponentValue.Size = new System.Drawing.Size(102, 13);
            this.lblComponentValue.TabIndex = 44;
            this.lblComponentValue.Text = "Component Value:";
            // 
            // cmbEntryType
            // 
            this.cmbEntryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEntryType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbEntryType.FormattingEnabled = true;
            this.cmbEntryType.Items.AddRange(new object[] {
            "Yearly",
            "Monthly"});
            this.cmbEntryType.Location = new System.Drawing.Point(124, 176);
            this.cmbEntryType.Name = "cmbEntryType";
            this.cmbEntryType.Size = new System.Drawing.Size(152, 21);
            this.cmbEntryType.TabIndex = 9;
            // 
            // lblEntryType
            // 
            this.lblEntryType.AutoSize = true;
            this.lblEntryType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblEntryType.Location = new System.Drawing.Point(25, 181);
            this.lblEntryType.Name = "lblEntryType";
            this.lblEntryType.Size = new System.Drawing.Size(61, 13);
            this.lblEntryType.TabIndex = 47;
            this.lblEntryType.Text = "Entry Type:";
            // 
            // SequenceOrder
            // 
            this.SequenceOrder.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.SequenceOrder.Location = new System.Drawing.Point(124, 203);
            this.SequenceOrder.Name = "SequenceOrder";
            this.SequenceOrder.Size = new System.Drawing.Size(153, 22);
            this.SequenceOrder.TabIndex = 10;
            // 
            // lblSequenceOrder
            // 
            this.lblSequenceOrder.AutoSize = true;
            this.lblSequenceOrder.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSequenceOrder.Location = new System.Drawing.Point(25, 207);
            this.lblSequenceOrder.Name = "lblSequenceOrder";
            this.lblSequenceOrder.Size = new System.Drawing.Size(93, 13);
            this.lblSequenceOrder.TabIndex = 49;
            this.lblSequenceOrder.Text = "Sequence Order:";
            // 
            // chkShowInTaskRegister
            // 
            this.chkShowInTaskRegister.AutoSize = true;
            this.chkShowInTaskRegister.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkShowInTaskRegister.Location = new System.Drawing.Point(294, 205);
            this.chkShowInTaskRegister.Name = "chkShowInTaskRegister";
            this.chkShowInTaskRegister.Size = new System.Drawing.Size(131, 17);
            this.chkShowInTaskRegister.TabIndex = 11;
            this.chkShowInTaskRegister.Text = "Show In Tax Register";
            this.chkShowInTaskRegister.UseVisualStyleBackColor = true;
            // 
            // cmdCancel
            // 
            this.cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdCancel.Location = new System.Drawing.Point(260, 294);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(75, 23);
            this.cmdCancel.TabIndex = 16;
            this.cmdCancel.Text = "&CANCEL";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSave.Location = new System.Drawing.Point(181, 294);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(75, 23);
            this.cmdSave.TabIndex = 15;
            this.cmdSave.Text = "&SAVE";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdEdit
            // 
            this.cmdEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdEdit.Location = new System.Drawing.Point(102, 294);
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(75, 23);
            this.cmdEdit.TabIndex = 14;
            this.cmdEdit.Text = "&EDIT";
            this.cmdEdit.UseVisualStyleBackColor = true;
            this.cmdEdit.Click += new System.EventHandler(this.cmdEdit_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAdd.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdAdd.Location = new System.Drawing.Point(23, 294);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(75, 23);
            this.cmdAdd.TabIndex = 13;
            this.cmdAdd.Text = "&ADD";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClose.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClose.Location = new System.Drawing.Point(800, 294);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(75, 23);
            this.cmdClose.TabIndex = 17;
            this.cmdClose.Text = "&X-CLOSE";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // btnFetch
            // 
            this.btnFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFetch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnFetch.Location = new System.Drawing.Point(432, 65);
            this.btnFetch.Name = "btnFetch";
            this.btnFetch.Size = new System.Drawing.Size(75, 23);
            this.btnFetch.TabIndex = 18;
            this.btnFetch.Text = "&1. FetchAll";
            this.btnFetch.UseVisualStyleBackColor = true;
            this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
            // 
            // grdListOfValues
            // 
            this.grdListOfValues.AllowUserToAddRows = false;
            this.grdListOfValues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdListOfValues.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grdListOfValues.Location = new System.Drawing.Point(432, 89);
            this.grdListOfValues.Name = "grdListOfValues";
            this.grdListOfValues.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdListOfValues.Size = new System.Drawing.Size(443, 186);
            this.grdListOfValues.TabIndex = 59;
            this.grdListOfValues.DoubleClick += new System.EventHandler(this.grdListOfValues_DoubleClick);
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(606, 65);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(187, 20);
            this.txtDescription.TabIndex = 19;
            // 
            // btnMasterSearch
            // 
            this.btnMasterSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasterSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnMasterSearch.Location = new System.Drawing.Point(800, 65);
            this.btnMasterSearch.Name = "btnMasterSearch";
            this.btnMasterSearch.Size = new System.Drawing.Size(75, 23);
            this.btnMasterSearch.TabIndex = 20;
            this.btnMasterSearch.Text = "&2. Search";
            this.btnMasterSearch.UseVisualStyleBackColor = true;
            this.btnMasterSearch.Click += new System.EventHandler(this.btnMasterSearch_Click);
            // 
            // txtformulla
            // 
            this.txtformulla.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtformulla.Location = new System.Drawing.Point(314, 256);
            this.txtformulla.Name = "txtformulla";
            this.txtformulla.Size = new System.Drawing.Size(21, 22);
            this.txtformulla.TabIndex = 130;
            this.txtformulla.Visible = false;
            // 
            // txtNDecl
            // 
            this.txtNDecl.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtNDecl.Location = new System.Drawing.Point(124, 231);
            this.txtNDecl.Name = "txtNDecl";
            this.txtNDecl.Size = new System.Drawing.Size(153, 22);
            this.txtNDecl.TabIndex = 12;
            this.txtNDecl.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNDecl_KeyPress);
            // 
            // lblNDeclaration
            // 
            this.lblNDeclaration.AutoSize = true;
            this.lblNDeclaration.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNDeclaration.Location = new System.Drawing.Point(25, 234);
            this.lblNDeclaration.Name = "lblNDeclaration";
            this.lblNDeclaration.Size = new System.Drawing.Size(77, 13);
            this.lblNDeclaration.TabIndex = 131;
            this.lblNDeclaration.Text = "NDeclaration:";
            // 
            // dtComp
            // 
            this.dtComp.Enabled = false;
            this.dtComp.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.dtComp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtComp.Location = new System.Drawing.Point(260, 150);
            this.dtComp.Name = "dtComp";
            this.dtComp.Size = new System.Drawing.Size(16, 22);
            this.dtComp.TabIndex = 6;
            this.dtComp.ValueChanged += new System.EventHandler(this.dtComp_ValueChanged);
            // 
            // chkStatusYes
            // 
            this.chkStatusYes.AutoSize = true;
            this.chkStatusYes.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkStatusYes.Location = new System.Drawing.Point(294, 155);
            this.chkStatusYes.Name = "chkStatusYes";
            this.chkStatusYes.Size = new System.Drawing.Size(41, 17);
            this.chkStatusYes.TabIndex = 7;
            this.chkStatusYes.Text = "Yes";
            this.chkStatusYes.UseVisualStyleBackColor = true;
            this.chkStatusYes.CheckedChanged += new System.EventHandler(this.chkStatusYes_CheckedChanged);
            // 
            // chkStatusNo
            // 
            this.chkStatusNo.AutoSize = true;
            this.chkStatusNo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkStatusNo.Location = new System.Drawing.Point(344, 154);
            this.chkStatusNo.Name = "chkStatusNo";
            this.chkStatusNo.Size = new System.Drawing.Size(41, 17);
            this.chkStatusNo.TabIndex = 8;
            this.chkStatusNo.Text = "No";
            this.chkStatusNo.UseVisualStyleBackColor = true;
            this.chkStatusNo.CheckedChanged += new System.EventHandler(this.chkStatusNo_CheckedChanged);
            // 
            // ComponentValue
            // 
            this.ComponentValue.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ComponentValue.Location = new System.Drawing.Point(125, 150);
            this.ComponentValue.Name = "ComponentValue";
            this.ComponentValue.ReadOnly = true;
            this.ComponentValue.Size = new System.Drawing.Size(130, 22);
            this.ComponentValue.TabIndex = 5;
            // 
            // cmdFormula
            // 
            this.cmdFormula.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdFormula.Location = new System.Drawing.Point(281, 118);
            this.cmdFormula.Name = "cmdFormula";
            this.cmdFormula.Size = new System.Drawing.Size(25, 25);
            this.cmdFormula.TabIndex = 4;
            this.cmdFormula.Text = "...";
            this.cmdFormula.UseVisualStyleBackColor = true;
            this.cmdFormula.Click += new System.EventHandler(this.cmdFormula_Click);
            // 
            // chkIsFormulaReq
            // 
            this.chkIsFormulaReq.AutoSize = true;
            this.chkIsFormulaReq.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkIsFormulaReq.Location = new System.Drawing.Point(294, 180);
            this.chkIsFormulaReq.Name = "chkIsFormulaReq";
            this.chkIsFormulaReq.Size = new System.Drawing.Size(129, 17);
            this.chkIsFormulaReq.TabIndex = 132;
            this.chkIsFormulaReq.Text = "Is Formula Required";
            this.chkIsFormulaReq.UseVisualStyleBackColor = true;
            this.chkIsFormulaReq.Visible = false;
            // 
            // cmdClear
            // 
            this.cmdClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClear.Location = new System.Drawing.Point(339, 294);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(75, 23);
            this.cmdClear.TabIndex = 133;
            this.cmdClear.Text = "C&LEAR";
            this.cmdClear.UseVisualStyleBackColor = true;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label3.Location = new System.Drawing.Point(513, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 13);
            this.label3.TabIndex = 134;
            this.label3.Text = "Search by name:";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(19, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(9, 13);
            this.label2.TabIndex = 135;
            this.label2.Text = "*";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(19, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(9, 13);
            this.label1.TabIndex = 136;
            this.label1.Text = "*";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(19, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(9, 13);
            this.label4.TabIndex = 137;
            this.label4.Text = "*";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(19, 154);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(9, 13);
            this.label5.TabIndex = 138;
            this.label5.Text = "*";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(19, 181);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(9, 13);
            this.label6.TabIndex = 139;
            this.label6.Text = "*";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(229, 262);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(9, 13);
            this.label9.TabIndex = 145;
            this.label9.Text = "*";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(22, 263);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(9, 13);
            this.label7.TabIndex = 144;
            this.label7.Text = "*";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbRoundOff
            // 
            this.cmbRoundOff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoundOff.FormattingEnabled = true;
            this.cmbRoundOff.Items.AddRange(new object[] {
            "LOWER",
            "HIGHER",
            "NEAREST",
            "NONE"});
            this.cmbRoundOff.Location = new System.Drawing.Point(125, 259);
            this.cmbRoundOff.Name = "cmbRoundOff";
            this.cmbRoundOff.Size = new System.Drawing.Size(98, 21);
            this.cmbRoundOff.TabIndex = 141;
            // 
            // lblRoundedOffTo
            // 
            this.lblRoundedOffTo.AutoSize = true;
            this.lblRoundedOffTo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblRoundedOffTo.Location = new System.Drawing.Point(33, 263);
            this.lblRoundedOffTo.Name = "lblRoundedOffTo";
            this.lblRoundedOffTo.Size = new System.Drawing.Size(92, 13);
            this.lblRoundedOffTo.TabIndex = 140;
            this.lblRoundedOffTo.Text = "Rounded Off To:";
            this.lblRoundedOffTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtRoundOff
            // 
            this.txtRoundOff.Location = new System.Drawing.Point(295, 258);
            this.txtRoundOff.Name = "txtRoundOff";
            this.txtRoundOff.Size = new System.Drawing.Size(99, 20);
            this.txtRoundOff.TabIndex = 143;
            // 
            // lblValue
            // 
            this.lblValue.AutoSize = true;
            this.lblValue.Location = new System.Drawing.Point(242, 262);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(37, 13);
            this.lblValue.TabIndex = 142;
            this.lblValue.Text = "Value:";
            this.lblValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TaxAdjustmentChk
            // 
            this.TaxAdjustmentChk.AutoSize = true;
            this.TaxAdjustmentChk.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.TaxAdjustmentChk.Location = new System.Drawing.Point(295, 228);
            this.TaxAdjustmentChk.Name = "TaxAdjustmentChk";
            this.TaxAdjustmentChk.Size = new System.Drawing.Size(122, 17);
            this.TaxAdjustmentChk.TabIndex = 146;
            this.TaxAdjustmentChk.Text = "Adjustment Import";
            this.TaxAdjustmentChk.UseVisualStyleBackColor = true;
            // 
            // frmTaxComponent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(905, 334);
            this.ControlBox = false;
            this.Controls.Add(this.TaxAdjustmentChk);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbRoundOff);
            this.Controls.Add(this.lblRoundedOffTo);
            this.Controls.Add(this.txtRoundOff);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmdClear);
            this.Controls.Add(this.chkIsFormulaReq);
            this.Controls.Add(this.ComponentValue);
            this.Controls.Add(this.chkStatusNo);
            this.Controls.Add(this.chkStatusYes);
            this.Controls.Add(this.dtComp);
            this.Controls.Add(this.txtNDecl);
            this.Controls.Add(this.lblNDeclaration);
            this.Controls.Add(this.txtformulla);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.btnMasterSearch);
            this.Controls.Add(this.grdListOfValues);
            this.Controls.Add(this.btnFetch);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.cmdEdit);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.chkShowInTaskRegister);
            this.Controls.Add(this.SequenceOrder);
            this.Controls.Add(this.lblSequenceOrder);
            this.Controls.Add(this.cmbEntryType);
            this.Controls.Add(this.lblEntryType);
            this.Controls.Add(this.cmdFormula);
            this.Controls.Add(this.lblComponentValue);
            this.Controls.Add(this.cmbComponentType);
            this.Controls.Add(this.lblComponentType);
            this.Controls.Add(this.Description);
            this.Controls.Add(this.ShortName);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblShortName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmTaxComponent";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "TAX COMPONENT";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTaxComponent_FormClosing);
            this.Load += new System.EventHandler(this.frmTaxComponent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdListOfValues)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbComponentType;
        private System.Windows.Forms.Label lblComponentType;
        private System.Windows.Forms.TextBox Description;
        private System.Windows.Forms.TextBox ShortName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblShortName;
        private System.Windows.Forms.Label lblComponentValue;
        private System.Windows.Forms.ComboBox cmbEntryType;
        private System.Windows.Forms.Label lblEntryType;
        private System.Windows.Forms.TextBox SequenceOrder;
        private System.Windows.Forms.Label lblSequenceOrder;
        private System.Windows.Forms.CheckBox chkShowInTaskRegister;
        private System.Windows.Forms.Button cmdCancel;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Button cmdEdit;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.DataGridView grdListOfValues;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnMasterSearch;
        private System.Windows.Forms.TextBox txtformulla;
        private System.Windows.Forms.TextBox txtNDecl;
        private System.Windows.Forms.Label lblNDeclaration;
        private System.Windows.Forms.DateTimePicker dtComp;
        private System.Windows.Forms.CheckBox chkStatusYes;
        private System.Windows.Forms.CheckBox chkStatusNo;
        private System.Windows.Forms.TextBox ComponentValue;
        private System.Windows.Forms.Button cmdFormula;
        private System.Windows.Forms.CheckBox chkIsFormulaReq;
        private System.Windows.Forms.Button cmdClear;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbRoundOff;
        private System.Windows.Forms.Label lblRoundedOffTo;
        private System.Windows.Forms.TextBox txtRoundOff;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.CheckBox TaxAdjustmentChk;
    }
}