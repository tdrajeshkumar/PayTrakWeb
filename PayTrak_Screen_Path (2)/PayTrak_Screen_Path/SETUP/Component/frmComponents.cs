using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GeneralAssembly;
using System.Data.SqlClient;
using Newtonsoft.Json;
using PayTrak.BusinessLogic;
using PayTrak.Repository;
using System.Globalization;
using System.Collections;
using System.Reflection;
using Validatingdata;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using MetroFramework.Forms;
namespace PayTrak
{
    public partial class frmComponents :MetroForm
    {
        public enum FormState
        {
            None = 0,
            AddMode = 1,
            EditMode = 2
        };
        public int RecordId = 0;
        public FormState _FS = FormState.None;
        string _SQLConStr = string.Empty;
        CommonBusinessLogic Commons = new CommonBusinessLogic();
        FormulaComponent FC = new FormulaComponent();
        Formulamodle FM = new Formulamodle();
        List<Formulamodle> listformula = new List<Formulamodle>();
        public frmComponents()
        {
            InitializeComponent();
            try
            {
                EnableDisableControls(FormState.None);
                //_SQLConStr = Commons.GetConnectionString();
                _SQLConStr = Program.connstring;
                Commons.BindDropDownList(cmbDataType, "Name", "Id", "Id,Name", "DataTypeMaster", _SQLConStr);
                Commons.BindDropDownList(cmbCalculationType, "Name", "Id", "Id,Name", "CalculationTypeMaster", _SQLConStr);
                Commons.BindDropDownList(cmbComponentType, "Name", "Id", "Id,Name", "ComponentTypeMaster", _SQLConStr);
                cmbComponentType.SelectedIndex = -1;
                cmbDataType.SelectedIndex = -1;
                cmbCalculationType.SelectedIndex = -1;
                cmbRoundOff.SelectedIndex = -1;
                cmdFormula.Enabled = false;
                LoadPayGroup();

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void LoadPayGroup()
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            PayGroupList PGL = CMBL.PayGroupDetail(_SQLConStr);
            DataTable dtPayGroup = new DataTable();
            DataColumn colId = new DataColumn();
            DataColumn chkbox = new DataColumn();
            chkbox.ColumnName = "Select";
            chkbox.Caption = "Select";
            chkbox.DataType = typeof(Boolean);
            dtPayGroup.Columns.Add(chkbox);
            colId.ColumnName = "Id";
            colId.Caption = "Id";
            colId.DataType = typeof(int);
            dtPayGroup.Columns.Add(colId);
            DataColumn col1 = new DataColumn();
            col1.ColumnName = "Name";
            col1.Caption = "Name";
            col1.DataType = typeof(string);
            dtPayGroup.Columns.Add(col1);
            col1.ReadOnly = true;
            GvPayGroup.DataSource = dtPayGroup;
            GvPayGroup.Columns["Id"].Visible = false;
            chkbox.SetOrdinal(0);
            GvPayGroup.Update();
            foreach (var DTview in PGL.PayGroupDetails)
            {
                DataRow dr = dtPayGroup.NewRow();
                dr["Id"] = DTview.Id;
                dr["Name"] = DTview.Name;
                dtPayGroup.Rows.Add(dr);
            }
            GvPayGroup.DataSource = dtPayGroup;
            GvPayGroup.Update();
            GvPayGroup.Columns["Id"].Visible = false;
            GvPayGroup.Columns["Name"].Width = 200;
            GvPayGroup.Columns["Name"].ReadOnly = true;
            GvPayGroup.Columns["Select"].Width = 50;


        }
        public void EnableDisableControls(FormState _pFS)
        {
             ShortName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            Description.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdDescriptionSearch.Enabled = (_pFS == FormState.None);
            gltextBox.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkProrata.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkArrears.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            //cmbComponentType.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            //cmbDataType.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            //cmbCalculationType.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmbRoundOff.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            ListValues.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            SequenceOrder.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            txtRoundOff.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkShowInPayslip.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkAffectedByUnPaid.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkAffectedByHalfPaid.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkAffectedByQtrPaid.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkTakenForEncashment.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkShowInPayRegister.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkAbstractOrCTC.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkESI.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkCarryForward.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdAdd.Enabled = (_pFS == FormState.None);
            cmdEdit.Enabled = (_pFS == FormState.None);
            cmdSave.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdClose.Enabled = (_pFS == FormState.None);
            chkImport.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdFormula.Enabled = false;
            //  GvPayGroup.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            formulabtn.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkIsFormulaMultiPayGroup.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode); 
            if (Program.Rolename.ToUpper() == ("Processor").ToUpper())
            {
                cmdAdd.Enabled = false;
                cmdEdit.Enabled = false;
            }
            _FS = _pFS;
        }

        private void cmdFormula_Click(object sender, EventArgs e)
        {
            
            frmDefineFomula frm = new frmDefineFomula();
            frm.ComponentName = ShortName.Text;
            frm.txtFormula.Text = txtformulla.Text.ToString(); ;
            frm.BringToFront();
            frm.ShowDialog();
            
            FC = frm.returnFc;
            txtformulla.Text = frm.txtFormula.Text.ToString();
        }


       
        private void cmdDescriptionSearch_Click(object sender, EventArgs e)
        {
            // Due to Comment Based on New Search By fro the reason is(ComponentTypeId,CalculationTypeId) By Saanthaakumar Dated on (27/04/2018)

            //try
            //{

            //    ComponenetMasterList model = SearchByName(txtSearch.Text, _SQLConStr);
            //    List<ComponentModel> _SD_ = model.ComponentDetail;


            //    if (model.ComponentDetail.Count == 1)
            //    {
            //        foreach (var DTview in _SD_)
            //        {
            //            PayGroupLoadEdit(DTview.Id, _SQLConStr);
            //            RecordId = DTview.Id;
            //            ShortName.Text = DTview.ShortName;
            //            Description.Text = DTview.Name;
            //            gltextBox.Text = DTview.GLCode;
            //            if (DTview.ProRata == true)
            //                chkProrata.Checked = true;
            //            else
            //                chkProrata.Checked = false;
            //            if (DTview.Arrears == true)
            //                chkArrears.Checked = true;
            //            else
            //                chkArrears.Checked = false;
            //            if (DTview.ComponentTypeId == "1")
            //                cmbComponentType.SelectedIndex = 0;
            //            else if (DTview.ComponentTypeId == "2")
            //                cmbComponentType.SelectedIndex = 1;
            //            else
            //                cmbComponentType.SelectedIndex = 2;
            //            if (DTview.DataTypeId == "1")
            //                cmbDataType.SelectedIndex = 0;
            //            else if (DTview.DataTypeId == "2")
            //                cmbDataType.SelectedIndex = 1;
            //            else
            //                cmbDataType.SelectedIndex = 2;
            //            if (DTview.CalculationTypeId == "1")
            //                cmbCalculationType.SelectedIndex = 0;
            //            else if (DTview.CalculationTypeId == "2")
            //                cmbCalculationType.SelectedIndex = 1;
            //            else
            //                cmbCalculationType.SelectedIndex = 2;
            //            ListValues.Text = DTview.ListValues;
            //            SequenceOrder.Text = DTview.SequenceOrder;
            //            if (model.ShowInPayReg == true)
            //                chkShowInPayRegister.Checked = true;
            //            else
            //                chkShowInPayRegister.Checked = false;
            //            if (DTview.Abstract_CTC == true)
            //                chkAbstractOrCTC.Checked = true;
            //            else
            //                chkAbstractOrCTC.Checked = false;
            //            if (DTview.ESI == true)
            //                chkESI.Checked = true;
            //            else
            //                chkESI.Checked = false;
            //            if (DTview.RoundOffTo == "LO")
            //                cmbRoundOff.SelectedIndex = 0;
            //            else if (DTview.RoundOffTo == "HI")
            //                cmbRoundOff.SelectedIndex = 1;
            //            else if (DTview.RoundOffTo == "NE")
            //                cmbRoundOff.SelectedIndex = 2;
            //            else
            //                cmbRoundOff.SelectedIndex = 3;
            //            txtRoundOff.Text = DTview.RoundOffValue.ToString();
            //            if (DTview.ShowInPaySlip == true)
            //                chkShowInPayslip.Checked = true;
            //            else
            //                chkShowInPayslip.Checked = false;
            //            if (DTview.AffectedByUnpaid == true)
            //                chkAffectedByUnPaid.Checked = true;
            //            else
            //                chkAffectedByUnPaid.Checked = false;
            //            if (DTview.AffectedByHalfPaid == true)
            //                chkAffectedByHalfPaid.Checked = true;
            //            else
            //                chkAffectedByHalfPaid.Checked = false;
            //            if (DTview.AffectedByQtrPaid == true)
            //                chkAffectedByQtrPaid.Checked = true;
            //            else
            //                chkAffectedByQtrPaid.Checked = false;
            //            if (DTview.CarryForward == true)
            //                chkCarryForward.Checked = true;
            //            else
            //                chkCarryForward.Checked = false;
            //            if (DTview.TakenForEncash == true)
            //                chkTakenForEncashment.Checked = true;
            //            else
            //                chkTakenForEncashment.Checked = false;
            //            EnableDisableControls(FormState.None);


            //        }
            //    }
            //    else
            //    {
            //        frmPopUpSearch frmpop = new frmPopUpSearch();
            //        DataTable dt = frmpop.dtSearch;
            //        foreach (var DTview in _SD_)
            //        {
            //            DataRow dr = dt.NewRow();
            //            dr["Id"] = DTview.Id;
            //            dr["Name"] = DTview.Name;
            //            dt.Rows.Add(dr);
            //        }
            //        frmpop.SearchGrid.DataSource = dt;
            //        frmpop.SearchGrid.Update();
            //        frmpop.SearchGrid.Columns["Id"].Visible = false;
            //        frmpop.ShowDialog();
            //        int id = frmpop.Id;

            //        foreach (var DTview in _SD_.Where(m => m.Id == id))
            //        {

            //            PayGroupLoadEdit(DTview.Id, _SQLConStr);
            //            RecordId = DTview.Id;
            //            ShortName.Text = DTview.ShortName;
            //            Description.Text = DTview.Name;
            //            gltextBox.Text = DTview.GLCode;
            //            if (DTview.ProRata == true)
            //                chkProrata.Checked = true;
            //            else
            //                chkProrata.Checked = false;
            //            if (DTview.Arrears == true)
            //                chkArrears.Checked = true;
            //            else
            //                chkArrears.Checked = false;
            //            if (DTview.ComponentTypeId == "1")
            //                cmbComponentType.SelectedIndex = 0;
            //            else if (DTview.ComponentTypeId == "2")
            //                cmbComponentType.SelectedIndex = 1;
            //            else
            //                cmbComponentType.SelectedIndex = 2;
            //            if (DTview.DataTypeId == "1")
            //                cmbDataType.SelectedIndex = 0;
            //            else if (DTview.DataTypeId == "2")
            //                cmbDataType.SelectedIndex = 1;
            //            else
            //                cmbDataType.SelectedIndex = 2;
            //            if (DTview.CalculationTypeId == "1")
            //                cmbCalculationType.SelectedIndex = 0;
            //            else if (DTview.CalculationTypeId == "2")
            //                cmbCalculationType.SelectedIndex = 1;
            //            else
            //                cmbCalculationType.SelectedIndex = 2;
            //            ListValues.Text = DTview.ListValues;
            //            SequenceOrder.Text = DTview.SequenceOrder;
            //            if (model.ShowInPayReg == true)
            //                chkShowInPayRegister.Checked = true;
            //            else
            //                chkShowInPayRegister.Checked = false;
            //            if (DTview.Abstract_CTC == true)
            //                chkAbstractOrCTC.Checked = true;
            //            else
            //                chkAbstractOrCTC.Checked = false;
            //            if (DTview.ESI == true)
            //                chkESI.Checked = true;
            //            else
            //                chkESI.Checked = false;
            //            if (DTview.RoundOffTo == "LO")
            //                cmbRoundOff.SelectedIndex = 0;
            //            else if (DTview.RoundOffTo == "HI")
            //                cmbRoundOff.SelectedIndex = 1;
            //            else if (DTview.RoundOffTo == "NE")
            //                cmbRoundOff.SelectedIndex = 2;
            //            else
            //                cmbRoundOff.SelectedIndex = 3;
            //            txtRoundOff.Text = DTview.RoundOffValue.ToString();
            //            if (DTview.ShowInPaySlip == true)
            //                chkShowInPayslip.Checked = true;
            //            else
            //                chkShowInPayslip.Checked = false;
            //            if (DTview.AffectedByUnpaid == true)
            //                chkAffectedByUnPaid.Checked = true;
            //            else
            //                chkAffectedByUnPaid.Checked = false;
            //            if (DTview.AffectedByHalfPaid == true)
            //                chkAffectedByHalfPaid.Checked = true;
            //            else
            //                chkAffectedByHalfPaid.Checked = false;
            //            if (DTview.AffectedByQtrPaid == true)
            //                chkAffectedByQtrPaid.Checked = true;
            //            else
            //                chkAffectedByQtrPaid.Checked = false;
            //            if (DTview.CarryForward == true)
            //                chkCarryForward.Checked = true;
            //            else
            //                chkCarryForward.Checked = false;
            //            if (DTview.TakenForEncash == true)
            //                chkTakenForEncashment.Checked = true;
            //            else
            //                chkTakenForEncashment.Checked = false;
            //            EnableDisableControls(FormState.None);
            //        }
            //    }
            //} catch (Exception err)
            //{
            //    MessageBox.Show(err.Message);
            //}
        }

        private void PayGroupLoadEdit(int Id, string constring)
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            List<PayGroupDetails> PGD = CMBL.GetEditPayGroup(Id, constring);
            for (int i = 0; i < GvPayGroup.Rows.Count; i++)
            {
                GvPayGroup.Rows[i].Cells["Select"].Value = false;
            }
                if (PGD==null)
            { return; }
            for (int i = 0; i < GvPayGroup.Rows.Count; i++)
            {
                var val = Convert.ToInt32(GvPayGroup.Rows[i].Cells["Id"].Value);

                var GetValue = PGD.Where(x => x.PayGroupId == Convert.ToInt32(GvPayGroup.Rows[i].Cells["Id"].Value)).ToList();
                if (GetValue.Count > 0)
                {
                    GvPayGroup.Rows[i].Cells["Select"].Value = true;
                }
            }
        }


