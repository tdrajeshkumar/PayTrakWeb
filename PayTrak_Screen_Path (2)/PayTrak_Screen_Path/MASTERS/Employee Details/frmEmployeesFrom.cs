using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PayTrak.BusinessLogic;
using PayTrak.Repository;
using MetroFramework.Forms;
namespace PayTrak
{
    public partial class frmEmployeesFrom : MetroForm
    {

        public enum FormState
        {
            None = 0,
            AddMode = 1,
            EditMode = 2
        };
        public FormState _FS = FormState.None;
        public int RecordId=0;

        string _SQLConStr = string.Empty;
        CommonBusinessLogic Commons = new CommonBusinessLogic();
        EmployeesBusinessLogic EMPBL = new EmployeesBusinessLogic();
        ToolTip buttonToolTip = new ToolTip();
      
        public frmEmployeesFrom()
        {
            InitializeComponent();
            try
            {

                //_SQLConStr = Commons.GetConnectionString();
                _SQLConStr = Program.connstring;
                //Commons.BindDropDownList(cmbActiveStatus, "Name", "Id", "Id,Name", "ActiveStatusMaster", _SQLConStr);
                //cmbActiveStatus.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbActiveStatus,"ActiveStatusMaster"," Id, ShortName as Name","1=1",_SQLConStr);
                cmbActiveStatus.SelectedIndex = -1;


                //Commons.BindDropDownList(cmbTitle, "Name", "Id", "Id,Name", "Titlemaster", _SQLConStr);
                //cmbTitle.SelectedIndex = -1;
                //Commons.BindDropDownList(cmbMaritalStatus, "Name", "Id", "Id,Name", "MaritalStatusMaster",_SQLConStr);
                //cmbMaritalStatus.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbPayMode, "Name", "Id", "Id,Name", "paymodemaster", "1=1", _SQLConStr);
                //cmbPayMode.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbReimPayMode, "Name", "Id", "Id,Name", "paymodemaster", "1=1", _SQLConStr);
                //cmbReimPayMode.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbBankName, "Name", "Id", "Id,Name", "BankMaster", "1=1", _SQLConStr);
                //cmbBankName.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbReimBankName, "Name", "Id", "Id,Name", "BankMaster", "1=1", _SQLConStr);
                //cmbReimBankName.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbProcessStatus, "Name", "Id", "Id,Name", "ProcessStatusMaster", "1=1", _SQLConStr);


                //cmbProcessStatus.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbDepartment, "Name", "Id", "Id,Name", "DepartmentMaster", "1=1", _SQLConStr);
                //cmbDepartment.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbDesignation, "Name", "Id", "Id,Name", "DesignationMaster", "1=1", _SQLConStr);
                //cmbDesignation.SelectedIndex = -1;
                //Commons.BindDropDownList(cmbLevelGroup, "Name", "Id", "Id,Name", "LevelMaster", _SQLConStr);
                //cmbLevelGroup.SelectedIndex = -1;

                //Commons.BindDropDownListWithCondition(cmbGrade, "Name", "Id", "Id,Name", "GradeMaster", "1=1", _SQLConStr);
                //cmbGrade.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbCategory, "Name", "Id", "Id,Name", "CategoryMaster", "1=1", _SQLConStr);
                //cmbCategory.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbDivision, "Name", "Id", "Id,Name", "DivisionMaster", "1=1", _SQLConStr);
                //cmbDivision.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbCostCentre, "Name", "Id", "Id,Name", "CostCentreMaster", "1=1", _SQLConStr);
                //cmbCostCentre.SelectedIndex = -1;
                //Commons.BindDropDownList(cmbPersonState, "Name", "Id", "Id,Name", "StateMaster", _SQLConStr);
                //cmbPersonState.SelectedIndex = -1;

                //Commons.BindDropDownListWithCondition(cmbLocation, "Name", "Id", "Id,Name", "LocationMaster", "1=1", _SQLConStr);
                //cmbLocation.SelectedIndex = -1;
                //Commons.BindDropDownList(cmbPTLocation, "Name", "Id", "Id,Name", "PTLOCATIONMASTER", _SQLConStr);
                //cmbPTLocation.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbTDSLocation, "Name", "Id", "Id,Name", "TDSLocationMaster", "1=1", _SQLConStr);
                //cmbTDSLocation.SelectedIndex = -1;

                //Commons.BindDropDownListWithCondition(cmbCompany, "Name", "Id", "Id,Name", "PayGroupMaster", "1=1", _SQLConStr);
                //cmbCompany.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbLeaveGroup, "Name", "Id", "Id,Name", "LeaveGroupMaster", "1=1", _SQLConStr);
                //cmbLeaveGroup.SelectedIndex = -1;


                //Commons.BindDropDownList(cmbTitle, "Name", "Id", "Id,Name", "Titlemaster", _SQLConStr);
                //cmbTitle.SelectedIndex = -1;
                //Commons.BindDropDownList(cmbMaritalStatus, "Name", "Id", "Id,Name", "MaritalStatusMaster",_SQLConStr);
                //cmbMaritalStatus.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbPayMode, "Name", "Id", "Id,Name", "paymodemaster", "1=1", _SQLConStr);
                //cmbPayMode.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbReimPayMode, "Name", "Id", "Id,Name", "paymodemaster", "1=1", _SQLConStr);
                //cmbReimPayMode.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbBankName, "Name", "Id", "Id,Name", "BankMaster", "1=1", _SQLConStr);
                //cmbBankName.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbReimBankName, "Name", "Id", "Id,Name", "BankMaster", "1=1", _SQLConStr);
                //cmbReimBankName.SelectedIndex = -1;
                //Commons.BindDropDownListWithCondition(cmbProcessStatus, "Name", "Id", "Id,Name", "ProcessStatusMaster", "1=1", _SQLConStr);


                cmbProcessStatus.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbDepartment, "DepartmentMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbDepartment.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbDesignation,  "DesignationMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbDesignation.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbLevelGroup,  "LevelMaster", " Id, name + ' - ' + ShortName as Name","1=1", _SQLConStr);
                cmbLevelGroup.SelectedIndex = -1;

                Commons.getDataTableRecorddropdown(cmbGrade,  "GradeMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbGrade.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbCategory,  "CategoryMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbCategory.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbDivision, "DivisionMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbDivision.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbCostCentre, "CostCentreMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbCostCentre.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbPersonState,  "StateMaster", " Id, name + ' - ' + ShortName as Name","1=1", _SQLConStr);
                cmbPersonState.SelectedIndex = -1;

                Commons.getDataTableRecorddropdown(cmbLocation,  "LocationMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbLocation.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbPTLocation, "PTLOCATIONMASTER", " Id, name + ' - ' + ShortName as Name","1=1", _SQLConStr);
                cmbPTLocation.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbTDSLocation, "TDSLocationMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbTDSLocation.SelectedIndex = -1;

                Commons.getDataTableRecorddropdown(cmbCompany, "PayGroupMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbCompany.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbLeaveGroup, "LeaveGroupMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbLeaveGroup.SelectedIndex = -1;



                Commons.getDataTableRecorddropdown(cmbTitle,  "Titlemaster", " Id,  ShortName as Name","1=1", _SQLConStr);
                cmbTitle.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbMaritalStatus, "MaritalStatusMaster", " Id, ShortName as Name", "1=1" ,_SQLConStr);
                cmbMaritalStatus.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbPayMode, "paymodemaster", " Id, ShortName as Name", "1=1", _SQLConStr);
                cmbPayMode.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbReimPayMode, "paymodemaster", " Id,  ShortName as Name", "1=1", _SQLConStr);
                cmbReimPayMode.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbBankName, "BankMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbBankName.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbReimBankName,  "BankMaster", " Id, name + ' - ' + ShortName as Name", "1=1", _SQLConStr);
                cmbReimBankName.SelectedIndex = -1;
                Commons.getDataTableRecorddropdown(cmbProcessStatus, "ProcessStatusMaster", " Id, ShortName as Name", "1=1", _SQLConStr);



