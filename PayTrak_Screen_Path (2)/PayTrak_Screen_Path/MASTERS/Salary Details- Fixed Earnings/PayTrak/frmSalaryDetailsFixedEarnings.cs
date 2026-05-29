using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PayTrak.BusinessLogic;
using PayTrak.Repository;
using MetroFramework.Forms;
namespace PayTrak
{
    public partial class frmSalaryDetailsFixedEarnings : MetroForm
    {
        string _SQLConStr = string.Empty;
        List<EmpToProcessModel> EmpProcessList = new List<EmpToProcessModel>();
        string ProcessTable = "EmpToProcess";
        string paygroupId = string.Empty;
        public frmSalaryDetailsFixedEarnings()
        {
            InitializeComponent();
            // all the common logic required is found in this class. i.e. not specific to any functionality.
            CommonBusinessLogic Commons = new CommonBusinessLogic();
            // get the connection string.
            //_SQLConStr = Commons.GetConnectionString();
            _SQLConStr = Program.connstring;
            Commons.BindDropDownList(cmbPayGroupId, "Name", "Id", "Id,ShortName AS Name", "PayGroupMaster", _SQLConStr);
            cmbPayGroupId.SelectedIndex = -1;
            optAll.Checked = true;
            EmpDetailschema();
        }
        public void EmpDetailschema()
        {

            DataTable dt = new DataTable();
            DataColumn colId = new DataColumn();
            colId.ColumnName = "Id";
            colId.Caption = "Id";
            colId.DataType = typeof(int);
            dt.Columns.Add(colId);
            DataColumn col = new DataColumn();
            col.ColumnName = "EmpCode";
            col.Caption = "EmpCode";
            col.DataType = typeof(string);
            dt.Columns.Add(col);
            DataColumn col1 = new DataColumn();
            col1.ColumnName = "Name";
            col1.Caption = "Name";
            col1.DataType = typeof(string);
            dt.Columns.Add(col1);

            DataColumn chkbox = new DataColumn();
            chkbox.ColumnName = "Select";
            chkbox.Caption = "Select";
            
            chkbox.DataType = typeof(Boolean);
            dt.Columns.Add(chkbox);




            //DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            //checkBoxColumn.HeaderText = "";
            //checkBoxColumn.Width = 30;
            //checkBoxColumn.Name = "checkBoxColumn";
            //GVEmpDetail.Columns.Insert(3, checkBoxColumn);


            GVEmpDetail.DataSource = dt;
         
            GVEmpDetail.Columns["Id"].Visible = false;

            GVEmpDetail.Update();


            //ComboBox headerCheckBox = new ComboBox();
            ////Find the Location of Header Cell.
            //Point headerCellLocation = this.GVEmpDetail.GetCellDisplayRectangle(2, -1, true).Location;

            ////Place the Header CheckBox in the Location of the Header Cell.
            //headerCheckBox.Location = new Point(headerCellLocation.X + 20, headerCellLocation.Y + 6);
            //headerCheckBox.BackColor = Color.White;
            //headerCheckBox.Size = new Size(121, 21);

            ////Assign Click event to the Header CheckBox.
            ////     headerCheckBox.Click += new EventHandler(HeaderCheckBox_Clicked);
            //GVEmpDetail.Controls.Add(headerCheckBox);

        }

        public void countrecord()
        {

            GVEmpDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
            GVEmpDetail.Update();
            GVEmpDetail.Refresh();

            txtEmpCount.Text = GVEmpDetail.Rows.Count.ToString();
            int val = 0;
            for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
            {
                if (Convert.ToInt32(GVEmpDetail.Rows[i].Cells["Select"].Value) == 1)
                {
                    val++;
                }
            }
            selectrecord.Text = val.ToString();

        }


        private void cmbPayGroupId_SelectedValueChanged(object sender, EventArgs e)
        {
            //int PayGroupId = Convert.ToInt32( cmbPayGroupId.SelectedValue);

        }

