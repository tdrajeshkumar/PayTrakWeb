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
    public partial class frmTaxComponent : MetroForm
    {
        public enum FormState
        {
            None = 0,
            AddMode = 1,
            EditMode = 2
        };

        public FormState _FS = FormState.None;
        string _SQLConStr = string.Empty;

        CommonBusinessLogic Commons = new CommonBusinessLogic();
        
        ComponentMasterBusinessLogic CMBL = new ComponentMasterBusinessLogic();
        public frmTaxComponent()
        {
            InitializeComponent();
            try
            {
                EnableDisableControls(FormState.None);
                //_SQLConStr = Commons.GetConnectionString();
                _SQLConStr = Program.connstring;
                cmbComponentType.SelectedIndex = -1;

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void EnableDisableControls(FormState _pFS)
        {
            ShortName.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            Description.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmbComponentType.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdFormula.Enabled = false;
            dtComp.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmbEntryType.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            SequenceOrder.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkShowInTaskRegister.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            txtNDecl.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdAdd.Enabled = (_pFS == FormState.None);
            cmdEdit.Enabled = (_pFS == FormState.None);
            cmdSave.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdClose.Enabled = (_pFS == FormState.None);
            dtComp.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkStatusYes.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkStatusNo.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            chkIsFormulaReq.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            grdListOfValues.ReadOnly = (_pFS == FormState.None);
            btnFetch.Enabled=(_pFS == FormState.None);
            btnMasterSearch.Enabled = (_pFS == FormState.None);
            cmdClose.Enabled = (_pFS == FormState.None);
            txtRoundOff.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmbRoundOff.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            TaxAdjustmentChk.Enabled = false;
            if (Program.Rolename.ToUpper() == ("Processor").ToUpper())
            {
                cmdAdd.Enabled = false;
                cmdEdit.Enabled = false;
            }
            _FS = _pFS;
        }

        private void ClearFields()
        {
            ShortName.Text = string.Empty;
            Description.Text = string.Empty;
            cmbComponentType.SelectedIndex = -1;
            dtComp.Text = string.Empty;
            cmbEntryType.SelectedIndex = -1;
            SequenceOrder.Text = string.Empty;
            chkShowInTaskRegister.Checked = false;
            txtNDecl.Text = string.Empty;
            txtDescription.Text = string.Empty;
            grdListOfValues.DataSource = null;
            grdListOfValues.Rows.Clear();
            grdListOfValues.Columns.Clear();
            grdListOfValues.Refresh();            
            chkStatusYes.Checked = false;
            chkStatusNo.Checked = false;
            ComponentValue.Text = string.Empty;
            chkIsFormulaReq.Checked = false;
            cmbRoundOff.SelectedIndex = -1;
            txtRoundOff.Text = string.Empty;
            TaxAdjustmentChk.Checked = false;
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTaxComponent_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(12)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            EnableDisableControls(FormState.AddMode);
            dtComp.Enabled = true;
            chkStatusYes.Enabled = true;
            chkStatusNo.Enabled = true;
            ShortName.Focus();
            ShortName.ReadOnly = false;

        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            if(ShortName.Text.Length==0)
            {
                MessageBox.Show("Please select record to edit");
                return;
            }
            EnableDisableControls(FormState.EditMode);
            ShortName.Focus();
            if (cmbComponentType.SelectedIndex == 1)
            {
                cmdFormula.Enabled = true;
                TaxAdjustmentChk.Enabled = true;
            }
           ShortName.ReadOnly = true;
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show("Are you want to save the record?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    SaveChanges();
                    MessageBox.Show("Successfully!! saved the TaxComponent Master Type.");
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
            TaxComponentModel model = PrepareDataToSave();
            if (_FS == FormState.AddMode)
            {
                EmployeeValidator _EV_ = new EmployeeValidator();
                if (!_EV_.CheckDuplicateValidation("ShortName", ShortName.Text, "1=1", "TaxComponentMaster", _SQLConStr))
                {
                    throw new ApplicationException("'" + ShortName.Text + "' Already Exist");
                }
                if (!_EV_.CheckDuplicateValidation("Name", Description.Text, "1=1", "TaxComponentMaster", _SQLConStr))
                {
                    throw new ApplicationException("'" + Description.Text + "' Already Exist");
                }

                InsertIntoTable(model, _SQLConStr);

            }
            else if (_FS == FormState.EditMode)
            {

                UpdateInToTable(model, _SQLConStr);

            }
        }

        private TaxComponentModel PrepareDataToSave()
        {
            TaxComponentModel model = new TaxComponentModel();

            model.ShortName = ShortName.Text;
            model.Name = Description.Text;
            model.SeqOrder = SequenceOrder.Text;
            if (cmbComponentType.SelectedIndex == 0)
            {
                model.ComponentType = "E";
                cmbEntryType.SelectedIndex = 0;
                if (cmbEntryType.SelectedIndex == 0)
                    model.EntryType = "Y";
            }
            else if (cmbComponentType.SelectedIndex == 1)
            {
                model.ComponentType = "F";
                selectEntryType(model);
            }
            else
            {
                model.ComponentType = "S";
                selectEntryType(model);
            }
            model.ComponentValue = ComponentValue.Text;

            if (TaxAdjustmentChk.Checked)
                model.TaxAdjustmentChk = true;
            else
                model.TaxAdjustmentChk = false;


            if (chkShowInTaskRegister.Checked)
                model.ShowInTaxReg = true;
            else
                model.ShowInTaxReg = false;
            model.Formula = txtformulla.Text;
            model.NDeclarationId = txtNDecl.Text==string.Empty ? "0":txtNDecl.Text ;
            if (chkIsFormulaReq.Checked)
                model.IsFormulaReq = true;
            else
                model.IsFormulaReq = false;
            if (cmbRoundOff.SelectedIndex == 0)
                model.RoundOffTo = "LO";
            else if (cmbRoundOff.SelectedIndex == 1)
                model.RoundOffTo = "HI";
            else if (cmbRoundOff.SelectedIndex == 2)
                model.RoundOffTo = "NE";
            else
                model.RoundOffTo = "NO";

            model.RoundOffValue = Convert.ToByte(txtRoundOff.Text);
            return model;
        }

        public void selectEntryType(TaxComponentModel model)
        {
            cmbEntryType.SelectedIndex = -1;
            if (cmbEntryType.SelectedIndex == -1)
                model.EntryType = "N";
            else if (cmbEntryType.SelectedIndex == 0)
                model.EntryType = "Y";
            else
                model.EntryType = "M";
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

            if (cmbComponentType.SelectedIndex == -1)
                throw new ApplicationException("Please select the component type.");
           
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

        private void cmbComponentType_SelectedIndexChanged(object sender, EventArgs e)
        {

            TaxFormulaEnabled();
        }

        public void TaxFormulaEnabled()
        {
            if (cmdAdd.Enabled == true && cmdAdd.Enabled == true)
            {
                return;
            }

            if (cmbComponentType.SelectedIndex == 1 && cmdSave.Enabled == true)
            {
                cmdFormula.Enabled = true;
                cmbEntryType.SelectedIndex = -1;
                chkIsFormulaReq.Visible = true;
                TaxAdjustmentChk.Enabled = true;
            }
            else
            {
                cmdFormula.Enabled = false;
                chkIsFormulaReq.Visible = false;
                TaxAdjustmentChk.Enabled = false;
            }

        }

        private void cmdFormula_Click(object sender, EventArgs e)
        {
            frmTaxFormula frm = new frmTaxFormula();

            frm.TaxComponentName = ShortName.Text;
            frm.cancelsavestring = txtformulla.Text.ToString();
            frm.txtTaxFormula.Text = txtformulla.Text.ToString();
            frm.ShowDialog();
            txtformulla.Text = frm.Formula;

        }
        private void InsertIntoTable(TaxComponentModel model, string _SQLConStr)
        {
            CMBL.InsertIntoTaxComponentMaster(model, _SQLConStr);
        }

        private void UpdateInToTable(TaxComponentModel model, string _SQLConStr)
        {            
            CMBL.UpdateIntoTaxComponentMaster(model, _SQLConStr);
        }

        private void ShortName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == '_');
        }

        private void Description_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsDigit(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space || e.KeyChar == '_');
        }

        private TaxComponentMasterList SearchByTaxComponentName(string pDescription, string pSQLConString)
        {
            
            return CMBL.SearchByTaxComponentName(pDescription, pSQLConString);
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            try
            {              
                grdListOfValues.DataSource = CMBL.GetAllTaxComponents(_SQLConStr);
                grdListOfValues.Columns["Id"].Visible = false;
                grdListOfValues.Columns["CreatedOn"].Visible = false;
                grdListOfValues.Columns["CreatedBy"].Visible = false;

                for (int i = 0; i < grdListOfValues.Columns.Count; i++)
                {
                    grdListOfValues.Columns[i].ReadOnly = true;
                }
                grdListOfValues.Update();
            }
            catch (Exception Err)
            {
                MessageBox.Show(Err.Message);
            }
        }

        private void btnMasterSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string TaxComponentName = "";
                if (txtDescription.Text != "")
                {
                    TaxComponentName = txtDescription.Text;                    
                }
                else
                {
                    TaxComponentName = txtDescription.Text;
                }

                LoadTaxComponentByName(TaxComponentName, _SQLConStr);
                for (int i = 0; i < grdListOfValues.Columns.Count; i++)
                {
                    grdListOfValues.Columns[i].ReadOnly = true;
                }

            }
            catch (Exception Err)
            {
                MessageBox.Show(Err.Message);
            }
        }

        private void LoadTaxComponentByName(string Taxcode, string connstring)
        {
            string _SQLConStr = connstring;

            if (Taxcode.Length > 0)
            {
                //string replaced = "'" + Ecode.Replace(",", "','") + "'";

                string addqry = (" or Name Like('" + Taxcode + "%')");

                CommonBusinessLogic CMBL = new CommonBusinessLogic();
                DataTable dt = CMBL.getDataTableRecord("TaxComponentMaster", "[Id],[Name],[ShortName],[ComponentType],[ComponentValue],[EntryType],[SeqOrder],[ShowInTaxReg],[Formula],[NDeclarationId],[IsFormulaReq]", "ShortName Like ('" + Taxcode + "%') " + addqry, _SQLConStr);

                if (Taxcode.Length > 0)
                {
                    grdListOfValues.DataSource = null;

                    grdListOfValues.DataSource = dt;

                    grdListOfValues.Columns["ShortName"].Visible = true;
                    grdListOfValues.Columns["Name"].Visible = true;
                    grdListOfValues.Columns["ComponentType"].Visible = true;
                    grdListOfValues.Columns["ComponentValue"].Visible = true;
                    grdListOfValues.Columns["EntryType"].Visible = true;
                    grdListOfValues.Columns["SeqOrder"].Visible = true;
                    grdListOfValues.Columns["ShowInTaxReg"].Visible = true;
                    grdListOfValues.Columns["Formula"].Visible = true;
                    grdListOfValues.Columns["NDeclarationId"].Visible = true;
                    grdListOfValues.Columns["IsFormulaReq"].Visible = true;
                    grdListOfValues.Columns["Id"].Visible = false;
                    grdListOfValues.Update();
                }
                else
                {
                    grdListOfValues.DataSource = null;
                }
            }
            else
            {
                MessageBox.Show("Please search by Tax ComponentName (or) ShortName");
                Description.Focus();
            }

        }

        private void dtComp_ValueChanged(object sender, EventArgs e)
        {            
                ComponentValue.Text = dtComp.Value.ToShortDateString().ToString();
            if (ComponentValue.Text != "")
            {
                chkStatusYes.Enabled = false;
                chkStatusNo.Enabled = false;
            }
            else
            {
                chkStatusYes.Enabled = true;
                chkStatusNo.Enabled = true;
            }

        }

        private void chkStatusYes_CheckedChanged(object sender, EventArgs e)
        {
            if (chkStatusYes.Checked)
            {
                ComponentValue.Text = "Y";
                if (ComponentValue.Text == "Y")
                {
                    dtComp.Enabled = false;
                    chkStatusNo.Enabled = false;
                    chkStatusNo.Checked = false;
                    ComponentValue.Text = "Y";
                }
               
            }
            else {
                ComponentValue.Text = "N";
                dtComp.Enabled = true;
                chkStatusNo.Enabled = true;
            }          

        }

        private void chkStatusNo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkStatusNo.Checked)
            {
                ComponentValue.Text = "N";
                if (ComponentValue.Text == "N")
                {
                    dtComp.Enabled = false;
                    chkStatusYes.Enabled = false;
                    chkStatusYes.Checked = false;
                }
            }
            else
            {
                ComponentValue.Text = "";
                dtComp.Enabled = true;
                chkStatusYes.Enabled = true;
               
            }        
        }

        private void grdListOfValues_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                chkStatusYes.Checked = false;
                chkStatusNo.Checked = false;
                ComponentValue.Text = string.Empty;
                TaxComponentMasterList model = SearchByTaxComponentName(grdListOfValues.CurrentRow.Cells[1].Value.ToString(), _SQLConStr);
                List<TaxComponentModel> _TAXCOMP_ = model.TaxComponentMasters;

                if (model.TaxComponentMasters.Count == 1)
                {
                    foreach (var DTview in _TAXCOMP_)
                    {
                        txtformulla.Text = DTview.Formula;
                        ShortName.Text = DTview.ShortName;
                        Description.Text = DTview.Name;
                        if (DTview.ComponentType == "E")
                        {
                            cmbComponentType.SelectedIndex = 0;
                        }
                        else if (DTview.ComponentType == "F")
                        {
                            cmbComponentType.SelectedIndex = 1;
                            chkIsFormulaReq.Visible = true;
                            if(DTview.IsFormulaReq == true)
                            {
                                chkIsFormulaReq.Checked = true;
                            }
                            else
                            {
                                chkIsFormulaReq.Checked = false;
                            }
                        }
                        else
                            cmbComponentType.SelectedIndex = 2;
                        if (DTview.EntryType == "Y")
                            cmbEntryType.SelectedIndex = 0;
                        else if (DTview.EntryType == "M")
                            cmbEntryType.SelectedIndex = 1;
                        else
                            cmbEntryType.SelectedIndex = -1;

                        if (Convert.ToInt32(DTview.ShowInTaxReg) == 1)
                            chkShowInTaskRegister.Checked = true;
                        else
                            chkShowInTaskRegister.Checked = false;
                        txtNDecl.Text = DTview.NDeclarationId;
                        SequenceOrder.Text = DTview.SeqOrder;
                        cmbEntryType.Enabled = false;
                        cmbComponentType.Enabled = false;                        
                        if (DTview.ComponentValue == "Y")
                        {

                            chkStatusYes.Checked = true;
                            ComponentValue.Text = "Y";                            
                        }
                        else if (DTview.ComponentValue == "N")
                        {
                            chkStatusNo.Checked = true;
                            ComponentValue.Text = "N";
                          
                        }
                        else
                        {
                            ComponentValue.Text = DTview.ComponentValue;                            
                        }
                        if(DTview.ShowInTaxReg == true)
                        {
                            chkShowInTaskRegister.Checked = true;
                        }
                        else
                        {
                            chkShowInTaskRegister.Checked = false;
                        }

                        if (DTview.RoundOffTo == "LO")
                            cmbRoundOff.SelectedIndex = 0;
                        else if (DTview.RoundOffTo == "HI")
                            cmbRoundOff.SelectedIndex = 1;
                        else if (DTview.RoundOffTo == "NE")
                            cmbRoundOff.SelectedIndex = 2;
                        else
                            cmbRoundOff.SelectedIndex = 3;
                        txtRoundOff.Text = DTview.RoundOffValue.ToString();
                        if (DTview.TaxAdjustmentChk == true)
                        {
                            TaxAdjustmentChk.Checked = true;
                        }
                        else
                        {
                            TaxAdjustmentChk.Checked = false;
                        }


                    }
                }

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            EnableDisableControls(FormState.None);
            ClearFields();
        }

        private void frmTaxComponent_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void txtNDecl_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back);
        }
    }
}
