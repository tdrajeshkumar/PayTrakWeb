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
using MetroFramework.Forms;

namespace PayTrak
{
    public partial class frmLicMaster : MetroForm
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
        public frmLicMaster()
        {
            InitializeComponent();
            try
            {
                EnableDisableControls(FormState.None);

                //_SQLConStr = Commons.GetConnectionString();
                _SQLConStr = Program.connstring;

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
            cmdDescriptionSearch.Enabled = (_pFS == FormState.None);
            dtLicPeriodFrom.Enabled = (_pFS == FormState.AddMode);
            dtLicPeriodTo.Enabled = (_pFS == FormState.AddMode);
            cmdAdd.Enabled = (_pFS == FormState.None);
            cmdEdit.Enabled = (_pFS == FormState.None);
            cmdSave.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            //cmdCancel.Enabled = (_pFS == FormState.AddMode || _pFS == FormState.EditMode);
            cmdClose.Enabled = (_pFS == FormState.None);
            _FS = _pFS;
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            EnableDisableControls(FormState.AddMode);
            ShortName.Focus();
        }
        private void ClearFields()
        {
            ShortName.Text = string.Empty;
            Description.Text = string.Empty;
            dtLicPeriodFrom.Text = Convert.ToString(DateTime.Now);
            dtLicPeriodTo.Text = Convert.ToString(DateTime.Now);
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            EnableDisableControls(FormState.EditMode);
            ShortName.Focus();
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to cancel the Changes?", "Cancel message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                EnableDisableControls(FormState.None);
                ClearFields();
            }
        }

        public void BindData(int Id, string _SQLConStr)
        {
            LICBasicDetialModel model = SearchByName(Id, _SQLConStr);
            ShortName.Text = model.ShortName.Trim();
            Description.Text = model.Name.Trim();
            DateTime fromdate = Convert.ToDateTime(model.ProcessFrom);
            dtLicPeriodFrom.Text = fromdate.ToString("dd-MM-yyyy");
            DateTime ToDate = Convert.ToDateTime(model.ProcessTo);
            dtLicPeriodTo.Text = ToDate.ToString("dd-MM-yyyy");
            EnableDisableControls(FormState.None);
        }


        private void cmdDescriptionSearch_Click(object sender, EventArgs e)
        {
            try
            {
                LICBasicBusinessLogic LBBL = new LICBasicBusinessLogic();
                List<CommonMasterModel> Lmodel = new List<CommonMasterModel>();
                Lmodel = LBBL.GetSearchList(txtSearch.Text, _SQLConStr);
                if (Lmodel.Count == 1)
                {
                    BindData(Lmodel[0].Id, _SQLConStr);
                }
                else
                {
                    frmPopUpSearch frmpop = new frmPopUpSearch();
                    DataTable dt = frmpop.dtSearch;
                    foreach (var DTview in Lmodel)
                    {
                        DataRow dr = dt.NewRow();
                        dr["Id"] = DTview.Id;
                        dr["Name"] = DTview.Name;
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
        }
        private LICBasicDetialModel SearchByName(int pDescription, string pSQLConString)
        {
            LICBasicBusinessLogic LBBL = new LICBasicBusinessLogic();
            return LBBL.SearchByName(pDescription, pSQLConString);
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you want to save the record?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ShortName.Focus();
                    SaveChanges();
                    MessageBox.Show("Successfully!! Saved the Lic master.");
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
            LICBasicDetialModel model = PrepareDataToSave();
            if (_FS == FormState.AddMode)
            {
                InsertIntoTable(model, _SQLConStr);
            }
            else if (_FS == FormState.EditMode)
            {
                UpdateToTable(model, _SQLConStr);
            }
        }
        private void ValidateEntries()
        {
            if (string.IsNullOrEmpty(ShortName.Text.Trim()) == true)
                throw new Exception("Please enter the short name.");
            if (string.IsNullOrEmpty(Description.Text.Trim()) == true)
                throw new Exception("Please enter the description.");
            if (string.IsNullOrEmpty(dtLicPeriodFrom.Text.Trim()) == true)
                throw new Exception("Please select the from date.");
            if (string.IsNullOrEmpty(dtLicPeriodTo.Text.Trim()) == true)
                throw new Exception("Please select the To date.");
        }
        private LICBasicDetialModel PrepareDataToSave()
        {
            LICBasicDetialModel model = new LICBasicDetialModel();

            model.ShortName = ShortName.Text;
            model.Name = Description.Text;
            model.ProcessFrom = dtLicPeriodFrom.Text;
            model.ProcessTo = dtLicPeriodTo.Text;
            model.CreatedBy = "-";
            return model;
        }
        private void InsertIntoTable(LICBasicDetialModel model, string _SQLConStr)
        {
            LICBasicBusinessLogic LBBL = new LICBasicBusinessLogic();
            LBBL.InsertIntoLICBasic(model, _SQLConStr);
        }
        private void UpdateToTable(LICBasicDetialModel model, string _SQLConStr)
        {
            LICBasicBusinessLogic LBBL = new LICBasicBusinessLogic();
            LBBL.UpdateIntoLICBasic(model, _SQLConStr);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
            
                CommonBusinessLogic cbl = new CommonBusinessLogic();
                DataTable dt = cbl.getDataTableRecord("LICBasicDetails", "Id, Name, ShortName,ProcessFrom,ProcessTo", "1=1", _SQLConStr);
                grdAllRecord.DataSource = dt;
                for (int i = 0; i < grdAllRecord.Columns.Count; i++)
                {
                    grdAllRecord.Columns[i].ReadOnly = true;
                }
                grdAllRecord.Columns["Id"].Visible = false;
                grdAllRecord.Update();
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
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
       

        private void btnMasterSearch_Click_1(object sender, EventArgs e)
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

        private void grdAllRecord_DoubleClick(object sender, EventArgs e)
        {
            BindData(Convert.ToInt32(grdAllRecord.CurrentRow.Cells[0].Value), _SQLConStr);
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

        private void frmLicMaster_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(10)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShortName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == '_');
        }

        private void Description_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space || e.KeyChar == '_');
        }

        private void grdAllRecord_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (grdAllRecord.Columns.Contains("ProcessFrom"))
            {
                grdAllRecord.Columns["ProcessFrom"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grdAllRecord.Columns["ProcessTo"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void frmLicMaster_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearFields();
            EnableDisableControls(FormState.None);
        }
    }
}