        private void cmdSearchPayGroup_Click(object sender, EventArgs e)
        {
            try
            {
                selectOption();
                if (cmbPayGroupId.SelectedIndex != -1)
                {
                    EmpFixedSalaryMasterBusinessLogic EFSMLBL = new EmpFixedSalaryMasterBusinessLogic();
                    EmpPayGroupSearchModel model = EFSMLBL.SearchPayGroupDetail(Convert.ToInt32(cmbPayGroupId.SelectedValue), _SQLConStr);
                    if (model != null)
                    {

                        PayGroupDescription.Text = model.DescriptionPayGroup;
                        WagePeriodFrom.Text = model.WagePeriodFromPayGroup;
                        WagePeriodTo.Text = model.WagePeriodToPayGroup;
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public void selectOption()
        {
            string msg = "Please Select ";
            string emptymsg = "";
            if (cmbPayGroupId.SelectedIndex == -1)
            {
                emptymsg += " Paygroup";
            }
            //if (cmbMonth.SelectedIndex == -1 || cmbMonth.SelectedIndex == 0)
            //{
            //    if (emptymsg.Length == 0)
            //    {
            //        emptymsg += " Month";
            //    }
            //    else
            //    {
            //        emptymsg += " and Month";
            //    }
            //}
           
            if (emptymsg.Length > 0)
            {
                throw new ApplicationException(msg + emptymsg);
            }



        }
        private void cmdSearchEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                // GVEmpDetail.Rows.Clear();
                //string Notinempcode = string.Empty;
                //for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
                //{
                //    Notinempcode += GVEmpDetail.Rows[i].Cells["EmpCode"].Value.ToString() + ",";

                //}
                //if (Notinempcode.Length > 0)
                //{
                //    Notinempcode = Notinempcode.TrimEnd(',');
                //    Notinempcode = Notinempcode.TrimStart('\'');
                //    Notinempcode = Notinempcode.TrimEnd('\'');

                //}

                //EmpFixedSalaryMasterBusinessLogic EFSMLBL = new EmpFixedSalaryMasterBusinessLogic();
                //if (cmbPayGroupId.SelectedIndex != -1 && optSelection.Checked == true && EmployeeSearch.Text.Length > 0)
                //{
                //    EmpDetailList model = EFSMLBL.EmployeeSchemaDetail(Convert.ToInt32(cmbPayGroupId.SelectedValue), EmployeeSearch.Text, Notinempcode, _SQLConStr);
                //    DataTable dt = (DataTable)GVEmpDetail.DataSource;
                //    GVEmpDetail.DataSource = null;
                //    EmpDetailschema();
                //    if (model != null)
                //    {
                //        List<EmpDetailModel> _SD_ = model.EmployeeDetail;
                //        foreach (var DTview in _SD_)
                //        {
                //            DataRow dr = dt.NewRow();
                //            dr["Id"] = DTview.EmpId;
                //            dr["Name"] = DTview.Name;
                //            dr["EmpCode"] = DTview.EmpCode;
                //            dr["Select"] = DTview.CheckBoxShow;
                //            dt.Rows.Add(dr);
                //        }
                //    }
                //    GVEmpDetail.DataSource = dt;
                //    GVEmpDetail.Columns["Id"].Visible = false;
                //    GVEmpDetail.Update();
                //}

                //*****--Below Code modified Based on Radio Button Selection--***//

                paygroupId = Convert.ToString(cmbPayGroupId.SelectedValue);
                EmpFixedSalaryMasterBusinessLogic EFSMLBL = new EmpFixedSalaryMasterBusinessLogic();
                if (cmbPayGroupId.SelectedIndex != -1 && optSelection.Checked == true && EmployeeSearch.Text.Length > 0)
                {
                    string replaced = "'" + EmployeeSearch.Text.Replace(",", "','") + "'";

                    string addqry = (" and EmpCode in(" + replaced + ")");
                    CommonBusinessLogic CMBL = new CommonBusinessLogic();
                    DataTable dt = CMBL.getDataTableRecord("Employees", "Id,EmpCode,Name,convert(bit,1) as [select]", "PayGroupId in (" + paygroupId + ") " + addqry, _SQLConStr);

                    if (paygroupId.Length > 0)
                    {
                        GVEmpDetail.DataSource = null;
                        GVEmpDetail.DataSource = dt;
                        GVEmpDetail.Columns["Id"].Visible = false;
                        GVEmpDetail.Columns["EmpCode"].Visible = true;
                        GVEmpDetail.Columns["Name"].Visible = true;

                    }
                    else
                    {
                        GVEmpDetail.DataSource = null;
                    }
                    loadEmployeeFixedEarning();
                    for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
                    {
                        GVEmpDetail.Rows[i].Cells["Select"].Value = false;
                    }
                }
                else
                {
                    MessageBox.Show("Please select selection radio button");
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);

            }
        }


        private void optAll_CheckedChanged(object sender, EventArgs e)
        {
            cmdRetrieve.Visible = true;
            EmployeeSearch.Text = string.Empty;
        }

        private void cmdRetrieve_Click(object sender, EventArgs e)
        {
            try
            {
                EmpDetailschema();
                // GVEmpDetail.Rows.Clear();
                string Notinempcode = string.Empty;
                for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
                {
                    Notinempcode = "'" + GVEmpDetail.Rows[i].Cells["EmpCode"].Value.ToString() + "',";

                }
                if (Notinempcode.Length > 0)
                {
                    Notinempcode = Notinempcode.TrimEnd(',');
                    Notinempcode = Notinempcode.TrimStart('\'');
                    Notinempcode = Notinempcode.TrimEnd('\'');

                }
                EmpFixedSalaryMasterBusinessLogic EFSMLBL = new EmpFixedSalaryMasterBusinessLogic();
                if (cmbPayGroupId.SelectedIndex != -1 && optAll.Checked==true)
                {
                    EmpDetailList model = EFSMLBL.EmployeeSchemaDetail(Convert.ToInt32(cmbPayGroupId.SelectedValue), EmployeeSearch.Text, Notinempcode, _SQLConStr);
                    DataTable dt = (DataTable)GVEmpDetail.DataSource;
                    GVEmpDetail.DataSource = null;
                    EmpDetailschema();

                    if(dt.Columns[0].ColumnName !="Id")
                    {
                         dt = (DataTable)GVEmpDetail.DataSource;
                    }

                    if (model != null)
                    {
                        List<EmpDetailModel> _SD_ = model.EmployeeDetail;
                        foreach (var DTview in _SD_)
                        {
                            DataRow dr = dt.NewRow();
                            dr["Id"] = DTview.EmpId;
                            dr["Name"] = DTview.Name;
                            dr["EmpCode"] = DTview.EmpCode;
                            dr["Select"] = DTview.CheckBoxShow;
                            dt.Rows.Add(dr);
                        }
                    }
                    GVEmpDetail.DataSource = dt;
                    GVEmpDetail.Columns["Id"].Visible = false;
                    GVEmpDetail.Update();
                    countrecord();

                    ///Here Collect allDetails

                    
                    if (cmbPayGroupId.SelectedIndex != -1)
                    {
                        DataSet DsRecordSet = new DataSet();
                        int ComponentType = 2;
                        int calculationtypeid = 1;
                        DsRecordSet = EFSMLBL.EmployeeComponentAllDetail(Convert.ToInt32(cmbPayGroupId.SelectedValue), ComponentType, calculationtypeid, _SQLConStr, Convert.ToDateTime(WagePeriodFrom.Text), Convert.ToDateTime(WagePeriodTo.Text));
                        if (DsRecordSet.Tables.Count > 0)
                        {
                            EmpCompFixedDetail.DataSource = DsRecordSet.Tables[0].Clone();
                            EmpCompFixedDetail.DataSource = DsRecordSet.Tables[0];
                            txtLoadrecord.Text = DsRecordSet.Tables[0].Rows.Count.ToString();
                            EmpCompFixedDetail.Update();

                            for(int i=0;i<EmpCompFixedDetail.Rows.Count;i++)
                            {
                                EmpCompFixedDetail.Rows[i].ReadOnly = true;
                            }

                        }
                    }



                }

                
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);

            }
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            loadEmployeeFixedEarning();
        }

        private void loadEmployeeFixedEarning()
        {
            try
            {
                if (optSelection.Checked)
                {
                    string EmpCode = "";
                    DataTable DTGVEmp = (DataTable)GVEmpDetail.DataSource;
                    for (int i = 0; i < DTGVEmp.Rows.Count; i++)
                    {
                        if (EmpCode.Length > 0)
                            EmpCode = EmpCode + ',';
                        if (Convert.ToBoolean(DTGVEmp.Rows[i]["Select"]))
                        {
                            EmpCode = EmpCode + DTGVEmp.Rows[i]["EmpCode"].ToString();
                        }

                    }
                    //Main Detail for Employee
                    EmpFixedSalaryMasterBusinessLogic EFSMLBL = new EmpFixedSalaryMasterBusinessLogic();
                    if (cmbPayGroupId.SelectedIndex != -1)
                    {
                        DataSet DsRecordSet = new DataSet();
                        int ComponentType = 2;
                        int calculationtypeid = 1;
                        DsRecordSet = EFSMLBL.EmployeeComponentDetail(Convert.ToInt32(cmbPayGroupId.SelectedValue), ComponentType, EmpCode, calculationtypeid, _SQLConStr, Convert.ToDateTime(WagePeriodFrom.Text), Convert.ToDateTime(WagePeriodTo.Text));
                        if (DsRecordSet.Tables.Count > 0)
                        {
                            EmpCompFixedDetail.DataSource = DsRecordSet.Tables[0];
                            EmpCompFixedDetail.Update();
                            txtLoadrecord.Text = DsRecordSet.Tables[0].Rows.Count.ToString();

                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select Selection Radio Button");
                }
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void optSelection_CheckedChanged(object sender, EventArgs e)
        {
            cmdRetrieve.Visible = false;
        }

        private void cmbPayGroupId_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            cmbPayGroupId.SelectedIndex = -1;
            PayGroupDescription.Text = string.Empty;
            EmpCompFixedDetail.DataSource = null;
            WagePeriodFrom.Text = string.Empty;
            WagePeriodTo.Text = string.Empty;
            GVEmpDetail.DataSource = null;
            optAll.Checked = false;
            optSelection.Checked = false;
            EmployeeSearch.Text = string.Empty;
            chkAllEmployee.Checked = false;
            txtEmpCount.Text = string.Empty;
            EmpDetailschema();
        }

        private void frmSalaryDetailsFixedEarnings_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(15)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }

       

        private void EmpCompFixedDetail_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            



        }

        private void EmpCompFixedDetail_DataSourceChanged(object sender, EventArgs e)
        {
            //foreach (DataGridViewColumn col in EmpCompFixedDetail.Columns)
            //{
            //    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //    col.HeaderCell.Style.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            //}

        }

        private void cmsSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you want to save the record?", "Save message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int EmpCount = 0;

                EmpProcessList.Clear();

                for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(GVEmpDetail.Rows[i].Cells["Select"].Value) == true)
                    {
                        EmpCount++;
                        EmpToProcessModel EmpProcess = new EmpToProcessModel();
                        EmpProcess.PayGroupId = Convert.ToInt32(cmbPayGroupId.SelectedValue);
                        EmpProcess.EmpCode = Convert.ToString(GVEmpDetail.Rows[i].Cells["EmpCode"].Value);
                        EmpProcessList.Add(EmpProcess);

                    }
                }
                txtEmpCount.Text = EmpCount.ToString();
               