        private ComponenetMasterList SearchByName(string pDescription, string pSQLConString)
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            return CMBL.SearchByName(pDescription, pSQLConString);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            EnableDisableControls(FormState.AddMode);
            ShortName.ReadOnly = false;
            ShortName.Focus() ;
        }
        private void ClearFields()
        {
            ShortName.Text = string.Empty;
            Description.Text = string.Empty;
            gltextBox.Text = string.Empty;
            ListValues.Text = string.Empty;
            SequenceOrder.Text = string.Empty;
            txtRoundOff.Text = string.Empty;
            if (chkProrata.Checked)
                chkProrata.Checked = false;
            if (chkArrears.Checked)
                chkArrears.Checked = false;
            if (chkShowInPayslip.Checked)
                chkShowInPayslip.Checked = false;
            if (chkAffectedByUnPaid.Checked)
                chkAffectedByUnPaid.Checked = false;
            if (chkAffectedByHalfPaid.Checked)
                chkAffectedByHalfPaid.Checked = false;
            if (chkAffectedByQtrPaid.Checked)
                chkAffectedByQtrPaid.Checked = false;
            if (chkTakenForEncashment.Checked)
                chkTakenForEncashment.Checked = false;
            if (chkShowInPayRegister.Checked)
                chkShowInPayRegister.Checked = false;
            if (chkAbstractOrCTC.Checked)
                chkAbstractOrCTC.Checked = false;
            if (chkESI.Checked)
                chkESI.Checked = false;
            if (chkCarryForward.Checked)
                chkCarryForward.Checked = false;
            cmbComponentType.SelectedIndex = -1;
            cmbDataType.SelectedIndex = -1;
            cmbCalculationType.SelectedIndex = -1;
            cmbRoundOff.SelectedIndex = -1;
            if (chkImport.Checked)
                chkImport.Checked = false;
            for (int i = 0; i < GvPayGroup.Rows.Count; i++)
            {
                GvPayGroup.Rows[i].Cells["Select"].Value = false;
            }
            txtformulla.Text = "";
            grdListOfValues.DataSource = null;
            cmbCalculationType.Enabled = true;
            cmbComponentType.Enabled = true;
            cmbDataType.Enabled = true;
            GvPayGroup.Enabled = true;
            chkIsFormulaMultiPayGroup.Checked = false;

        }
        private void cmdEdit_Click(object sender, EventArgs e)
        {

            if (ShortName.Text.Length > 0)
            {
                EnableDisableControls(FormState.EditMode);
                ESIEnable();
                ShortName.Focus();
                cmbCalculationType.Enabled = true;
                cmbComponentType.Enabled = true;
                cmbDataType.Enabled = true;
                GvPayGroup.Enabled = true;
                ShortName.ReadOnly = true;
            }
            else
            {
                MessageBox.Show("Please select record to edit.");
            }
            
            //cmbCalculationType_SelectedIndexChanged(object sender, EventArgs e)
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

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show("Are you want to save the record?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    SaveChanges();
                    MessageBox.Show("Successfully!! saved the Component Master Type.");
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
        private void SaveChanges()
        {
            ValidateEntries();
            ComponentMasterModel model = PrepareDataToSave();
            if (_FS == FormState.AddMode)
            {
                EmployeeValidator _EV_ = new EmployeeValidator();
                if (!_EV_.CheckDuplicateValidation("ShortName", ShortName.Text, "1=1", "ComponentMaster", _SQLConStr))
                {
                    throw new ApplicationException("'" + ShortName.Text + "' Already Exist");
                }
                if (!_EV_.CheckDuplicateValidation("Name", Description.Text, "1=1", "ComponentMaster", _SQLConStr))
                {
                    throw new ApplicationException("'" + Description.Text + "' Already Exist");
                }
                //checkPaygroup();
                InsertIntoTable(model, listformula, _SQLConStr);
                SavePayGroupDetails(model);
                //AddColumnInEmpFixedSalaryMaster(model.ShortName, _SQLConStr);
            }
            else if (_FS == FormState.EditMode)
            {
               // checkPaygroup();
                UpdateToTable(model,listformula, _SQLConStr);
                SavePayGroupDetails(model);

            }
            if (cmbCalculationType.Text.ToUpper() == "FORMULA")
            {
                CommonBusinessLogic cbl = new CommonBusinessLogic();
                FC.ComponentId = model.Id;
                FC.ShortName = model.ShortName;
                FC.DateOFChange = DateTime.Now;
                string CountString = string.Format("Select Count(Id) From componentformula where ShortName='{0}' And FinancialYear='{1}'", FC.ShortName, FC.FinancialYear);

                if (cbl.ExecuteStringRetrunCount(CountString, _SQLConStr) == 0)
                {
                    if ( FC.Formula!=null && FC.Formula.Length > 0 && FC.Formula != "-")
                    {
                        InsertFormulaHistory(FC, _SQLConStr);
                    }
                }
                else
                {
                    UpdateFormulaHistory(FC, _SQLConStr);

                }
            }

        }
        private void InsertFormulaHistory(FormulaComponent model, string _SQLConStr)
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            model.Formula = txtformulla.Text;
            CMBL.InsertFormulaHistory(model, _SQLConStr);
        }
        private void UpdateFormulaHistory(FormulaComponent model,string _SQLConStr)
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            model.Formula = txtformulla.Text;
            CMBL.UpdateFormulaHistory(model, _SQLConStr);
        }


