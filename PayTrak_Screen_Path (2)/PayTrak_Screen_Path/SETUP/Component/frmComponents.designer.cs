namespace PayTrak
{
    partial class frmComponents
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
            this.lblShortName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblPayGroup = new System.Windows.Forms.Label();
            this.lblGLCode = new System.Windows.Forms.Label();
            this.lblComponentType = new System.Windows.Forms.Label();
            this.lblDataType = new System.Windows.Forms.Label();
            this.lblCalculationType = new System.Windows.Forms.Label();
            this.lblListValues = new System.Windows.Forms.Label();
            this.lblSequenceOrder = new System.Windows.Forms.Label();
            this.lblRoundedOffTo = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.ShortName = new System.Windows.Forms.TextBox();
            this.Description = new System.Windows.Forms.TextBox();
            this.gltextBox = new System.Windows.Forms.TextBox();
            this.chkProrata = new System.Windows.Forms.CheckBox();
            this.chkArrears = new System.Windows.Forms.CheckBox();
            this.cmbComponentType = new System.Windows.Forms.ComboBox();
            this.cmbDataType = new System.Windows.Forms.ComboBox();
            this.cmbCalculationType = new System.Windows.Forms.ComboBox();
            this.cmdFormula = new System.Windows.Forms.Button();
            this.ListValues = new System.Windows.Forms.TextBox();
            this.SequenceOrder = new System.Windows.Forms.TextBox();
            this.cmbRoundOff = new System.Windows.Forms.ComboBox();
            this.txtRoundOff = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkTakenForEncashment = new System.Windows.Forms.CheckBox();
            this.chkAffectedByQtrPaid = new System.Windows.Forms.CheckBox();
            this.chkAffectedByHalfPaid = new System.Windows.Forms.CheckBox();
            this.chkAffectedByUnPaid = new System.Windows.Forms.CheckBox();
            this.chkShowInPayslip = new System.Windows.Forms.CheckBox();
            this.cmdDescriptionSearch = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmdEdit = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.chkESI = new System.Windows.Forms.CheckBox();
            this.chkAbstractOrCTC = new System.Windows.Forms.CheckBox();
            this.chkShowInPayRegister = new System.Windows.Forms.CheckBox();
            this.chkCarryForward = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.GvPayGroup = new System.Windows.Forms.DataGridView();
            this.txtformulla = new System.Windows.Forms.TextBox();
            this.chkImport = new System.Windows.Forms.CheckBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdClose = new System.Windows.Forms.Button();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnMasterSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.grdListOfValues = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnFetch = new System.Windows.Forms.Button();
            this.cmdClear = new System.Windows.Forms.Button();
            this.formulabtn = new System.Windows.Forms.Button();
            this.chkIsFormulaMultiPayGroup = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvPayGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListOfValues)).BeginInit();
            this.SuspendLayout();
            // 
            // lblShortName
            // 
            this.lblShortName.AutoSize = true;
            this.lblShortName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblShortName.Location = new System.Drawing.Point(37, 69);
            this.lblShortName.Name = "lblShortName";
            this.lblShortName.Size = new System.Drawing.Size(70, 13);
            this.lblShortName.TabIndex = 0;
            this.lblShortName.Text = "Short Name:";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDescription.Location = new System.Drawing.Point(37, 93);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(69, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Description:";
            // 
            // lblPayGroup
            // 
            this.lblPayGroup.AutoSize = true;
            this.lblPayGroup.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPayGroup.Location = new System.Drawing.Point(38, 131);
            this.lblPayGroup.Name = "lblPayGroup";
            this.lblPayGroup.Size = new System.Drawing.Size(63, 13);
            this.lblPayGroup.TabIndex = 2;
            this.lblPayGroup.Text = "Pay Group:";
            // 
            // lblGLCode
            // 
            this.lblGLCode.AutoSize = true;
            this.lblGLCode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblGLCode.Location = new System.Drawing.Point(37, 180);
            this.lblGLCode.Name = "lblGLCode";
            this.lblGLCode.Size = new System.Drawing.Size(53, 13);
            this.lblGLCode.TabIndex = 3;
            this.lblGLCode.Text = "GL Code:";
            // 
            // lblComponentType
            // 
            this.lblComponentType.AutoSize = true;
            this.lblComponentType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblComponentType.Location = new System.Drawing.Point(37, 206);
            this.lblComponentType.Name = "lblComponentType";
            this.lblComponentType.Size = new System.Drawing.Size(96, 13);
            this.lblComponentType.TabIndex = 4;
            this.lblComponentType.Text = "Component Type:";
            // 
            // lblDataType
            // 
            this.lblDataType.AutoSize = true;
            this.lblDataType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDataType.Location = new System.Drawing.Point(37, 232);
            this.lblDataType.Name = "lblDataType";
            this.lblDataType.Size = new System.Drawing.Size(59, 13);
            this.lblDataType.TabIndex = 5;
            this.lblDataType.Text = "Data Type:";
            // 
            // lblCalculationType
            // 
            this.lblCalculationType.AutoSize = true;
            this.lblCalculationType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblCalculationType.Location = new System.Drawing.Point(37, 258);
            this.lblCalculationType.Name = "lblCalculationType";
            this.lblCalculationType.Size = new System.Drawing.Size(93, 13);
            this.lblCalculationType.TabIndex = 6;
            this.lblCalculationType.Text = "Calculation Type:";
            this.lblCalculationType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblListValues
            // 
            this.lblListValues.AutoSize = true;
            this.lblListValues.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblListValues.Location = new System.Drawing.Point(37, 284);
            this.lblListValues.Name = "lblListValues";
            this.lblListValues.Size = new System.Drawing.Size(63, 13);
            this.lblListValues.TabIndex = 7;
            this.lblListValues.Text = "List Values:";
            this.lblListValues.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSequenceOrder
            // 
            this.lblSequenceOrder.AutoSize = true;
            this.lblSequenceOrder.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSequenceOrder.Location = new System.Drawing.Point(37, 308);
            this.lblSequenceOrder.Name = "lblSequenceOrder";
            this.lblSequenceOrder.Size = new System.Drawing.Size(93, 13);
            this.lblSequenceOrder.TabIndex = 8;
            this.lblSequenceOrder.Text = "Sequence Order:";
            this.lblSequenceOrder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRoundedOffTo
            // 
            this.lblRoundedOffTo.AutoSize = true;
            this.lblRoundedOffTo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblRoundedOffTo.Location = new System.Drawing.Point(37, 334);
            this.lblRoundedOffTo.Name = "lblRoundedOffTo";
            this.lblRoundedOffTo.Size = new System.Drawing.Size(92, 13);
            this.lblRoundedOffTo.TabIndex = 9;
            this.lblRoundedOffTo.Text = "Rounded Off To:";
            this.lblRoundedOffTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue
            // 
            this.lblValue.AutoSize = true;
            this.lblValue.Location = new System.Drawing.Point(240, 334);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(37, 13);
            this.lblValue.TabIndex = 10;
            this.lblValue.Text = "Value:";
            this.lblValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ShortName
            // 
            this.ShortName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ShortName.Location = new System.Drawing.Point(128, 65);
            this.ShortName.MaxLength = 10;
            this.ShortName.Name = "ShortName";
            this.ShortName.Size = new System.Drawing.Size(153, 20);
            this.ShortName.TabIndex = 1;
            this.ShortName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.ShortName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // Description
            // 
            this.Description.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.Description.Location = new System.Drawing.Point(128, 89);
            this.Description.MaxLength = 50;
            this.Description.Name = "Description";
            this.Description.Size = new System.Drawing.Size(339, 20);
            this.Description.TabIndex = 2;
            this.Description.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            // 
            // gltextBox
            // 
            this.gltextBox.Location = new System.Drawing.Point(129, 176);
            this.gltextBox.MaxLength = 50;
            this.gltextBox.Name = "gltextBox";
            this.gltextBox.Size = new System.Drawing.Size(152, 20);
            this.gltextBox.TabIndex = 4;
            this.gltextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox3_KeyPress);
            // 
            // chkProrata
            // 
            this.chkProrata.AutoSize = true;
            this.chkProrata.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkProrata.Location = new System.Drawing.Point(317, 178);
            this.chkProrata.Name = "chkProrata";
            this.chkProrata.Size = new System.Drawing.Size(73, 17);
            this.chkProrata.TabIndex = 12;
            this.chkProrata.Text = "Pro - rata";
            this.chkProrata.UseVisualStyleBackColor = true;
            // 
            // chkArrears
            // 
            this.chkArrears.AutoSize = true;
            this.chkArrears.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkArrears.Location = new System.Drawing.Point(410, 178);
            this.chkArrears.Name = "chkArrears";
            this.chkArrears.Size = new System.Drawing.Size(62, 17);
            this.chkArrears.TabIndex = 13;
            this.chkArrears.Text = "Arrears";
            this.chkArrears.UseVisualStyleBackColor = true;
            // 
            // cmbComponentType
            // 
            this.cmbComponentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbComponentType.FormattingEnabled = true;
            this.cmbComponentType.Location = new System.Drawing.Point(129, 202);
            this.cmbComponentType.Name = "cmbComponentType";
            this.cmbComponentType.Size = new System.Drawing.Size(152, 21);
            this.cmbComponentType.TabIndex = 5;
            this.cmbComponentType.SelectedIndexChanged += new System.EventHandler(this.cmbComponentType_SelectedIndexChanged);
            // 
            // cmbDataType
            // 
            this.cmbDataType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDataType.FormattingEnabled = true;
            this.cmbDataType.Location = new System.Drawing.Point(129, 228);
            this.cmbDataType.Name = "cmbDataType";
            this.cmbDataType.Size = new System.Drawing.Size(152, 21);
            this.cmbDataType.TabIndex = 6;
            this.cmbDataType.SelectedIndexChanged += new System.EventHandler(this.cmbComponentType_SelectedIndexChanged);
            // 
            // cmbCalculationType
            // 
            this.cmbCalculationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalculationType.FormattingEnabled = true;
            this.cmbCalculationType.Location = new System.Drawing.Point(129, 254);
            this.cmbCalculationType.Name = "cmbCalculationType";
            this.cmbCalculationType.Size = new System.Drawing.Size(152, 21);
            this.cmbCalculationType.TabIndex = 7;
            this.cmbCalculationType.SelectedIndexChanged += new System.EventHandler(this.cmbCalculationType_SelectedIndexChanged);
            // 
            // cmdFormula
            // 
            this.cmdFormula.Location = new System.Drawing.Point(283, 252);
            this.cmdFormula.Name = "cmdFormula";
            this.cmdFormula.Size = new System.Drawing.Size(25, 25);
            this.cmdFormula.TabIndex = 22;
            this.cmdFormula.Text = "...";
            this.cmdFormula.UseVisualStyleBackColor = true;
            this.cmdFormula.Click += new System.EventHandler(this.cmdFormula_Click);
            // 
            // ListValues
            // 
            this.ListValues.Location = new System.Drawing.Point(129, 280);
            this.ListValues.Name = "ListValues";
            this.ListValues.Size = new System.Drawing.Size(153, 20);
            this.ListValues.TabIndex = 8;
            this.ListValues.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ListValues_KeyPress);
            // 
            // SequenceOrder
            // 
            this.SequenceOrder.Location = new System.Drawing.Point(129, 304);
            this.SequenceOrder.Name = "SequenceOrder";
            this.SequenceOrder.Size = new System.Drawing.Size(49, 20);
            this.SequenceOrder.TabIndex = 9;
            this.SequenceOrder.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ListValues_KeyPress);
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
            this.cmbRoundOff.Location = new System.Drawing.Point(129, 330);
            this.cmbRoundOff.Name = "cmbRoundOff";
            this.cmbRoundOff.Size = new System.Drawing.Size(98, 21);
            this.cmbRoundOff.TabIndex = 10;
            this.cmbRoundOff.SelectedIndexChanged += new System.EventHandler(this.cmbRoundOff_SelectedIndexChanged);
            // 
            // txtRoundOff
            // 
            this.txtRoundOff.Location = new System.Drawing.Point(283, 330);
            this.txtRoundOff.Name = "txtRoundOff";
            this.txtRoundOff.Size = new System.Drawing.Size(89, 20);
            this.txtRoundOff.TabIndex = 11;
            this.txtRoundOff.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ListValues_KeyPress);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.chkTakenForEncashment);
            this.panel1.Controls.Add(this.chkAffectedByQtrPaid);
            this.panel1.Controls.Add(this.chkAffectedByHalfPaid);
            this.panel1.Controls.Add(this.chkAffectedByUnPaid);
            this.panel1.Controls.Add(this.chkShowInPayslip);
            this.panel1.Location = new System.Drawing.Point(314, 197);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(155, 103);
            this.panel1.TabIndex = 14;
            // 
            // chkTakenForEncashment
            // 
            this.chkTakenForEncashment.AutoSize = true;
            this.chkTakenForEncashment.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkTakenForEncashment.Location = new System.Drawing.Point(10, 81);
            this.chkTakenForEncashment.Name = "chkTakenForEncashment";
            this.chkTakenForEncashment.Size = new System.Drawing.Size(140, 17);
            this.chkTakenForEncashment.TabIndex = 18;
            this.chkTakenForEncashment.Text = "Taken For Encashment";
            this.chkTakenForEncashment.UseVisualStyleBackColor = true;
            // 
            // chkAffectedByQtrPaid
            // 
            this.chkAffectedByQtrPaid.AutoSize = true;
            this.chkAffectedByQtrPaid.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkAffectedByQtrPaid.Location = new System.Drawing.Point(10, 62);
            this.chkAffectedByQtrPaid.Name = "chkAffectedByQtrPaid";
            this.chkAffectedByQtrPaid.Size = new System.Drawing.Size(131, 17);
            this.chkAffectedByQtrPaid.TabIndex = 17;
            this.chkAffectedByQtrPaid.Text = "Affected By Qtr. Paid";
            this.chkAffectedByQtrPaid.UseVisualStyleBackColor = true;
            // 
            // chkAffectedByHalfPaid
            // 
            this.chkAffectedByHalfPaid.AutoSize = true;
            this.chkAffectedByHalfPaid.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkAffectedByHalfPaid.Location = new System.Drawing.Point(10, 43);
            this.chkAffectedByHalfPaid.Name = "chkAffectedByHalfPaid";
            this.chkAffectedByHalfPaid.Size = new System.Drawing.Size(133, 17);
            this.chkAffectedByHalfPaid.TabIndex = 16;
            this.chkAffectedByHalfPaid.Text = "Affected By Half Paid";
            this.chkAffectedByHalfPaid.UseVisualStyleBackColor = true;
            // 
            // chkAffectedByUnPaid
            // 
            this.chkAffectedByUnPaid.AutoSize = true;
            this.chkAffectedByUnPaid.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkAffectedByUnPaid.Location = new System.Drawing.Point(10, 24);
            this.chkAffectedByUnPaid.Name = "chkAffectedByUnPaid";
            this.chkAffectedByUnPaid.Size = new System.Drawing.Size(125, 17);
            this.chkAffectedByUnPaid.TabIndex = 15;
            this.chkAffectedByUnPaid.Text = "Affected By Unpaid";
            this.chkAffectedByUnPaid.UseVisualStyleBackColor = true;
            // 
            // chkShowInPayslip
            // 
            this.chkShowInPayslip.AutoSize = true;
            this.chkShowInPayslip.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkShowInPayslip.Location = new System.Drawing.Point(10, 5);
            this.chkShowInPayslip.Name = "chkShowInPayslip";
            this.chkShowInPayslip.Size = new System.Drawing.Size(106, 17);
            this.chkShowInPayslip.TabIndex = 14;
            this.chkShowInPayslip.Text = "Show In Payslip";
            this.chkShowInPayslip.UseVisualStyleBackColor = true;
            // 
            // cmdDescriptionSearch
            // 
            this.cmdDescriptionSearch.Location = new System.Drawing.Point(920, 433);
            this.cmdDescriptionSearch.Name = "cmdDescriptionSearch";
            this.cmdDescriptionSearch.Size = new System.Drawing.Size(25, 25);
            this.cmdDescriptionSearch.TabIndex = 29;
            this.cmdDescriptionSearch.Text = "S";
            this.cmdDescriptionSearch.UseVisualStyleBackColor = true;
            this.cmdDescriptionSearch.Visible = false;
            this.cmdDescriptionSearch.Click += new System.EventHandler(this.cmdDescriptionSearch_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAdd.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdAdd.Location = new System.Drawing.Point(48, 402);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(74, 27);
            this.cmdAdd.TabIndex = 25;
            this.cmdAdd.Text = "&ADD";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // cmdEdit
            // 
            this.cmdEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdEdit.Location = new System.Drawing.Point(126, 402);
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(74, 27);
            this.cmdEdit.TabIndex = 26;
            this.cmdEdit.Text = "&EDIT";
            this.cmdEdit.UseVisualStyleBackColor = true;
            this.cmdEdit.Click += new System.EventHandler(this.cmdEdit_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdSave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdSave.Location = new System.Drawing.Point(203, 402);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(74, 27);
            this.cmdSave.TabIndex = 27;
            this.cmdSave.Text = "&SAVE";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdCancel
            // 
            this.cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdCancel.Location = new System.Drawing.Point(281, 402);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(74, 27);
            this.cmdCancel.TabIndex = 28;
            this.cmdCancel.Text = "&CANCEL";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // chkESI
            // 
            this.chkESI.AutoSize = true;
            this.chkESI.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkESI.Location = new System.Drawing.Point(426, 306);
            this.chkESI.Name = "chkESI";
            this.chkESI.Size = new System.Drawing.Size(41, 17);
            this.chkESI.TabIndex = 21;
            this.chkESI.Text = "ESI";
            this.chkESI.UseVisualStyleBackColor = true;
            // 
            // chkAbstractOrCTC
            // 
            this.chkAbstractOrCTC.AutoSize = true;
            this.chkAbstractOrCTC.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkAbstractOrCTC.Location = new System.Drawing.Point(314, 306);
            this.chkAbstractOrCTC.Name = "chkAbstractOrCTC";
            this.chkAbstractOrCTC.Size = new System.Drawing.Size(96, 17);
            this.chkAbstractOrCTC.TabIndex = 20;
            this.chkAbstractOrCTC.Text = "Abstract / CTC";
            this.chkAbstractOrCTC.UseVisualStyleBackColor = true;
            // 
            // chkShowInPayRegister
            // 
            this.chkShowInPayRegister.AutoSize = true;
            this.chkShowInPayRegister.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkShowInPayRegister.Location = new System.Drawing.Point(187, 306);
            this.chkShowInPayRegister.Name = "chkShowInPayRegister";
            this.chkShowInPayRegister.Size = new System.Drawing.Size(133, 17);
            this.chkShowInPayRegister.TabIndex = 19;
            this.chkShowInPayRegister.Text = "Show In Pay Register";
            this.chkShowInPayRegister.UseVisualStyleBackColor = true;
            // 
            // chkCarryForward
            // 
            this.chkCarryForward.AutoSize = true;
            this.chkCarryForward.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkCarryForward.Location = new System.Drawing.Point(378, 328);
            this.chkCarryForward.Name = "chkCarryForward";
            this.chkCarryForward.Size = new System.Drawing.Size(98, 17);
            this.chkCarryForward.TabIndex = 23;
            this.chkCarryForward.Text = "Carry Forward";
            this.chkCarryForward.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(457, 409);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(315, 20);
            this.txtSearch.TabIndex = 40;
            this.txtSearch.Visible = false;
            // 
            // GvPayGroup
            // 
            this.GvPayGroup.AllowUserToAddRows = false;
            this.GvPayGroup.AllowUserToDeleteRows = false;
            this.GvPayGroup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GvPayGroup.ColumnHeadersVisible = false;
            this.GvPayGroup.Location = new System.Drawing.Point(129, 116);
            this.GvPayGroup.Name = "GvPayGroup";
            this.GvPayGroup.RowHeadersVisible = false;
            this.GvPayGroup.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.GvPayGroup.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GvPayGroup.Size = new System.Drawing.Size(340, 54);
            this.GvPayGroup.TabIndex = 3;
            this.GvPayGroup.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvPayGroup_CellEnter);
            this.GvPayGroup.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.GvPayGroup_DataBindingComplete);
            // 
            // txtformulla
            // 
            this.txtformulla.Location = new System.Drawing.Point(331, 65);
            this.txtformulla.Name = "txtformulla";
            this.txtformulla.Size = new System.Drawing.Size(100, 20);
            this.txtformulla.TabIndex = 106;
            this.txtformulla.Visible = false;
            // 
            // chkImport
            // 
            this.chkImport.AutoSize = true;
            this.chkImport.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkImport.Location = new System.Drawing.Point(378, 345);
            this.chkImport.Name = "chkImport";
            this.chkImport.Size = new System.Drawing.Size(92, 17);
            this.chkImport.TabIndex = 24;
            this.chkImport.Text = "Show Import";
            this.chkImport.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(26, 258);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(9, 13);
            this.label11.TabIndex = 105;
            this.label11.Text = "*";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(26, 231);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(9, 13);
            this.label10.TabIndex = 104;
            this.label10.Text = "*";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(231, 333);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(9, 13);
            this.label9.TabIndex = 103;
            this.label9.Text = "*";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(26, 334);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(9, 13);
            this.label7.TabIndex = 102;
            this.label7.Text = "*";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(26, 308);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(9, 13);
            this.label8.TabIndex = 101;
            this.label8.Text = "*";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(26, 131);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(9, 13);
            this.label6.TabIndex = 100;
            this.label6.Text = "*";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(26, 205);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(9, 13);
            this.label4.TabIndex = 99;
            this.label4.Text = "*";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(26, 181);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(9, 13);
            this.label5.TabIndex = 98;
            this.label5.Text = "*";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(26, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(9, 13);
            this.label3.TabIndex = 97;
            this.label3.Text = "*";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(26, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(9, 13);
            this.label2.TabIndex = 96;
            this.label2.Text = "*";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmdClose
            // 
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClose.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClose.Location = new System.Drawing.Point(881, 402);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(74, 27);
            this.cmdClose.TabIndex = 29;
            this.cmdClose.Text = "&X-CLOSE";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            this.cmdClose.Enter += new System.EventHandler(this.cmdClose_Enter);
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(611, 70);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(151, 20);
            this.txtDescription.TabIndex = 33;
            this.txtDescription.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            // 
            // btnMasterSearch
            // 
            this.btnMasterSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasterSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnMasterSearch.Location = new System.Drawing.Point(768, 64);
            this.btnMasterSearch.Name = "btnMasterSearch";
            this.btnMasterSearch.Size = new System.Drawing.Size(107, 27);
            this.btnMasterSearch.TabIndex = 34;
            this.btnMasterSearch.Text = "&2. Search in Table";
            this.btnMasterSearch.UseVisualStyleBackColor = true;
            this.btnMasterSearch.Click += new System.EventHandler(this.btnMasterSearch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.Location = new System.Drawing.Point(564, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 126;
            this.label1.Text = "Search";
            // 
            // grdListOfValues
            // 
            this.grdListOfValues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdListOfValues.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grdListOfValues.Location = new System.Drawing.Point(482, 96);
            this.grdListOfValues.Name = "grdListOfValues";
            this.grdListOfValues.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdListOfValues.Size = new System.Drawing.Size(473, 300);
            this.grdListOfValues.TabIndex = 32;
            this.grdListOfValues.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdListOfValues_CellDoubleClick);
            this.grdListOfValues.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdListOfValues_RowEnter);
            this.grdListOfValues.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.grdListOfValues_RowPostPaint);
            this.grdListOfValues.SelectionChanged += new System.EventHandler(this.grdListOfValues_SelectionChanged);
            this.grdListOfValues.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.grdListOfValues_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnSearch.Location = new System.Drawing.Point(881, 64);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(74, 27);
            this.btnSearch.TabIndex = 30;
            this.btnSearch.Text = "&3. SEARCH";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnFetch
            // 
            this.btnFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFetch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnFetch.Location = new System.Drawing.Point(484, 64);
            this.btnFetch.Name = "btnFetch";
            this.btnFetch.Size = new System.Drawing.Size(74, 27);
            this.btnFetch.TabIndex = 31;
            this.btnFetch.Text = "&1. Fetch All";
            this.btnFetch.UseVisualStyleBackColor = true;
            this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
            // 
            // cmdClear
            // 
            this.cmdClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClear.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdClear.Location = new System.Drawing.Point(359, 402);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(74, 27);
            this.cmdClear.TabIndex = 125;
            this.cmdClear.Text = "C&LEAR";
            this.cmdClear.UseVisualStyleBackColor = true;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // formulabtn
            // 
            this.formulabtn.Location = new System.Drawing.Point(312, 372);
            this.formulabtn.Name = "formulabtn";
            this.formulabtn.Size = new System.Drawing.Size(27, 25);
            this.formulabtn.TabIndex = 128;
            this.formulabtn.Text = "...";
            this.formulabtn.UseVisualStyleBackColor = true;
            this.formulabtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // chkIsFormulaMultiPayGroup
            // 
            this.chkIsFormulaMultiPayGroup.AutoSize = true;
            this.chkIsFormulaMultiPayGroup.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkIsFormulaMultiPayGroup.Location = new System.Drawing.Point(128, 376);
            this.chkIsFormulaMultiPayGroup.Name = "chkIsFormulaMultiPayGroup";
            this.chkIsFormulaMultiPayGroup.Size = new System.Drawing.Size(178, 17);
            this.chkIsFormulaMultiPayGroup.TabIndex = 129;
            this.chkIsFormulaMultiPayGroup.Text = "Formula Split Pay Group Wise";
            this.chkIsFormulaMultiPayGroup.UseVisualStyleBackColor = true;
            // 
            // frmComponents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 466);
            this.ControlBox = false;
            this.Controls.Add(this.chkIsFormulaMultiPayGroup);
            this.Controls.Add(this.formulabtn);
            this.Controls.Add(this.txtformulla);
            this.Controls.Add(this.cmdClear);
            this.Controls.Add(this.chkImport);
            this.Controls.Add(this.btnFetch);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnMasterSearch);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.grdListOfValues);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmdDescriptionSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.GvPayGroup);
            this.Controls.Add(this.cmdEdit);
            this.Controls.Add(this.lblShortName);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.chkCarryForward);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.cmbComponentType);
            this.Controls.Add(this.chkESI);
            this.Controls.Add(this.cmbDataType);
            this.Controls.Add(this.lblPayGroup);
            this.Controls.Add(this.cmbCalculationType);
            this.Controls.Add(this.chkAbstractOrCTC);
            this.Controls.Add(this.chkArrears);
            this.Controls.Add(this.lblGLCode);
            this.Controls.Add(this.cmdFormula);
            this.Controls.Add(this.chkShowInPayRegister);
            this.Controls.Add(this.chkProrata);
            this.Controls.Add(this.lblComponentType);
            this.Controls.Add(this.ListValues);
            this.Controls.Add(this.lblDataType);
            this.Controls.Add(this.gltextBox);
            this.Controls.Add(this.lblCalculationType);
            this.Controls.Add(this.SequenceOrder);
            this.Controls.Add(this.lblListValues);
            this.Controls.Add(this.Description);
            this.Controls.Add(this.lblSequenceOrder);
            this.Controls.Add(this.cmbRoundOff);
            this.Controls.Add(this.lblRoundedOffTo);
            this.Controls.Add(this.ShortName);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtRoundOff);
            this.Controls.Add(this.lblValue);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmComponents";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "COMPONENTS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmComponents_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmComponents_FormClosed);
            this.Load += new System.EventHandler(this.frmComponents_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvPayGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListOfValues)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblShortName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblPayGroup;
        private System.Windows.Forms.Label lblGLCode;
        private System.Windows.Forms.Label lblComponentType;
        private System.Windows.Forms.Label lblDataType;
        private System.Windows.Forms.Label lblCalculationType;
        private System.Windows.Forms.Label lblListValues;
        private System.Windows.Forms.Label lblSequenceOrder;
        private System.Windows.Forms.Label lblRoundedOffTo;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.TextBox ShortName;
        private System.Windows.Forms.TextBox Description;
        private System.Windows.Forms.TextBox gltextBox;
        private System.Windows.Forms.CheckBox chkProrata;
        private System.Windows.Forms.CheckBox chkArrears;
        private System.Windows.Forms.ComboBox cmbComponentType;
        private System.Windows.Forms.ComboBox cmbDataType;
        private System.Windows.Forms.ComboBox cmbCalculationType;
        private System.Windows.Forms.Button cmdFormula;
        private System.Windows.Forms.TextBox ListValues;
        private System.Windows.Forms.TextBox SequenceOrder;
        private System.Windows.Forms.ComboBox cmbRoundOff;
        private System.Windows.Forms.TextBox txtRoundOff;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkShowInPayslip;
        private System.Windows.Forms.CheckBox chkTakenForEncashment;
        private System.Windows.Forms.CheckBox chkAffectedByQtrPaid;
        private System.Windows.Forms.CheckBox chkAffectedByHalfPaid;
        private System.Windows.Forms.CheckBox chkAffectedByUnPaid;
        private System.Windows.Forms.Button cmdDescriptionSearch;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.Button cmdEdit;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Button cmdCancel;
        private System.Windows.Forms.CheckBox chkESI;
        private System.Windows.Forms.CheckBox chkAbstractOrCTC;
        private System.Windows.Forms.CheckBox chkShowInPayRegister;
        private System.Windows.Forms.CheckBox chkCarryForward;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView GvPayGroup;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnMasterSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grdListOfValues;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.CheckBox chkImport;
        private System.Windows.Forms.TextBox txtformulla;
        private System.Windows.Forms.Button cmdClear;
        private System.Windows.Forms.Button formulabtn;
        private System.Windows.Forms.CheckBox chkIsFormulaMultiPayGroup;
    }
}