                EnableDisableControls(FormState.None);
       
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void EnableDisableControls(FormState _pFS)
        {
            try
            {
                //person start
                txtEmpCode.Enabled =  (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtClientCode.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbActiveStatus.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbTitle.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpFirstName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpMiddleName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpLastName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpDobDate.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpJoiningDate.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                JoiningAppliedFrom.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                optMale.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                optFemale.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpLeavingDate.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                InpResignDate.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbPayMode.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbBankName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtAccNo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtIFSCCode.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtPFNo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtESINo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtUANNo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtPANNo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtAadhaar.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbReimPayMode.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbReimBankName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtReimAccNo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtReimIFSCCode.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                IncEffectiveFrom.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                IncAppliedFrom.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtFatherName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtOfficialEmailId.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);

                cmbMaritalStatus.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtNoOfChildren.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbProcessStatus.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtReimIFSCCode.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                //person end
                //official start
                cmbCompany.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbLeaveGroup.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbDepartment.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbDesignation.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbLevelGroup.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbGrade.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbCategory.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbDivision.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbCostCentre.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbPersonState.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbLocation.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbPTLocation.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmbTDSLocation.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCompAddr1.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCompAddr2.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCompCity.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCompState.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtPrevCompPF.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtPrevCompUAN.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                optConfirmedYES.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                optConfirmedNO.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                
                //offical end
                //common start
                txtCol1.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol2.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol3.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol4.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol5.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol6.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol7.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol8.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol9.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                txtCol10.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                //common end
                //Applicable

                chkPFApplicable.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                chkESIApplicable.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                chkPensionpplicable.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmdSave.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
                cmdEdit.Enabled = (_pFS == FormState.None);
                cmdAdd.Enabled = (_pFS == FormState.None);
                cmdClose.Enabled = (_pFS == FormState.None);
                //Applicable End

                _FS = _pFS;
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
            private void label2_Click(object sender, EventArgs e)
        {

        }

        private void EmployeesFrom_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void CapMiddle_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void InpMiddleName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void cmdTitle_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void cmbCompCity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label34_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label55_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label56_Click(object sender, EventArgs e)
        {

        }

        private void label57_Click(object sender, EventArgs e)
        {

        }

        public void dropDownSetValue(ComboBox obj, string Strval)
        {
            if (Strval == string.Empty)
            {
                obj.SelectedIndex = -1;
            }
            else
            {
                obj.SelectedValue = Convert.ToInt32(Strval);

            }
        }

        public void DataAssign(DateTimePicker ControlDT,string strVal)
        {
            if (strVal == string.Empty)
            {
                ControlDT.Value = DateTime.Now;
            }
            else
            {
                ControlDT.Value = Convert.ToDateTime(strVal);

            }
        }

        private void EmpCodeVerification()
        {
         

        }
        public void showrecord(string EmpCode,string connection)
        {
            EmployeesBusinessLogic bl = new EmployeesBusinessLogic();
            int Id = bl.GetId(EmpCode, connection);
            BindData(Id, connection);


        }
        public bool PanNoValidation()
        {
            if (string.IsNullOrEmpty(txtPANNo.Text))
                return true;
          //  Regex regex = new Regex("^[a-zA-Z]{5}[0-9]{4}[a-zA-Z]{1}$");
            Regex reg = new Regex("[a-zA-Z]{3}[P-p{1}][a-zA-Z]{1}[0-9]{4}[a-zA-Z]{1}$");
            Match match = reg.Match(txtPANNo.Text);

            if (match.Success)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool AadharValidation()
        {
            if (string.IsNullOrEmpty(txtAadhaar.Text))
                return true;
            Regex reg = new Regex("[0-9]{12}$");
            Match match = reg.Match(txtAadhaar.Text);
            if (match.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        public void BindData(int  Id,string ConnectionString)
        {
            EmployeesModel model = SearchByShortName(Id, ConnectionString);
            RecordId = model.Id;
            txtEmpCode.Text = model.EmpCode;
            txtClientCode.Text = model.ClientCode;
            dropDownSetValue(cmbTitle, model.Title);
            InpFirstName.Text = model.Name;
            InpMiddleName.Text = model.MiddleName;
            InpLastName.Text = model.LastName;
            JoiningAppliedFrom.Text = model.JoiningAppliedFrom; 
            if (model.Gender == ('M').ToString())
                optMale.Checked = true;
            else
                optFemale.Checked = true;
            DataAssign(InpDobDate, model.DOB);
            DataAssign(InpJoiningDate, model.DOJ);
            DataAssign(InpLeavingDate, model.DOL);
            DataAssign(InpResignDate, model.DOR);

            InpLeavingDate.Checked = model.DOLStatus;
            InpResignDate.Checked = model.DORStatus;

            dropDownSetValue(cmbCompany, model.PayGroupId);
            dropDownSetValue(cmbLeaveGroup, model.LeaveGroupId);
            dropDownSetValue(cmbDepartment, model.DepartmentID);
            dropDownSetValue(cmbCostCentre, model.CostCentreId);
            dropDownSetValue(cmbGrade, model.GradeId);
            dropDownSetValue(cmbDivision, model.DivisionId);
            dropDownSetValue(cmbDesignation, model.DesignationId);
            dropDownSetValue(cmbCategory, model.CategoryId);
            dropDownSetValue(cmbLocation, model.LocationId);
            dropDownSetValue(cmbPTLocation, model.PTLocationId);
            dropDownSetValue(cmbTDSLocation, model.TDSLocationId);
            dropDownSetValue(cmbPersonState, model.State);
            dropDownSetValue(cmbPayMode, model.PayModeId);
            dropDownSetValue(cmbBankName, model.Bank);
            txtAccNo.Text = model.ACNo;
            txtIFSCCode.Text = model.IFSCCode;
            txtPFNo.Text = model.PFNo;
            txtUANNo.Text = model.UANNo;
            txtAadhaar.Text = model.AadhaarNo;
            txtESINo.Text = model.ESINo;
            txtFatherName.Text = model.FatherName;
            txtCompAddr1.Text = model.CompanyAddress1;
            txtCompAddr2.Text = model.CompanyAddress2;
            txtCompCity.Text = model.CompanyCity;
            txtCompState.Text = model.CompanyState;
            txtOfficialEmailId.Text = model.OfficialEmailId;
            dropDownSetValue(cmbMaritalStatus, model.MaritalStatusId);
            txtNoOfChildren.Text = (model.NoOfChildren == 0 ? string.Empty : Convert.ToString(model.NoOfChildren));
            dropDownSetValue(cmbReimPayMode, model.ReimbursementPayModeId);
            dropDownSetValue(cmbReimBankName, model.ReimbursementBank);
            txtReimAccNo.Text = model.ReimbursementAcNo;
            txtPrevCompPF.Text = model.PreCompanyPFNo;
            txtPrevCompUAN.Text = model.PreCompanyUANNo;
            optConfirmedYES.Checked = false;
            optConfirmedNO.Checked = false;
            if (true == model.NewJoineePensionEligibility)
                optConfirmedYES.Checked = true;
            else
                optConfirmedNO.Checked = true;
            dropDownSetValue(cmbProcessStatus, model.ProcessStatusId);
            dropDownSetValue(cmbActiveStatus, model.ActiveStatusId);

            if (model.IncEffectiveFrom != "")
            {
                DataAssign(IncEffectiveFrom, model.IncEffectiveFrom);
            }
            else
            {
                DataAssign(IncEffectiveFrom, model.DOJ);

            }
            if (model.IncAppliedFrom != "")
            {
                DataAssign(IncAppliedFrom, model.IncAppliedFrom);
            }
            else
            {
                DataAssign(IncAppliedFrom, model.JoiningAppliedFrom);
            }

            txtCol1.Text = model.Col1;
            txtCol2.Text = model.Col2;
            txtCol3.Text = model.Col3;
            txtCol4.Text = model.Col4;
            txtCol5.Text = model.Col5;
            txtCol6.Text = model.Col6;
            txtCol7.Text = model.Col7;
            txtCol8.Text = model.Col8;
            txtCol9.Text = model.Col9;
            txtCol10.Text = model.Col10;
            //model.CreatedOn = DateTime.Now.ToString();
            //model.CreatedBy = "-";
            txtPANNo.Text = model.PANNo;
            dropDownSetValue(cmbLevelGroup, model.LevelGroupId);
            txtReimIFSCCode.Text = model.ReimbursementIFSCCode;
            chkPFApplicable.Checked = model.IsPFApplicable;
            chkESIApplicable.Checked = model.IsESIApplicable;
            chkPensionpplicable.Checked = model.IsPensionApplicable;
        }
        private List<EmpDetailModel> SearchList(string Pdescription, string _SQLConStr)
        {           
            return EMPBL.SearchGetList(Pdescription, _SQLConStr);
        }
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<EmpDetailModel> Lmodel = SearchList(txtSearch.Text, _SQLConStr);

                if (Lmodel.Count == 1)
                {
                    BindData(Lmodel[0].EmpId, _SQLConStr);

                }
                else
                {
                    frmPopUpSearch frmpop = new frmPopUpSearch();
                    DataTable dt = frmpop.dtSearch;
                    foreach (var DTview in Lmodel)
                    {
                        DataRow dr = dt.NewRow();
                        dr["Id"] = DTview.EmpId;
                        dr["Name"] = DTview.Name +"-"+DTview.EmpCode;
                        dt.Rows.Add(dr);
                    }
                    frmpop.SearchGrid.DataSource = dt;
                    frmpop.SearchGrid.Update();
                    frmpop.SearchGrid.Columns["Id"].Visible = false;
                    frmpop.ShowDialog();
                    int id = frmpop.Id;

                    BindData(id, _SQLConStr);


                }

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }





            //try
            //{

            //    showrecord(txtSearch.Text,_SQLConStr);
            //}
            //catch(Exception err)
            //{
            //    MessageBox.Show(err.Message);

            //}
        }

        private EmployeesModel SearchByShortName(int pDescription, string pSQLConString)
        {
            return EMPBL.SearchByShortName(pDescription, pSQLConString);
        }

        private EmployeeValidationModel EmployeeValidation(string columnstring,string pDescription,int Id, string pSQLConString)
        {
             EmployeeValidationModel model = null;
            if(_FS==FormState.AddMode)
            {
                model = EMPBL.EmployeeCodeVerification(columnstring, pDescription,"1=1", pSQLConString);
            }
            else
            {
                model = EMPBL.EmployeeCodeVerification(columnstring, pDescription,"ID Not In ("+Id.ToString()+")", pSQLConString);
            }

            return model;
        }



        private void cmdAdd_Click(object sender, EventArgs e)
        {

            ClearFields();
            EnableDisableControls(FormState.AddMode);
            cmdSearch.Enabled = false;
            cmdEdit.Enabled = false;
            txtEmpCode.Focus();
            optMale.Checked = true;
            optConfirmedNO.Checked = true;

        }
        private void SaveChanges()
        {
         
                ValidateEntries();
                EmployeesModel model = PrepareDataToSave();


                if (_FS == FormState.AddMode)
                {
                    InsertIntoTable(model, _SQLConStr);
                }
                else if (_FS == FormState.EditMode)
                {
                    UpdateToTable(model, _SQLConStr);
                }
         
        }


        private void InsertIntoTable(EmployeesModel model, string _SQLConStr)
        {
           EMPBL.InsertIntEmployees(model, _SQLConStr);
        }
        private void UpdateToTable(EmployeesModel model, string _SQLConStr)
        {
            EMPBL.UpdateIntoEmployees(model, _SQLConStr);
        }

        private EmployeesModel  PrepareDataToSave()
        {
            EmployeesModel model = new EmployeesModel();
                      
            model.EmpCode = txtEmpCode.Text;
            model.ClientCode = txtClientCode.Text;
            model.Title = cmbTitle.SelectedValue.ToString(); ;
            model.Name= InpFirstName.Text;
            model.MiddleName = InpMiddleName.Text;
            model.LastName = InpLastName.Text;
            model.JoiningAppliedFrom = JoiningAppliedFrom.Value.ToString();
            if (optMale.Checked == true)
                model.Gender = ('M').ToString();
            else
                model.Gender = ('F').ToString();

            model.DOB = InpDobDate.Value.ToString(); ;
            model.DOJ = InpJoiningDate.Value.ToString();
            model.DOL = InpLeavingDate.Value.ToString();
            model.DOLStatus = InpLeavingDate.Checked;
            model.DOR = InpResignDate.Value.ToString();
            model.DORStatus = InpResignDate.Checked;
            model.PayGroupId = (cmbCompany.SelectedValue == null ? string.Empty : cmbCompany.SelectedValue).ToString();
            model.LeaveGroupId = (cmbLeaveGroup.SelectedValue == null ? string.Empty : cmbLeaveGroup.SelectedValue).ToString();
            model.DepartmentID = (cmbDepartment.SelectedValue == null ? string.Empty : cmbDepartment.SelectedValue).ToString();  
            model.CostCentreId = (cmbCostCentre.SelectedValue == null ? string.Empty : cmbCostCentre.SelectedValue).ToString();
            model.GradeId = (cmbGrade.SelectedValue == null ? string.Empty : cmbGrade.SelectedValue).ToString();
            model.DivisionId = (cmbDivision.SelectedValue == null ? string.Empty : cmbDivision.SelectedValue).ToString();
            model.DesignationId = (cmbDesignation.SelectedValue == null ? string.Empty : cmbDesignation.SelectedValue).ToString();   
            model.CategoryId = (cmbCategory.SelectedValue == null ? string.Empty : cmbCategory.SelectedValue).ToString();  

            model.LocationId = (cmbLocation.SelectedValue == null ? string.Empty : cmbLocation.SelectedValue).ToString(); 
            model.PTLocationId = (cmbPTLocation.SelectedValue == null ? string.Empty : cmbPTLocation.SelectedValue).ToString(); 
            model.TDSLocationId = (cmbTDSLocation.SelectedValue == null ? string.Empty : cmbTDSLocation.SelectedValue).ToString(); 

            model.State = (cmbPersonState.SelectedValue == null ? string.Empty : cmbPersonState.SelectedValue).ToString();

            model.PayModeId = (cmbPayMode.SelectedValue == null ? string.Empty : cmbPayMode.SelectedValue).ToString(); 
            model.Bank = (cmbBankName.SelectedValue == null ? string.Empty : cmbBankName.SelectedValue).ToString();
            model.ACNo = txtAccNo.Text;
            model.IFSCCode = txtIFSCCode.Text;
            model.PFNo = txtPFNo.Text;
            model.UANNo = txtUANNo.Text;
            model.AadhaarNo = txtAadhaar.Text;
            model.ESINo = txtESINo.Text;
            model.FatherName = txtFatherName.Text;
            model.CompanyAddress1 = txtCompAddr1.Text;
            model.CompanyAddress2 = txtCompAddr2.Text;
            model.CompanyCity = txtCompCity.Text;
            model.CompanyState = txtCompState.Text;
            model.OfficialEmailId = txtOfficialEmailId.Text;
            model.MaritalStatusId = (cmbMaritalStatus.SelectedValue == null ? string.Empty : cmbMaritalStatus.SelectedValue).ToString();
            model.NoOfChildren = Convert.ToInt32(txtNoOfChildren.Text == string.Empty ? "0" :  txtNoOfChildren.Text);
            model.ReimbursementPayModeId = (cmbReimPayMode.SelectedValue == null ? string.Empty : cmbReimPayMode.SelectedValue).ToString();  
            model.ReimbursementBank = (cmbReimBankName.SelectedValue == null ? string.Empty : cmbReimBankName.SelectedValue).ToString(); 
            model.ReimbursementAcNo = txtReimAccNo.Text;
            model.PreCompanyPFNo = txtPrevCompPF.Text;
            model.PreCompanyUANNo = txtPrevCompUAN.Text;
        

            if (optConfirmedYES.Checked == true)
                model.NewJoineePensionEligibility = true;
            else
                model.NewJoineePensionEligibility = false;
            model.ProcessStatusId = (cmbProcessStatus.SelectedValue == null ? "" : cmbProcessStatus.SelectedValue).ToString(); 
            model.ActiveStatusId = (cmbActiveStatus.SelectedValue == null ? "" : cmbActiveStatus.SelectedValue).ToString(); 
            model.IncEffectiveFrom = IncEffectiveFrom.Value.ToString(); 
            model.IncAppliedFrom = IncAppliedFrom.Value.ToString(); 
            model.Col1 = txtCol1.Text;
            model.Col2 = txtCol2.Text;
            model.Col3 = txtCol3.Text;
            model.Col4 = txtCol4.Text;
            model.Col5 = txtCol5.Text;
            model.Col6 = txtCol6.Text;
            model.Col7 = txtCol7.Text;
            model.Col8 = txtCol8.Text;
            model.Col9 = txtCol9.Text;
            model.Col10 = txtCol10.Text;
            model.CreatedOn = DateTime.Now.ToString();
            model.CreatedBy = Program.username;
            model.PANNo = txtPANNo.Text;
            model.LevelGroupId = (cmbLevelGroup.SelectedValue == null ? "" : cmbLevelGroup.SelectedValue).ToString();
            model.ReimbursementIFSCCode = txtReimIFSCCode.Text;
            model.IsESIApplicable = chkESIApplicable.Checked;
            model.IsPFApplicable = chkPFApplicable.Checked;
            
            model.IsPensionApplicable = chkPensionpplicable.Checked;

            return model;
        }

        


        private void ValidateEntries()
        {


            string msgstring = string.Empty;

            EmployeesModel MainModel = new EmployeesModel();
                if (string.IsNullOrEmpty(txtEmpCode.Text.Trim()) == true)
                {
                msgstring+=("Please enter the Emp Code.\r\n");
                }
                else
                {
                    EmployeeValidationModel m1 = EmployeeValidation("EmpCode", txtEmpCode.Text, RecordId, _SQLConStr);
                    if (m1!=null &&     m1.EmpCode != String.Empty && _FS == FormState.AddMode)
                    {
                    msgstring += ("Employee Code is already exist \r\n");
                    }
                    else
                    {
                        
                    }

                }

                if (string.IsNullOrEmpty(txtClientCode.Text.Trim()) == true)
                msgstring += ("Please enter the client code.\r\n");

                if (string.IsNullOrEmpty(InpFirstName.Text.Trim()) == true)
                msgstring += ("Please enter the first Name.\r\n");

             if(cmbPayMode.SelectedText.ToUpper()=="BK")
            {
                if (cmbBankName.SelectedIndex == -1)
                    msgstring += ("Please select Bank Name \r\n");
                if (string.IsNullOrEmpty(txtAccNo.Text.Trim()) == true)
                    msgstring += ("Please enter the A/c Number.\r\n");
                if (string.IsNullOrEmpty(txtIFSCCode.Text.Trim()) == true)
                    msgstring += ("Please enter the IFSC code.\r\n");

            }

            if (string.IsNullOrEmpty(txtAccNo.Text.Trim()) != true)
                        if (!CheckIsNumeric(txtAccNo.Text))
                        {
                              msgstring += ("A/c No is not valid - Please enter numeric values .\r\n");
                        }
                        EmployeeValidationModel m = EmployeeValidation("ACNo", txtAccNo.Text, RecordId, _SQLConStr);
                        if (m != null && m.ACNo != String.Empty)
                        {
                           msgstring += ("A/c number is already exist .\r\n");
                        }
                        else
                        {

                        }
                
      


            if (string.IsNullOrEmpty(txtPFNo.Text.Trim()) != true)
            {
              
                //if (!CheckIsNumeric(txtPFNo.Text))
                //{
                //    msgstring += ("PF Number is not valid - Please enter Numeric Values.\r\n");
                //}
                 m = EmployeeValidation("PFNo", txtPFNo.Text, RecordId, _SQLConStr);
                if (m != null && m.PFNo != String.Empty)
                {
                    msgstring += ("PF Number is already exist \r\n");
                }
                else
                {

                }
            }

            if (string.IsNullOrEmpty(txtUANNo.Text.Trim()) != true)
            {
             
                m = EmployeeValidation("UANNo", txtUANNo.Text, RecordId, _SQLConStr);
                if (m != null && m.UANNo != String.Empty)
                {
                    msgstring += ("UAN Number is already exist \r\n");
                }
                else
                {

                }



            }

            if (string.IsNullOrEmpty(txtPANNo.Text.Trim()) != true)
            {
             
                m = EmployeeValidation("PANNo", txtPANNo.Text, RecordId, _SQLConStr);
                if (m != null && m.PANNo != String.Empty)
                {
                    msgstring += ("PAN Number is already exist \r\n");
                }
                else
                {

                }

            }


            if (string.IsNullOrEmpty(txtESINo.Text.Trim()) == true)
            {
               
            }
            else
            {
                EmployeeValidationModel m2 = EmployeeValidation("ESINo", txtESINo.Text, RecordId, _SQLConStr);
                if (m2 != null && m2.PANNo != String.Empty)
                {
                    msgstring += (" ESI Number is already Exist\r\n");
                }
                else
                {

                }
            }
            
            if (string.IsNullOrEmpty(txtAadhaar.Text.Trim()) != true)
            {
                m = EmployeeValidation("AadhaarNo", txtAadhaar.Text, RecordId, _SQLConStr);
                if (m != null && m.PANNo != String.Empty)
                {
                    msgstring += ("Aadhaar Number is already Exist \r\n");
                }
                else
                {

                }
            }
            
               

            if (!string.IsNullOrWhiteSpace(txtOfficialEmailId.Text))
                {
                    Regex reg = new Regex(@"\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*");
                    if (!reg.IsMatch(txtOfficialEmailId.Text))
                    {
                    msgstring += ("EmailId Not Valid\r\n");
                }
                }

                if(!DateValidationJoin())
                {
                msgstring += ("Minimum age limit should be greater than 18 years: Please Check DOB (or) DOJ \r\n");
            }
                
               if (InpLeavingDate.Checked==true) {
                  if(!DateValidationLeaveandResign())
                    {
                    msgstring += ("Please check Leaving Date\r\n");
                }
               }

                    if (cmbActiveStatus.SelectedIndex == -1)
                msgstring += ("Please select Active\r\n");

            if (cmbTitle.SelectedIndex == -1)
                msgstring += ("Please select Title\r\n");

            if (cmbPayMode.SelectedIndex == -1)
                msgstring += ("Please select Paymode\r\n");

            if (cmbPersonState.SelectedIndex == -1)
                msgstring += ("Please select State\r\n");

            if (cmbCompany.SelectedIndex == -1)
                msgstring += ("Please select PayGroup\r\n");

            if (cmbLeaveGroup.SelectedIndex == -1)
                msgstring += ("Please select LeaveGroup\r\n");
            
            if (cmbLocation.SelectedIndex == -1)
                msgstring += ("Please select Location\r\n");

            if (cmbPTLocation.SelectedIndex == -1)
                msgstring += ("Please select PT Location\r\n");

            if (cmbTDSLocation.SelectedIndex == -1)
                msgstring += ("Please select TDS Location\r\n");

            if (optMale.Checked || optFemale.Checked)
            {
            }
            else
            {
                msgstring += ("Please Check the Gender\r\n");
            }
              
            
                 if(!PanNoValidation())
                { msgstring += ("Please enter valid PAN number\r\n"); }


            

            if(msgstring.Length>0)
            {
                button1.Visible = true;

                buttonToolTip.ToolTipTitle = "Err List";
                buttonToolTip.UseFading = true;
                buttonToolTip.UseAnimation = true;
                //buttonToolTip.IsBalloon = true;
                buttonToolTip.SetToolTip(button1, msgstring);
                throw new ApplicationException(msgstring);
            }

            
        }
        private bool DateValidationJoin()
        {
            DateTime BirthDate = DateTime.Parse(InpDobDate.Text);
            DateTime JoiningDate = DateTime.Parse(InpJoiningDate.Text);
            int Age = JoiningDate.Year - BirthDate.Year;
            if (Age < 18)
            {
               // MessageBox.Show("Invalid Birth Day");
                return false;
            }
            return true;

        }

        public bool CheckIsNumeric(string value)
        {

            string Str = value;
            double Num;
            bool isNum = double.TryParse(Str, out Num);

            if (string.IsNullOrEmpty(Str))
            {
                return true;
            }
            if (isNum)
            {
                return true;
            }
            else
                return false;

        }

        private bool DateValidationLeaveandResign()
        {
            DateTime Date = DateTime.Parse(InpJoiningDate.Text);
            DateTime leavingDate = DateTime.Parse(InpLeavingDate.Text);
            int Age = leavingDate.Year - Date.Year;           
            

            if(Date.Date==leavingDate.Date)
            {
                return false;

            }
            
            if (Age < 0 ||Age==0 )
            {
                int month=leavingDate.Month - Date.Month;

                if(month<0||month==0)
                {
                    // int  
                    int day = leavingDate.Day - Date.Day;
                    if(day<0)
                    {
                        return false;
                    }
                    else
                    {


                    }
                }else

                {
                    return true;
                }
            }
            return true;

        }

        private void ClearFields()
        {
            try
            {
                //person start
                txtEmpCode.Text = string.Empty;
                txtClientCode.Text = string.Empty;
                cmbActiveStatus.SelectedIndex = -1;
                cmbTitle.SelectedIndex = -1;
                InpFirstName.Text = string.Empty;
                InpMiddleName.Text = string.Empty;
                InpLastName.Text = string.Empty;
                InpDobDate.Value = DateTime.Now;
                InpJoiningDate.Value = DateTime.Now;
                JoiningAppliedFrom.Checked = false;
                optMale.Checked = false;
                optFemale.Checked = false;
                InpLeavingDate.Value = DateTime.Now;
                InpLeavingDate.Checked = false;
                InpResignDate.Value = DateTime.Now;
                InpResignDate.Checked = false;
                cmbPayMode.SelectedIndex = -1;
                cmbBankName.Text = string.Empty;
                txtAccNo.Text = string.Empty;
                txtIFSCCode.Text = string.Empty;
                txtPFNo.Text = string.Empty;
                txtESINo.Text = string.Empty;
                txtUANNo.Text = string.Empty;
                txtPANNo.Text = string.Empty;
                txtAadhaar.Text = string.Empty;
                cmbReimPayMode.SelectedIndex = -1;
                cmbReimBankName.SelectedIndex = -1;

                txtReimAccNo.Text = string.Empty;
                txtReimIFSCCode.Text = string.Empty;
                IncEffectiveFrom.Value = DateTime.Now;
                IncAppliedFrom.Value = DateTime.Now;
                txtFatherName.Text = string.Empty;
                txtOfficialEmailId.Text = string.Empty;
                cmbMaritalStatus.SelectedIndex = -1;
                txtNoOfChildren.Text = string.Empty;
                cmbProcessStatus.SelectedIndex = -1;
                txtReimIFSCCode.Text = string.Empty;
                //person end
                //official start
                cmbCompany.SelectedIndex = -1;
                cmbLeaveGroup.SelectedIndex = -1;
                cmbDepartment.SelectedIndex = -1;
                cmbDesignation.SelectedIndex = -1;
                cmbLevelGroup.SelectedIndex = -1;
                cmbGrade.SelectedIndex = -1;
                cmbCategory.SelectedIndex = -1;
                cmbDivision.SelectedIndex = -1;
                cmbCostCentre.SelectedIndex = -1;
                cmbPersonState.SelectedIndex = -1;
                cmbLocation.SelectedIndex = -1;
                cmbPTLocation.SelectedIndex = -1;
                cmbTDSLocation.SelectedIndex = -1;
                txtCompAddr1.Text = string.Empty;
                txtCompAddr2.Text = string.Empty;
                txtCompCity.Text = string.Empty;
                txtCompState.Text = string.Empty;
                txtPrevCompPF.Text = string.Empty;
                txtPrevCompUAN.Text = string.Empty;
                optConfirmedYES.Checked = false;
                optConfirmedNO.Checked = false;
                //offical end
                //common start
                txtCol1.Text = string.Empty;
                txtCol2.Text = string.Empty;
                txtCol3.Text = string.Empty;
                txtCol4.Text = string.Empty;
                txtCol5.Text = string.Empty;
                txtCol6.Text = string.Empty;
                txtCol7.Text = string.Empty;
                txtCol8.Text = string.Empty;
                txtCol9.Text = string.Empty;
                txtCol10.Text = string.Empty;

                chkPFApplicable.CheckState = 0;
                chkESIApplicable.CheckState = 0;
                chkPensionpplicable.CheckState = 0;
                
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message);

            }

        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you want to save the record?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    button1.Visible = false;
                    SaveChanges();
                    MessageBox.Show("Successfully!! saved the Employee Detail.");
                    EnableDisableControls(FormState.None);
                    ClearFields();
                }
                else
                {

                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            if(txtEmpCode.Text.Length==0)
            {
                MessageBox.Show("Please select record to edit");
                return;
            }
            EnableDisableControls(FormState.EditMode);
            txtEmpCode.Focus();

        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Do you want to cancel the Changes?", "Cancel message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //ClearControls();
                EnableDisableControls(FormState.None);
            }
            else
            {

            }
           
        }

        private void txtEmpCode_Leave(object sender, EventArgs e)
        {

        }

        private void ChkReleave_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void InpResignDate_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void txtNoOfChildren_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)||(e.KeyChar==(char)Keys.Delete)))
                e.Handled = true;
        }

        public void LoadData(string parameter)
        {
            List<EmployeesModel> _EMPMODL_ = getEmployeesList(parameter,_SQLConStr);
            grdListOfValues.DataSource = _EMPMODL_;
 
            for(int i=0;i<grdListOfValues.Columns.Count;i++)
            {
                grdListOfValues.Columns[i].Visible = false;
            }
            grdListOfValues.Columns["EmpCode"].Visible = true;
            grdListOfValues.Columns["ClientCode"].Visible = true;
            grdListOfValues.Columns["Name"].Visible = true;
            grdListOfValues.Columns["DepartmentName"].Visible = true;


            grdListOfValues.Update();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData("");
            }
            catch (Exception Err)
            {
                MessageBox.Show(Err.Message);
            }
        }
        private List<EmployeesModel> getEmployeesList(string parameter, string pSQLConString)
        {
            return EMPBL.getEmployeesList(parameter,pSQLConString);
        }
        public void displayall()
        {
            for (int i = 0; i < grdListOfValues.Rows.Count; i++)
            {
                grdListOfValues.Rows[i].Visible = true;
            }
            grdListOfValues.Update();
        }



        private void btnMasterSearch_Click(object sender, EventArgs e)
        {
            
                try
                {

                LoadData(txtDescription.Text);
                    //if (grdListOfValues.Rows.Count > 0)
                    //{
                    //    CurrencyManager currencyManager1 = (CurrencyManager)BindingContext[grdListOfValues.DataSource];
                    //    grdListOfValues.Update();
                    //    displayall();
                    //    if (txtDescription.Text.Length > 0)
                    //    {
                    //        for (int i = 0; i < grdListOfValues.Rows.Count; i++)
                    //        {
                    //            if (grdListOfValues.Rows[i].Cells["Name"].Value.ToString().ToUpper().Contains(txtDescription.Text.ToUpper()) || grdListOfValues.Rows[i].Cells["EmpCode"].Value.ToString().ToUpper().Contains(txtDescription.Text.ToUpper()))
                    //            {
                    //                grdListOfValues.Rows[i].Visible = true;
                    //            }
                    //            else
                    //            {
                    //                currencyManager1.SuspendBinding();
                    //                grdListOfValues.Rows[i].Visible = false;
                    //                currencyManager1.ResumeBinding();

                    //            }
                    //        }
                    //        var Count = grdListOfValues.Rows.GetRowCount(DataGridViewElementStates.Visible);
                    //        if (Count == 0)
                    //        {
                    //            displayall();
                    //            MessageBox.Show("No Records Found!");
                    //        }
                    //    }
                    //    else
                    //    {
                    //        displayall();
                    //    }
                    //    txtDescription.Text = string.Empty;
                    //}
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            
        }

        private void grdListOfValues_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            BindData(Convert.ToInt32(grdListOfValues.CurrentRow.Cells[0].Value), _SQLConStr);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void TxtBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Delete)))
                e.Handled = true;
        }

        private void grdListOfValues_BindingContextChanged(object sender, EventArgs e)
        {




        }

        private void grdListOfValues_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (grdListOfValues.Columns.Contains("DOB"))
            {
                grdListOfValues.Columns["DOB"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grdListOfValues.Columns["DOJ"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grdListOfValues.Columns["JoiningAppliedFrom"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grdListOfValues.Columns["DOL"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grdListOfValues.Columns["DOR"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void tabPersonal_KeyDown(object sender, KeyEventArgs e)
        {
          
        }

        private void txtIFSCCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            IFSCCodeValidation(e);
        }

        private void txtPFNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            PFNOValidation(e);
        }
        private void IFSCCodeValidation(KeyPressEventArgs e) {
            if (Char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == '\b')
            {

                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        private void PFNOValidation(KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == '\b'||e.KeyChar == '/')
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void frmEmployeesFrom_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(14)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {

            KeyEventArgs e = new KeyEventArgs(keyData);
            if (e.KeyCode == Keys.F1)
            {
            }
            else if (e.KeyCode == Keys.F2)
            {
                if (cmdAdd.Enabled == true)
                    cmdAdd.PerformClick();
            }
            else if (e.KeyCode == Keys.F3)
            {
                if (cmdEdit.Enabled == true)
                    cmdEdit.PerformClick();

            }
            else if (e.KeyCode == Keys.F5)
            {
                if (cmdSave.Enabled == true)
                    cmdSave.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cmdCancel.PerformClick();
            }
            //else if(e.KeyCode==Keys.F4)
            //{
            //    //this.Close();

            //    //Environment.Exit(-1);

            //    cmdClose.PerformClick();
            //}

            return base.ProcessCmdKey(ref msg, keyData);

        }

        private void grdListOfValues_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(grdListOfValues.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EnableDisableControls(FormState.None);
            ClearFields();
        }
    }
}