        public void checkPaygroup()
        {
            bool gridSelect = false;
            
            for(int i=0;i< GvPayGroup.Rows.Count;i++)
            {
                if(Convert.ToBoolean(GvPayGroup.Rows[i].Cells["Select"].Value==DBNull.Value? 0 : GvPayGroup.Rows[i].Cells["Select"].Value)==true)
                {
                    gridSelect = true;
                    break;
                }
            }
            if (!gridSelect)
            {
                throw new ApplicationException("Pls Select Pay Group");
            }


        }
        private void SavePayGroupDetails(ComponentMasterModel model)
        {
            string Deletestring = "";
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            List<PayGroupDetails> LPGD = new List<PayGroupDetails>();
            for (int i = 0; i < GvPayGroup.Rows.Count; i++)
            {

                if (Convert.ToBoolean(GvPayGroup.Rows[i].Cells["Select"].Value == DBNull.Value ? false : GvPayGroup.Rows[i].Cells["Select"].Value) == true)
                {
                    if (Deletestring.Length > 0)
                    {
                        Deletestring += ",";
                    }

                    LPGD.Add(new PayGroupDetails() { Id = 0, ComponentId = model.Id, PayGroupId = Convert.ToInt32(GvPayGroup.Rows[i].Cells["Id"].Value) });
                    Deletestring += Convert.ToInt32(GvPayGroup.Rows[i].Cells["Id"].Value).ToString();
                }
            }

            CMBL.InsertIntoPayGroupDetail(LPGD, Deletestring, _SQLConStr);
        }

