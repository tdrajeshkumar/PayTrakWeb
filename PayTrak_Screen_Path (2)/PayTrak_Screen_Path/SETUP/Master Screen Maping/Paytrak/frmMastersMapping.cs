using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Newtonsoft.Json;
using PayTrak.BusinessLogic;
using PayTrak.Repository;
using System.IO;
using System.Data.OleDb;
using Excel = Microsoft.Office.Interop.Excel;
using ExcelHandler;
using Newtonsoft;
using PayTrak;
using Validatingdata;
using Paytrak.DataImport;
using System.Reflection;
using System.Globalization;
using System.Net;
using System.Xml.Linq;
using System.Xml;

namespace PayTrak
{
    public partial class frmMastersMapping : Form
    {
        OleDbConnection OleDbcon;

        public frmMastersMapping()
        {
            InitializeComponent();
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }

        private void cmdUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.ShowDialog();

            openFileDialog.Filter = "Excel Files|*.xls;*.xlsx";

            

            if (!string.IsNullOrEmpty(openFileDialog.FileName))

            {

                OleDbcon = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + openFileDialog.FileName + ";Extended Properties=Excel 12.0;");

                OleDbcon.Open();

                DataTable dt = OleDbcon.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                OleDbcon.Close();

                cmbExlsheetname.Items.Clear();

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    String sheetName = dt.Rows[i]["TABLE_NAME"].ToString();

                    sheetName = sheetName.Substring(0, sheetName.Length - 1);

                    cmbExlsheetname.Items.Add(sheetName);

                }

            }
        }

        private void cmbExlsheetname_SelectedIndexChanged(object sender, EventArgs e)
        {
            OleDbDataAdapter oledbDa = new OleDbDataAdapter("Select * from [" + cmbExlsheetname.Text + "$]", OleDbcon);

            DataTable dt = new DataTable();

            oledbDa.Fill(dt);

            grdMasterImport.DataSource = dt;
        }

        private void txtFilePath_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblExlName_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

        }
    }
}