                if (EmpCount > 0)
                {
                        deleteEmpToProcessData(ProcessTable, _SQLConStr);
                        InsertintoEmpProcess(ProcessTable, EmpProcessList, _SQLConStr);
                        MessageBox.Show("No of Employees Records " + EmpCount  + " Inserted Successfully");
                }
                else
                {
                       MessageBox.Show("Please select atleast one record on Employees grid");
                }
                    GVEmpDetail.DataSource = null;
                    txtEmpCount.Text = "";
                }
                else
                {

                }
               
            }
            
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void InsertintoEmpProcess(string ProcessTable, List<EmpToProcessModel> EmpProcessList, string _SQLConStr)
        {
            EmpToProcessBusinessLogic ETPBL = new EmpToProcessBusinessLogic();
            ETPBL.InsertintoEmpProcess(ProcessTable, EmpProcessList, _SQLConStr);
        }
        private void deleteEmpToProcessData(string ProcessTable, string _SQLConStr)
        {
            string qrystring = "delete from " + ProcessTable + " where PaygroupId="+ Convert.ToInt32(cmbPayGroupId.SelectedValue);
            CommonBusinessLogic cbl = new CommonBusinessLogic();
            cbl.ExcuteStringInSql(qrystring, _SQLConStr);
        }

        private void chkAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllEmployee.Checked && GVEmpDetail.Rows.Count > 0)
            {
                for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
                {                    
                    GVEmpDetail.Rows[i].Cells["Select"].Value = true;
                }
            }
            else
            {
                for (int i = 0; i < GVEmpDetail.Rows.Count; i++)
                {
                    GVEmpDetail.Rows[i].Cells["Select"].Value = false;
                }
            }
            countrecord();
        }

        private void cmdLoad_Click(object sender, EventArgs e)
        {
            try
            {
                paygroupId = Convert.ToString(cmbPayGroupId.SelectedValue);

            if (paygroupId != "")
            {
                CommonBusinessLogic CMBL = new CommonBusinessLogic();
                //DataTable dt = CMBL.getDataTableRecord(ProcessTable, "EmpCode,PayGroupId,convert(bit,1) as [select]", "PayGroupId in (" + paygroupId + ") ORDER BY PayGroupId asc ", _SQLConStr);
                //GVEmpDetail.DataSource = dt;
                DataSet setquery = CMBL.getDataSetRecord("select a.EmpCode as EmpCode,b.Name as EmpName,convert(bit,1) as [select] from EmptoProcess a join Employees b on a.PayGroupId = " + paygroupId + " where a.EmpCode = b.EmpCode ORDER BY a.PayGroupId asc ", _SQLConStr);
                GVEmpDetail.DataSource = null;
                GVEmpDetail.DataSource = setquery.Tables[0];
                loadEmployeeFixedEarning();
                    countrecord();
            }
            else
            {
                GVEmpDetail.DataSource = null;
                MessageBox.Show("Please select Paygroup on PayGroup List");
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            KeyEventArgs e = new KeyEventArgs(keyData);
            if (e.KeyCode == Keys.F5)
            {
                if (cmsSave.Enabled == true)
                    cmsSave.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cmdClear.PerformClick();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void WagePeriodFrom_TextChanged(object sender, EventArgs e)
        {

        }

        private void WagePeriodTo_TextChanged(object sender, EventArgs e)
        {

        }

        private void PayGroupDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmSalaryDetailsFixedEarnings_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void GVEmpDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            countrecord();
        }
    }
}