        private void AddColumnInEmpFixedSalaryMaster(string ColumnName, string ConnectionString)
        {
            //string QruStr = "Alter table EmpFixedSalaryMaster add " + ColumnName + " numeric(18,3)";
            CommonBusinessLogic _CBL = new CommonBusinessLogic();
            //_CBL.ExcuteStringInSql(QruStr, ConnectionString);
            if(cmbCalculationType.Text.ToUpper()=="FIXED")
            {
                HybridDictionary parameter = new HybridDictionary();
                parameter.Add("@pTableName", "EmpFixedSalaryMaster");
                _CBL.ExecuteWithoutResultSPDic("AddFixedSalaryFields", parameter, ConnectionString);
                parameter.Clear();
                parameter.Add("@pTableName", "EmpFixedSalaryMasterDump");

                _CBL.ExecuteWithoutResultSPDic("AddFixedSalaryFieldsDump", parameter, ConnectionString);
                parameter.Clear();
            }
            if (cmbCalculationType.Text.ToUpper() == "VARIABLE" )
            {
                HybridDictionary parameter2 = new HybridDictionary();
                parameter2.Add("@pComponentTypeId", 1);
                _CBL.ExecuteWithoutResultSPDic("[AddVariableEarningFields]", parameter2, ConnectionString);
                _CBL.ExecuteWithoutResultSPDic("[AddVariableEarningFieldsDump]", parameter2, ConnectionString);
                parameter2.Clear();

                HybridDictionary parameter3 = new HybridDictionary();
                parameter3.Add("@pComponentTypeId", 2);
                _CBL.ExecuteWithoutResultSPDic("[AddVariableEarningFields]", parameter3, ConnectionString);
                _CBL.ExecuteWithoutResultSPDic("[AddVariableEarningFieldsDump]", parameter3, ConnectionString);

                HybridDictionary parameter4 = new HybridDictionary();
                parameter4.Add("@pComponentTypeId", 3);
                _CBL.ExecuteWithoutResultSPDic("[AddVariableEarningFields]", parameter4, ConnectionString);
                _CBL.ExecuteWithoutResultSPDic("[AddVariableEarningFieldsDump]", parameter4, ConnectionString);


            }

           

        }


