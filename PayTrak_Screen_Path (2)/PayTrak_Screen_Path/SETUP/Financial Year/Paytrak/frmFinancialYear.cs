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
    public partial class frmFinancialYear : MetroForm
    {
        public enum FormState
        {
            None = 0,
            AddMode = 1,
            EditMode = 2
        };
        DateTime FyStartDate = DateTime.Now;
        DateTime FyEndDate = DateTime.Now;
        public int RecordId = 0;
        public FormState _FS = FormState.None;
        string _SQLConStr = string.Empty;

        CommonBusinessLogic Commons = new CommonBusinessLogic();
        FinancialYearBusinessLogic FYBL = new FinancialYearBusinessLogic();
        public frmFinancialYear()
        {
            InitializeComponent();
            try
            {
                //_SQLConStr = Commons.GetConnectionString();
                _SQLConStr = Program.connstring;
                EnableDisableControls(FormState.None);
               


                lblWageFrom.Visible = false;
                lblFYFrom.Visible = false;
                FirstDate.Visible = true;
                LastDate.Visible = true;
                FyStartYear.Visible = true;
                FyEndYear.Visible = true;
                lblstartyear.Visible = false;
                lblendyear.Visible = false;
                
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void EnableDisableControls(FormState _pFS)
        {
            FyStartYear.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            FirstDate.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdAdd.Enabled = (_pFS == FormState.None);
            cmdEdit.Enabled = (_pFS == FormState.None);
            cmdSave.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdClose.Enabled = (_pFS == FormState.None);
            chkIsActive.Enabled = (_pFS == FormState.AddMode);
            cmdSearchPayGroup.Enabled = (_pFS == FormState.AddMode);
            cmdNextYear.Enabled = (_pFS == FormState.EditMode);
            RecordCount();
            _FS = _pFS;

        }

        private void ClearFields()
        {
            FirstDate.Visible = true;
            LastDate.Visible = true;
            FyStartYear.Text = string.Empty;
            FyEndYear.Text = string.Empty;
            FirstDate.Text = Convert.ToString(FyStartDate);
            LastDate.Text = Convert.ToString(FyEndDate);
            chkIsActive.Checked = false;
            cmdNextYear.Visible = false;
            grdAllRecord.DataSource = null;
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblstartyear.Text!="0000" )
                {

                    if (chkIsActive.Checked == false)
                    {
                        MessageBox.Show("Previous year edit not possible");
                        return;
                    }
                    EnableDisableControls(FormState.EditMode);
                    DateDisabled();
                    cmdNextYear.Visible = true;
                    cmdNextYear.Enabled = true;
                    FyStartYear.Focus();
                    cmdSave.Enabled = false;
                 
                }
                else
                {
                    MessageBox.Show("Please select record to edit");
                }
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            EnableDisableControls(FormState.None);
            DateEnabled();
            ClearFields();
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            EnableDisableControls(FormState.AddMode);
            DateEnabled();
            FyStartYear.Focus();
        }

        private void DateEnabled()
        {
            lblstartyear.Visible = false;
            lblendyear.Visible = false;
            FyStartYear.Visible = true;
            FyEndYear.Visible = true;
            FirstDate.Visible = true;
            LastDate.Visible = true;
            FirstDate.Text = Convert.ToString(FyStartDate);
            LastDate.Text = Convert.ToString(FyEndDate);
            lblWageFrom.Visible = false;
            lblFYFrom.Visible = false;
            cmdNextYear.Visible = false;
        }
        private void DateDisabled()
        {
            lblstartyear.Visible = true;
            lblendyear.Visible = true;
            FyStartYear.Visible = false;
            FyEndYear.Visible = false;
            FirstDate.Visible = false;
            LastDate.Visible = false;
            lblWageFrom.Visible = true;
            lblFYFrom.Visible = true;

            
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure ? Are you want to configure the Financial year?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    SaveChanges();
                    MessageBox.Show("Successfully!! Saved the Financial Year.");
                    EnableDisableControls(FormState.None);
                    ClearFields();
                    DateDisabled();
                }
                else
                {

                }
            }catch(Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        private void SaveChanges()
        {
            ValidateEntries();
            FinancialYearModel model = PrepareDataToSave();
            if (_FS == FormState.AddMode)
            {
                InsertIntoTable(model, _SQLConStr);
            }
            else if (_FS == FormState.EditMode)
            {
                UpdateToTable(model, _SQLConStr);
            }
        }
        private void cmdSearchPayGroup_Click(object sender, EventArgs e)
        {
            FyStartDate = FirstDate.Value;
            FyEndDate = FyStartDate.AddMonths(12).AddDays(-1);
            LastDate.Value = FyEndDate;

        }
        public void RecordCount()
        {
            FYBL = new FinancialYearBusinessLogic();
            bool RecordCountbl = FYBL.RecordCount(_SQLConStr);
            if (RecordCountbl)
            {
                cmdAdd.Enabled = false;
            }
        }

        private void frmFinancialYear_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(79)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void FyStart_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void FyStart_KeyUp(object sender, KeyEventArgs e)
        {
            FyStartYear.Refresh();
            FyStartYear.Update();
            if (FyStartYear.Text.Length == 4)
            {
                FyEndYear.Text = (Convert.ToInt32(FyStartYear.Text) + 1).ToString();

            }
            else
            {
                FyEndYear.Text = "";
            }

        }

        private void LastDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ValidateEntries()
        {
            if (string.IsNullOrEmpty(FyStartYear.Text.Trim()) == true)
                throw new ApplicationException("Please enter the Valid Financial Year.");
            if (string.IsNullOrEmpty(FirstDate.Text.Trim()) == true)
                throw new ApplicationException("Please enter the valid start date.");
            if (chkIsActive.Checked)
            {
            }
            else
            {
                throw new ApplicationException("Please Check IsActive Status.");
            }
        }

        private FinancialYearModel PrepareDataToSave()
        {
            FinancialYearModel model = new FinancialYearModel();
            model.Name = FyStartYear.Text;
            model.FYStartDate = FirstDate.Text;
            model.FYEndDate = LastDate.Text;
            if (chkIsActive.Checked)
                model.IsActive = true;
            else
                model.IsActive = false;
            return model;
        }

        private void InsertIntoTable(FinancialYearModel model, string _SQLConStr)
        {
            FinancialYearBusinessLogic PGMbl = new FinancialYearBusinessLogic();
            PGMbl.InsertIntoFyYear(model, _SQLConStr);
        }
        private void UpdateToTable(FinancialYearModel model, string _SQLConStr)
        {
            FinancialYearBusinessLogic PGMbl = new FinancialYearBusinessLogic();
            PGMbl.UpdateIntoFyYear(model, _SQLConStr);
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            
            grdAllRecord.DataSource = FYBL.GetAllRecord(_SQLConStr);
            grdAllRecord.Columns["Id"].Visible = false;
            for (int i = 0; i < grdAllRecord.Columns.Count; i++)
            {
                grdAllRecord.Columns[i].ReadOnly = true;
            }
            grdAllRecord.Update();
        }

        private void btnMasterSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdAllRecord.Rows.Count > 0)
                {
                    CurrencyManager currencyManager1 = (CurrencyManager)BindingContext[grdAllRecord.DataSource];
                    grdAllRecord.Update();
                    displayall();
                    if (txtDescription.Text.Length > 0)
                    {
                        for (int i = 0; i < grdAllRecord.Rows.Count; i++)
                        {
                            if (grdAllRecord.Rows[i].Cells["Name"].Value.ToString().ToUpper().Contains(txtDescription.Text.ToUpper()))
                            {
                                grdAllRecord.Rows[i].Visible = true;
                            }
                            else
                            {
                                currencyManager1.SuspendBinding();
                                grdAllRecord.Rows[i].Visible = false;
                                currencyManager1.ResumeBinding();

                            }
                        }
                        var Count = grdAllRecord.Rows.GetRowCount(DataGridViewElementStates.Visible);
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void displayall()
        {
            for (int i = 0; i < grdAllRecord.Rows.Count; i++)
            {
                grdAllRecord.Rows[i].Visible = true;
            }
            grdAllRecord.Update();
        }

        private void grdAllRecord_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                BindData(Convert.ToInt32(grdAllRecord.CurrentRow.Cells[0].Value), _SQLConStr);
                
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message);
            }

        }

        public void BindData(int Id, string connectionstring)
        {
            FinancialYearModel model = SearchByShortName(Id, _SQLConStr);
            DateDisabled();
            lblstartyear.Text = model.Name;            
            DateTime fromdate = Convert.ToDateTime(model.FYStartDate);
            lblWageFrom.Text = fromdate.ToString("dd-MM-yyyy");
            DateTime ToDate = Convert.ToDateTime(model.FYEndDate);
            lblFYFrom.Text = ToDate.ToString("dd-MM-yyyy");
            if (model.IsActive == true)
            {
                chkIsActive.Checked = true;
                chkIsActive.Enabled = false;
            }
            else
            {
                chkIsActive.Checked = false;
            }
            
        }
        private FinancialYearModel SearchByShortName(int pDescription, string pSQLConString)
        {
            FYBL = new FinancialYearBusinessLogic();
            return FYBL.SearchByShortName(pDescription, pSQLConString);
        }

        private void grdAllRecord_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (grdAllRecord.Columns.Contains("FYStartDate"))
            {
                grdAllRecord.Columns["FYStartDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grdAllRecord.Columns["FYEndDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

        }

        private void cmdNextYear_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(" Are you want to configure the New Financial year?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
          
                    var myFirstDate = Convert.ToDateTime(lblWageFrom.Text);
                    var NewYear = myFirstDate.AddYears(1);
                    var myEndDate = Convert.ToDateTime(lblFYFrom.Text);
                    var EndYear = myEndDate.AddYears(1);
                    string querystring = "update FinancialYear set IsActive=0";
                    Commons.ExcuteStringInSql(querystring, _SQLConStr);
                     querystring = "Insert into FinancialYear(Name,FYStartDate,FYEndDate,IsActive) Values('"+ NewYear.Year + "','"+ NewYear + "','"+ EndYear + "',1) ";
                    Commons.ExcuteStringInSql(querystring, _SQLConStr);
                    MessageBox.Show("Financial Year Updated Successfully");
                    ClearFields();
                    cmdNextYear.Enabled = false;
                    cmdNextYear.Visible = true;
                    DateEnabled();
                    Close();
                }
                else
                {

                }
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message);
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

        private void YearFrom_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void frmFinancialYear_Load(object sender, EventArgs e)
        {

            this.FormBorderStyle = FormBorderStyle.None;
        }
    }
}
