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
using System.Collections.Specialized;
using GeneralAssembly;

namespace PayTrak
{
    public partial class frmEmployeeDetailChange : MetroForm
    {
        string _SQLConStr = string.Empty;
        string _ErrorLogFolder = string.Empty;
        string _ActionLogFolder = string.Empty;
        string _ErrorLogDateFolder = string.Empty;
        string _ActionLogDateFolder = string.Empty;
        const string APPLICATION_NAME = "Employee Detail Change";
        public frmEmployeeDetailChange()
        {
            InitializeComponent();
            try
            {

                //_SQLConStr = Commons.GetConnectionString();
                _SQLConStr = Program.connstring;
            }
            catch(Exception ex)
            {

                servicefunctions.WriteErrorLogToFile(_ErrorLogDateFolder, APPLICATION_NAME, "step1");
            }
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                HybridDictionary hybrid = new HybridDictionary();
                hybrid.Clear();
                hybrid.Add("@OldEmpcode", txtOldEmpCode.Text);
                hybrid.Add("@NewEmpcode", txtNewEmpCode.Text);
                CommonBusinessLogic Commons = new CommonBusinessLogic();
                DataSet dt = Commons.ExecuteDataSetWithResultSPDic("ChangeEmployeeCode", hybrid, _SQLConStr);
                MessageBox.Show(dt.Tables[0].Rows[0][0].ToString());


            }
            catch(Exception ex)
            {
                servicefunctions.WriteErrorLogToFile(_ErrorLogDateFolder, APPLICATION_NAME, ex.Message+ "  "+ex.Source);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmEmployeeDetailChange_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(91)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