        private void ValidateEntries()
        {
            if (string.IsNullOrEmpty(ShortName.Text.Trim()) == true)
            {
                throw new ApplicationException("Please enter the short name.");
            }
            else
            {
                string s = ShortName.Text;
                bool HasSpace = s.Contains(" ");
                if (HasSpace == true)
                {
                    throw new ApplicationException("Please remove the space Short Name");

                }

            }

            if (string.IsNullOrEmpty(Description.Text.Trim()) == true)
                throw new ApplicationException("Please enter the description.");

            if (string.IsNullOrEmpty(SequenceOrder.Text.Trim()) == true)
                throw new ApplicationException("Please enter the sequence order.");

            if (string.IsNullOrEmpty(txtRoundOff.Text.Trim()) == true)
                throw new ApplicationException("Please enter the round off value.");
            if (cmbComponentType.SelectedIndex == -1)
                throw new ApplicationException("Please select the component type.");

            if (cmbDataType.SelectedIndex == -1)
                throw new ApplicationException("Please select data type.");

            if (cmbCalculationType.SelectedIndex == -1)
                throw new ApplicationException("Please select calculation type.");

            if (cmbRoundOff.SelectedIndex == -1)
                throw new ApplicationException("Please select the rounded off.");
            if(chkESI.Enabled==true && chkESI.Checked==false)
            {
                throw new ApplicationException("Please check ESI");
            }

            if (chkShowInPayRegister.Checked || chkAbstractOrCTC.Checked)
            {
            }
            else
            {
              ///  throw new ApplicationException(" ");
            }
            if (Convert.ToInt32(cmbCalculationType.SelectedValue) != 3)
            {
                if(chkProrata.Enabled || chkArrears.Enabled)
                if (chkProrata.Checked || chkArrears.Checked)
                {
                }
                else
                {
                    throw new ApplicationException("Please Check the pro data & arrears.");
                }
            }
            if(cmbComponentType.Text.ToUpper()!="OTHERS" && cmbDataType.Text.ToUpper()!="BOOLEAN" && cmbDataType.Text.ToUpper() != "STRING")
            if (chkShowInPayslip.Checked || chkAffectedByUnPaid.Checked || chkAffectedByHalfPaid.Checked || chkAffectedByQtrPaid.Checked || chkTakenForEncashment.Checked)
            {
            }
            else
            {
                throw new ApplicationException("Please check the type of paid and payslip.");
            }




        }

        public void ESIEnable()
        {

            if(cmdAdd.Enabled==true && cmdAdd.Enabled==true)
            {
                return;
            }


            if (cmbCalculationType.SelectedIndex == 1 && cmdSave.Enabled == true)
            {
                cmdFormula.Enabled = true;
                formulabtn.Enabled = true;
                chkIsFormulaMultiPayGroup.Enabled = true;

            }
            else
            {
                cmdFormula.Enabled = false;
                formulabtn.Enabled = false;
                chkIsFormulaMultiPayGroup.Enabled = false;
            }
            if (cmdSave.Enabled)
            {
                if (cmbCalculationType.SelectedIndex == 2 || cmbCalculationType.SelectedIndex == 1)
                {
                    chkProrata.Checked = false;
                    chkProrata.Enabled = false;
                    chkArrears.Checked = false;
                    chkArrears.Enabled = false;
                }
                else
                {
                    if (cmdSave.Enabled)
                    {
                        chkProrata.Enabled = true;
                        chkArrears.Enabled = true;
                    }

                }
            }



            if (cmbCalculationType.Text.ToUpper()=="FIXED" && cmbComponentType.Text.ToUpper()=="EARNING")
            {
                chkESI.Enabled = true;

            }
            else
            {
                chkESI.Enabled = false;
                chkESI.Checked = false;
            }


            if (cmbCalculationType.Text.ToUpper() == "FIXED" && ("EARNING,DEDUCTION,OTHERS").Contains(cmbComponentType.Text.ToUpper()))
            {
                chkShowInPayslip.Enabled = true;
                chkAffectedByUnPaid.Enabled = true;
                chkAffectedByHalfPaid.Enabled = true;
                chkAffectedByQtrPaid.Enabled = true;
                chkTakenForEncashment.Enabled = true;

            }
            else
            {
                chkAffectedByUnPaid.Enabled = false;
                chkAffectedByHalfPaid.Enabled = false;
                chkAffectedByQtrPaid.Enabled = false;
                chkTakenForEncashment.Enabled = false;

            }

            if(cmbDataType.Text=="BOOLEAN" || cmbDataType.Text == "STRING")
            {
                chkProrata.Checked = false;
                chkProrata.Enabled = false;
                chkArrears.Checked = false;
                chkArrears.Enabled = false;



                chkShowInPayslip.Enabled = false;
                chkAffectedByUnPaid.Enabled = false;
                chkAffectedByHalfPaid.Enabled = false;
                chkAffectedByQtrPaid.Enabled = false;
                chkTakenForEncashment.Enabled = false;


                chkShowInPayslip.Checked = false;
                chkAffectedByUnPaid.Checked = false;
                chkAffectedByHalfPaid.Checked = false;
                chkAffectedByQtrPaid.Checked = false;
                chkTakenForEncashment.Checked = false;

            }






        }


