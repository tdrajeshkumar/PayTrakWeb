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
using System.Collections.Specialized;
using MetroFramework.Forms;

namespace PayTrak
{
    public partial class frmRunConfiguration : MetroForm
    {
        CommonBusinessLogic Commons = new CommonBusinessLogic();
        string _SQLConStr = string.Empty;
        public frmRunConfiguration()
        {
            InitializeComponent();
            //_SQLConStr = Commons.GetConnectionString();
            _SQLConStr = Program.connstring;
        }
        public void UpdateLOG(string Message, TextBox txtObj, bool WithNewLine)
        {
            txtObj.Text = txtObj.Text + Message;
            if (WithNewLine == true)
                txtObj.Text = txtObj.Text + "\r\n";

            txtObj.SelectionStart = txtObj.SelectionLength;

            if (string.IsNullOrEmpty(txtObj.Text.Trim()) == false)
            {
                txtObj.SelectionStart = txtObj.Text.Length - 1;
                txtObj.SelectionLength = 0;
                txtObj.ScrollToCaret();
            }


            System.Windows.Forms.Application.DoEvents();
        }
        private void cmdRun_Click(object sender, EventArgs e)
        {
            try
            {
                CommonBusinessLogic cbl = new CommonBusinessLogic();
                HybridDictionary hybrid = new HybridDictionary();

                UpdateLOG("1.Add Column Fixed Component...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@pTableName", "EmpFixedSalaryMaster");
                    Commons.ExecuteWithoutResultSPDic("AddFixedSalaryFields", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("2.Add Column Variable Earning Component...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("AddVariableEarningFields", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }


                UpdateLOG("3.Add Column Variable Dedcution Component...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("AddVariableDeductionFields", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("5.Add Column Variable Others Component...", ActivityLog, false);
                try
                {
                   hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("AddVariableOthersFields", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("6.Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("7.Add Column Fixed Component For Dump...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@pTableName", "EmpFixedSalaryMasterDUMP");
                    Commons.ExecuteWithoutResultSPDic("AddFixedSalaryFieldsDump", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("8.Add Column Variable Earning Component For Dump...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@pComponentTypeId", 1);
                    Commons.ExecuteWithoutResultSPDic("AddVariableEarningFieldsDump", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("9.Add Column Variable dedcution Component For Dump...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@pComponentTypeId", 2);
                    Commons.ExecuteWithoutResultSPDic("AddVariableEarningFieldsDump", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("10.Add Column Variable Other Component For Dump...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                hybrid.Add("@pComponentTypeId", 3);
                Commons.ExecuteWithoutResultSPDic("AddVariableEarningFieldsDump", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("11.Add Column FinalPaysheet Fixed Component...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                    hybrid.Add("@TableName", "FinalPaySheet");
                    Commons.ExecuteWithoutResultSPDic("CreatePaySheetColumnsForFixed", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }


                UpdateLOG("12.Add Column TemporaryPaysheet Fixed Component...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@TableName", "TEMPORARYSALARYPAYSHEET");
                    Commons.ExecuteWithoutResultSPDic("CreatePaySheetColumnsForFixed", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("13.Add Column Paysheet Fixed Component...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@TableName", "PAYSHEET");
                    Commons.ExecuteWithoutResultSPDic("CreatePaySheetColumnsForFixed", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("14.Add Column Paysheet Formula Component...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                    hybrid.Add("@TableName", "FinalPaySheet");
                    Commons.ExecuteWithoutResultSPDic("CreatePaySheetColumnsForFormula", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("14.Add Column TemporaryPaysheet Formula Component...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                    hybrid.Add("@TableName", "TEMPORARYSALARYPAYSHEET");
                    Commons.ExecuteWithoutResultSPDic("CreatePaySheetColumnsForFormula", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }


                UpdateLOG("15.Add Column Paysheet Formula Component...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                hybrid.Add("@TableName", "PAYSHEET");
                Commons.ExecuteWithoutResultSPDic("CreatePaySheetColumnsForFormula", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("16.Add Column FinalPaysheet Variable Component...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@TableName", "FinalPaySheet");
                    Commons.ExecuteWithoutResultSPDic("CreateVariableComponents", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("17.Add Column TemporaryPaysheet Variable Component...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                    hybrid.Add("@TableName", "TEMPORARYSALARYPAYSHEET");
                    Commons.ExecuteWithoutResultSPDic("CreateVariableComponents", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }


                UpdateLOG("18.Add Column Paysheet Variable Component...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                hybrid.Add("@TableName", "PAYSHEET");
                Commons.ExecuteWithoutResultSPDic("CreateVariableComponents", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("19.Create EmployeeView...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("CreateEmployeeCurrentMonthSalaryView", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("20.Add column Tax Adjustment Dump...", ActivityLog, false);
                try
                {
                    hybrid.Clear();               
                     Commons.ExecuteWithoutResultSPDic("AddTaxAdjustmentComponentsToDumpTable", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                //tax 

                UpdateLOG("21.Add column Tax Adjustment...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("AddTaxAdjustmentComponentsToTable", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("22.Update Tax Component master Sequence Order...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                Commons.ExecuteWithoutResultSPDic("SyncTaxComponentSequenceOrder", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }



                UpdateLOG("23.Add column Tax Final Register for Fixed...", ActivityLog, false);
                try
                {

                    hybrid.Clear();
                hybrid.Add("@TableName", "FinalTaxRegister");
                Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxColumnsForFixed]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("24.Add column Tax Temporary Register For Fixed...", ActivityLog, false);
                    try
                    {
                        hybrid.Clear();
                hybrid.Add("@TableName", "TaxRegister");
                Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxColumnsForFixed]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("25.Add column Tax Final Register For Variable and Formula...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@TableName", "FinalTaxRegister");
                    Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxColumnsForFormulaAndVariable]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true); 
                }
                UpdateLOG("26.Add column Tax Temporary Register For Variable and Formula...", ActivityLog, false);
                try
                {
                     hybrid.Clear();
                     hybrid.Add("@TableName", "TaxRegister");
                     Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxColumnsForFormulaAndVariable]", hybrid, _SQLConStr);
                     UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("27.Add column Final TaxRegister...", ActivityLog, false);
                try
                {
                                    hybrid.Clear();
                hybrid.Add("@TableName", "FinalTaxRegister");
                Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxRegisterColumns]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("28.Add column TaxRegister...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@TableName", "TaxRegister");
                    Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxRegisterColumns]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }



                UpdateLOG("29.Add column Final Tax Register Dump...", ActivityLog, false);
                                        try
                                        {
                                            hybrid.Clear();
                hybrid.Add("@TableName", "FinalTaxRegister");
                Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxEntryDumpColumns]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("30.Add column Tax Register Dump...", ActivityLog, false);
                try
                {
                                                hybrid.Clear();
                hybrid.Add("@TableName", "TaxRegister");
                Commons.ExecuteWithoutResultSPDic("[DBO].[CreateTaxEntryDumpColumns]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                //add the field taxDeclProof


                UpdateLOG("31.Add column TaxDeclProof...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("[DBO].[AddTaxDeclProofFields]", hybrid, _SQLConStr);
                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }                       //add the field taxDeclProofDump
                UpdateLOG("Add column TaxDeclProof Dump...", ActivityLog, false);
                                                    try
                                                    {
                                                        hybrid.Clear();
                Commons.ExecuteWithoutResultSPDic("[DBO].[AddTaxDeclProofFieldsDump]", hybrid, _SQLConStr);

                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }

                UpdateLOG("32.Create View For TempFinalPaysheet...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("[DBO].[CreateViewTempFinalPaysheet]", hybrid, _SQLConStr);

                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
                UpdateLOG("33.Create View For TempFinalTaxRegister...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    Commons.ExecuteWithoutResultSPDic("[DBO].[CreateViewTempFinalTAXRegister]", hybrid, _SQLConStr);

                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }
            //    exec[DBO].[AddFixedSalaryFieldsForPFGrossArrear] 'PFGrossArrear'

                UpdateLOG("34.Add Column for PFGrossArrear...", ActivityLog, false);
                try
                {
                    hybrid.Clear();
                    hybrid.Add("@pTableName", "PFGrossArrear");
                    Commons.ExecuteWithoutResultSPDic("[DBO].[AddFixedSalaryFieldsForPFGrossArrear]", hybrid, _SQLConStr);

                    UpdateLOG("Done \r\n", ActivityLog, false);
                }
                catch
                {
                    UpdateLOG("Failed \r\n", ActivityLog, true);
                }





                MessageBox.Show("Configuration Completed");
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void frmRunConfiguration_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close the screen?", "Exit message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.FormOpen = Program.FormOpen.Replace("(80)", "");
                this.Dispose();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void frmRunConfiguration_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