        private ComponentMasterModel PrepareDataToSave()
        {
            ComponentMasterModel model = new ComponentMasterModel();
            model.Id = RecordId;
            model.ShortName = ShortName.Text;
            model.Name = Description.Text;
            model.SequenceOrder = SequenceOrder.Text;
            model.RoundOffValue = Convert.ToByte(txtRoundOff.Text);
            model.GLCode = gltextBox.Text;
            model.ListValues = ListValues.Text;
            model.Formula = txtformulla.Text;
            if (chkShowInPayRegister.Checked == true)
                model.ShowInPayReg = true;
            else
                model.ShowInPayReg = false;
            if (chkAbstractOrCTC.Checked == true)
                model.Abstract_CTC = true;
            else
                model.Abstract_CTC = false;
            if (chkESI.Checked == true)
                model.ESI = true;
            else
                model.ESI = false;
            if (chkProrata.Checked == true)
                model.ProRata = true;
            else
                model.ProRata = false;
            if (chkArrears.Checked == true)
                model.Arrears = true;
            else
                model.Arrears = false;
            if (chkCarryForward.Checked)
                model.CarryForward = true;
            else
                model.CarryForward = false;
            if (chkShowInPayslip.Checked)
                model.ShowInPaySlip = true;
            else
                model.ShowInPaySlip = false;
            if (chkAffectedByUnPaid.Checked)
                model.AffectedByUnpaid = true;
            else
                model.AffectedByUnpaid = false;
            if (chkAffectedByHalfPaid.Checked)
                model.AffectedByHalfPaid = true;
            else
                model.AffectedByHalfPaid = false;
            if (chkAffectedByQtrPaid.Checked)
                model.AffectedByQtrPaid = true;
            else
                model.AffectedByQtrPaid = false;
            if (chkTakenForEncashment.Checked)
                model.TakenForEncash = true;
            else
                model.TakenForEncash = false;
            if (cmbCalculationType.SelectedIndex == 0)
                model.CalculationTypeId = "1";
            else if (cmbCalculationType.SelectedIndex == 1) {
                model.CalculationTypeId = "2";
            }
            else
                model.CalculationTypeId = "3";
            if (cmbComponentType.SelectedIndex == 0)
                model.ComponentTypeId = "1";
            else if (cmbComponentType.SelectedIndex == 1)
                model.ComponentTypeId = "2";
            else
                model.ComponentTypeId = "3";
            if (cmbDataType.SelectedIndex == 0)
                model.DataTypeId = "1";
            else if (cmbDataType.SelectedIndex == 1)
                model.DataTypeId = "2";
            else
                model.DataTypeId = "3";
            if (cmbRoundOff.SelectedIndex == 0)
                model.RoundOffTo = "LO";
            else if (cmbRoundOff.SelectedIndex == 1)
                model.RoundOffTo = "HI";
            else if (cmbRoundOff.SelectedIndex == 2)
                model.RoundOffTo = "NE";
            else
                model.RoundOffTo = "NO";
            model.CreatedBy = "-";
            if (chkImport.Checked)
                model.chkImport = true;
            else
                model.chkImport = false;

            if (chkIsFormulaMultiPayGroup.Checked)
                model.chkIsFormulaMultiPayGroup = true;
            else
                model.chkIsFormulaMultiPayGroup = false;

            
            return model;
        }
        private void InsertIntoTable(ComponentMasterModel model,List<Formulamodle> listformula, string _SQLConStr)
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            CMBL.InsertIntoComponentMaster(model, listformula, _SQLConStr);
        }

        private void UpdateToTable(ComponentMasterModel model,List<Formulamodle> listformula, string _SQLConStr)
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            CMBL.UpdateIntoComponentMaster(model, listformula, _SQLConStr);
        }

        private void cmbCalculationType_SelectedIndexChanged(object sender, EventArgs e)
        {
          
            ESIEnable();

        }

       

        private void btnMasterSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdListOfValues.Rows.Count > 0)
                {
                    CurrencyManager currencyManager1 = (CurrencyManager)BindingContext[grdListOfValues.DataSource];
                    grdListOfValues.Update();
                    displayall();
                    if (txtDescription.Text.Length > 0)
                    {
                        for (int i = 0; i < grdListOfValues.Rows.Count; i++)
                        {
                            if (grdListOfValues.Rows[i].Cells["Name"].Value.ToString().ToUpper().Contains(txtDescription.Text.ToUpper()))
                            {
                                grdListOfValues.Rows[i].Visible = true;
                            }
                            else
                            {
                                currencyManager1.SuspendBinding();
                                grdListOfValues.Rows[i].Visible = false;
                                currencyManager1.ResumeBinding();
                            }
                        }
                        var Count = grdListOfValues.Rows.GetRowCount(DataGridViewElementStates.Visible);

                        if (Count == 0)
                        {
                            displayall();
                            MessageBox.Show("No Records Found!");
                        }
                    }
                    else
                    {
                        displayall();
                    }
                    txtDescription.Text = string.Empty;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public void displayall()
        {
            for (int i = 0; i < grdListOfValues.Rows.Count; i++)
            {
                grdListOfValues.Rows[i].Visible = true;
            }
        }



        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {

            KeyEventArgs e = new KeyEventArgs(keyData);
            if(e.KeyCode == Keys.F1)
            {
            }
           else if (e.KeyCode == Keys.F2)
            {
                if(cmdAdd.Enabled==true)
                cmdAdd.PerformClick();
            }
            else if(e.KeyCode==Keys.F3)
            {
                if (cmdEdit.Enabled == true)
                    cmdEdit.PerformClick();

            }
            else if(e.KeyCode==Keys.F5)
            {
                if (cmdSave.Enabled == true)
                    cmdSave.PerformClick();
            }
            else if(e.KeyCode==Keys.Escape)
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



        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable paygroupdt = (DataTable)GvPayGroup.DataSource;
                string constr = "where 1=1 ";
                if (cmbComponentType.SelectedIndex > -1)
                {

                    constr += "and ComponentTypeId=" + Convert.ToString(cmbComponentType.SelectedValue);
                }
                if (cmbCalculationType.SelectedIndex > -1)
                {
                    constr += "and calculationtypeid=" + Convert.ToString(cmbCalculationType.SelectedValue);
                }
                if (cmbDataType.SelectedIndex > -1)
                {
                    constr += "and DataTypeId=" + Convert.ToString(cmbDataType.SelectedValue);
                }
                string Deletestring = string.Empty;
                for (int i = 0; i < GvPayGroup.Rows.Count; i++)
                {

                    if (Convert.ToBoolean(GvPayGroup.Rows[i].Cells["Select"].Value == DBNull.Value ? false : GvPayGroup.Rows[i].Cells["Select"].Value) == true)
                    {
                        if (Deletestring.Length > 0)
                        {
                            Deletestring += ",";
                        }
                        Deletestring += Convert.ToInt32(GvPayGroup.Rows[i].Cells["Id"].Value).ToString();
                    }
                }
                if(Deletestring.Length>0)
                {
                    constr += "and  Id in (select ComponentId from  PayGroupDetails where PayGroupId in ( " + Deletestring + "))";
                }

                List<ComponentMasterModel> _CMMM_ = getComponentMasterData(constr, _SQLConStr);
                foreach (var model in _CMMM_)
                {
                    var Id = model.Id;
                    var Name = model.Name;
                    var ShortName = model.ShortName;
                    var GLCode = model.GLCode;
                    var ProRata = model.ProRata;
                    var Arrears = model.Arrears;
                    var ComponentTypeId = model.ComponentTypeId;
                    var DataTypeId = model.DataTypeId;
                    var CalculationTypeId = model.CalculationTypeId;
                    var Formula = model.Formula;
                    var ListValues = model.ListValues;
                    var SequenceOrder = model.SequenceOrder;
                    var ShowInPayReg = model.ShowInPayReg;
                    var Abstract_CTC = model.Abstract_CTC;
                    var ESI = model.ESI;
                    var RoundOffTo = model.RoundOffTo;
                    var RoundOffValue = model.RoundOffValue;
                    var CarryForward = model.CarryForward;
                    var ShowInPaySlip = model.ShowInPaySlip;
                    var AffectedByUnpaid = model.AffectedByUnpaid;
                    var AffectedByHalfPaid = model.AffectedByHalfPaid;
                    var AffectedByQtrPaid = model.AffectedByQtrPaid;
                    var TakenForEncash = model.TakenForEncash;
                    var CreatedBy = model.CreatedBy;
                }
                grdListOfValues.DataSource = _CMMM_;

                for (int i = 0; i < grdListOfValues.Columns.Count; i++)
                {
                    grdListOfValues.Columns[i].ReadOnly = true;
                }
                grdListOfValues.Columns["Id"].Visible = false;
                grdListOfValues.Columns["Name"].HeaderText = "Description";
                grdListOfValues.Columns["CreatedBy"].Visible = false;
                grdListOfValues.Columns["ComponentTypeId"].Visible = false;
                grdListOfValues.Columns["DataTypeId"].Visible = false;
                grdListOfValues.Columns["CalculationTypeId"].Visible = false;
                grdListOfValues.Update();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    
    private List<ComponentMasterModel> getComponentMasterData(string constr, string pSQLConString)
    {
        ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
        return CMBL.getComponentMasterData(constr, pSQLConString);
    }

        private void grdListOfValues_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            ComponenetMasterList model = SearchByName(grdListOfValues.CurrentRow.Cells[1].Value.ToString(), _SQLConStr);
            List<ComponentModel> _SD_ = model.ComponentDetail;


            if (model.ComponentDetail.Count == 1)
            {
                foreach (var DTview in _SD_)
                {
                    PayGroupLoadEdit(DTview.Id, _SQLConStr);
                    RecordId = DTview.Id;
                    txtformulla.Text = DTview.Formula;
                    ShortName.Text = DTview.ShortName;
                    Description.Text = DTview.Name;
                    gltextBox.Text = DTview.GLCode;
                    if (DTview.ProRata == true)
                        chkProrata.Checked = true;
                    else
                        chkProrata.Checked = false;
                    if (DTview.Arrears == true)
                        chkArrears.Checked = true;
                    else
                        chkArrears.Checked = false;
                    if (DTview.ComponentTypeId == "1")
                        cmbComponentType.SelectedIndex = 0;
                    else if (DTview.ComponentTypeId == "2")
                        cmbComponentType.SelectedIndex = 1;
                    else
                        cmbComponentType.SelectedIndex = 2;
                    if (DTview.DataTypeId == "1")
                        cmbDataType.SelectedIndex = 0;
                    else if (DTview.DataTypeId == "2")
                        cmbDataType.SelectedIndex = 1;
                    else
                        cmbDataType.SelectedIndex = 2;
                    if (DTview.CalculationTypeId == "1")
                        cmbCalculationType.SelectedIndex = 0;
                    else if (DTview.CalculationTypeId == "2")
                        cmbCalculationType.SelectedIndex = 1;
                    else
                        cmbCalculationType.SelectedIndex = 2;
                    ListValues.Text = DTview.ListValues;
                    SequenceOrder.Text = DTview.SequenceOrder;
                    if (DTview.ShowInPayReg == true)
                        chkShowInPayRegister.Checked = true;
                    else
                        chkShowInPayRegister.Checked = false;
                    if (DTview.Abstract_CTC == true)
                        chkAbstractOrCTC.Checked = true;
                    else
                        chkAbstractOrCTC.Checked = false;
                    if (DTview.ESI == true)
                        chkESI.Checked = true;
                    else
                        chkESI.Checked = false;
                    if (DTview.RoundOffTo == "LO")
                        cmbRoundOff.SelectedIndex = 0;
                    else if (DTview.RoundOffTo == "HI")
                        cmbRoundOff.SelectedIndex = 1;
                    else if (DTview.RoundOffTo == "NE")
                        cmbRoundOff.SelectedIndex = 2;
                    else
                        cmbRoundOff.SelectedIndex = 3;
                    txtRoundOff.Text = DTview.RoundOffValue.ToString();
                    if (DTview.ShowInPaySlip == true)
                        chkShowInPayslip.Checked = true;
                    else
                        chkShowInPayslip.Checked = false;
                    if (DTview.AffectedByUnpaid == true)
                        chkAffectedByUnPaid.Checked = true;
                    else
                        chkAffectedByUnPaid.Checked = false;
                    if (DTview.AffectedByHalfPaid == true)
                        chkAffectedByHalfPaid.Checked = true;
                    else
                        chkAffectedByHalfPaid.Checked = false;
                    if (DTview.AffectedByQtrPaid == true)
                        chkAffectedByQtrPaid.Checked = true;
                    else
                        chkAffectedByQtrPaid.Checked = false;
                    if (DTview.CarryForward == true)
                        chkCarryForward.Checked = true;
                    else
                        chkCarryForward.Checked = false;
                    if (DTview.TakenForEncash == true)
                        chkTakenForEncashment.Checked = true;
                    else
                        chkTakenForEncashment.Checked = false;

                    if (DTview.chkImport == true)
                        chkImport.Checked = true;
                    else
                        chkImport.Checked = false;
                    EnableDisableControls(FormState.None);


                    cmbCalculationType.Enabled = false;
                    cmbComponentType.Enabled = false;
                    cmbDataType.Enabled = false;
                    GvPayGroup.Enabled = false;

                    if (DTview.chkIsFormulaMultiPayGroup == true)
                        chkIsFormulaMultiPayGroup.Checked = true;
                    else
                        chkIsFormulaMultiPayGroup.Checked = false;

                }


            
                listformula = getformula();

            }
        }

        private void GvPayGroup_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

        private void cmbComponentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ESIEnable();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           

        }
        private void textBox1_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            //ShortName=ShortName.
            e.Handled = !(char.IsLetter(e.KeyChar) || char.IsNumber(e.KeyChar) || e.KeyChar == (char)Keys.Back ||  e.KeyChar == '_');
           
        }
        private void textBox3_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || char.IsDigit(e.KeyChar));

        }

        private void textBox2_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {

            e.Handled = !(char.IsLetter(e.KeyChar) || char.IsNumber(e.KeyChar)|| e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space || e.KeyChar == '_');
        }
        private void ListValues_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Delete)))
                e.Handled = true;
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmComponents_Load(object sender, EventArgs e)
        {
            //
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void frmComponents_FormClosed(object sender, FormClosedEventArgs e)
        {
            //
        }

        private void cmdHelp_Click(object sender, EventArgs e)
        {
            //frmHelp frm = new frmHelp();
            //frm.txtScreenDescription.Text = "Components";
            //frm.ShowDialog();
        }

        private void frmComponents_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(4)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void grdListOfValues_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void grdListOfValues_KeyPress(object sender, KeyPressEventArgs e)
        {
          
           



        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable paygroupdt = (DataTable)GvPayGroup.DataSource;
                string constr = "where 1=1 ";
                

                List<ComponentMasterModel> _CMMM_ = getComponentMasterData(constr, _SQLConStr);
                foreach (var model in _CMMM_)
                {
                    var Id = model.Id;
                    var Name = model.Name;
                    var ShortName = model.ShortName;
                    var GLCode = model.GLCode;
                    var ProRata = model.ProRata;
                    var Arrears = model.Arrears;
                    var ComponentTypeId = model.ComponentTypeId;
                    var DataTypeId = model.DataTypeId;
                    var CalculationTypeId = model.CalculationTypeId;
                    var Formula = model.Formula;
                    var ListValues = model.ListValues;
                    var SequenceOrder = model.SequenceOrder;
                    var ShowInPayReg = model.ShowInPayReg;
                    var Abstract_CTC = model.Abstract_CTC;
                    var ESI = model.ESI;
                    var RoundOffTo = model.RoundOffTo;
                    var RoundOffValue = model.RoundOffValue;
                    var CarryForward = model.CarryForward;
                    var ShowInPaySlip = model.ShowInPaySlip;
                    var AffectedByUnpaid = model.AffectedByUnpaid;
                    var AffectedByHalfPaid = model.AffectedByHalfPaid;
                    var AffectedByQtrPaid = model.AffectedByQtrPaid;
                    var TakenForEncash = model.TakenForEncash;
                    var CreatedBy = model.CreatedBy;
                }
                grdListOfValues.DataSource = _CMMM_;

                for (int i = 0; i < grdListOfValues.Columns.Count; i++)
                {
                    grdListOfValues.Columns[i].ReadOnly = true;
                }
                grdListOfValues.Columns["Id"].Visible = false;
                grdListOfValues.Columns["Name"].HeaderText = "Description";
                grdListOfValues.Columns["CreatedBy"].Visible = false;
                grdListOfValues.Columns["ComponentTypeId"].Visible = false;
                grdListOfValues.Columns["DataTypeId"].Visible = false;
                grdListOfValues.Columns["CalculationTypeId"].Visible = false;
                grdListOfValues.Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmdClose_Enter(object sender, EventArgs e)
        {

        }

        private void grdListOfValues_SelectionChanged(object sender, EventArgs e)
        {
          
        }

        private void GvPayGroup_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            int iCol = GvPayGroup.CurrentCell.ColumnIndex;
            int iRow = GvPayGroup.CurrentCell.RowIndex;
            if (GvPayGroup.Rows[iRow].Cells[iCol].ReadOnly == true)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void grdListOfValues_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
                using (SolidBrush b = new SolidBrush(grdListOfValues.RowHeadersDefaultCellStyle.ForeColor))
                {
                    e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
                }
        }

        private void cmbRoundOff_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbRoundOff.Text=="NONE")
            {
                txtRoundOff.Text = "0";
                txtRoundOff.ReadOnly = true;
            }
            else
            {
                txtRoundOff.Text = "";
                txtRoundOff.ReadOnly = false;
            }
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            EnableDisableControls(FormState.None);
            ClearFields();
            GvPayGroup.Enabled = true;
            cmbDataType.Enabled = true;
            cmbCalculationType.Enabled = true;
            cmbComponentType.Enabled = true;
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                frmFormulaScreen frm = new frmFormulaScreen();
                frm.sourceformula = listformula;
                frm.defaultforumua = txtformulla.Text;
                frm.Shortname = ShortName.Text;
                frm.BringToFront();
                frm.ShowDialog();
                listformula = frm.lstdestintaionforula;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public List<Formulamodle> getformula()
        {
            ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
            return CMBL.getformula(ShortName.Text, _SQLConStr);
        }
    }
}
