using System.Collections.Generic;
using PayTrak.Repository;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Configuration;
using System;
using System.Data;
using System.Collections.Specialized;

namespace PayTrak.BusinessLogic
{

    public class DropDownData
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class CommonBusinessLogic
    {
        public List<DropDownData> ConvertJSONToList(string JSonString)
        {
            if (string.IsNullOrEmpty(JSonString) == false)
            {
                JSonString = "[" + JSonString + "]";
                var lst = JsonConvert.DeserializeObject<List<DropDownData>>(JSonString);
                return lst;
            }
            else
            {
                return null;
            }
        }

        public string GetConnectionString()
        {
            string _ConStr = string.Empty;
            try
            {
                _ConStr =  ConfigurationManager.ConnectionStrings["PayRollMainDB"].ToString();
                if (string.IsNullOrEmpty(_ConStr) == true)
                {
                    throw new Exception("Connection string is empty in configuration file.");
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _ConStr;
        }

        public void BindDropDownList(object DropDownControl, string DisplayMember, string ValueMember, string pQueryColumns, string pTableName, string pSQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            ComboBox obj = (ComboBox)DropDownControl;

            string[] COLS = SplitColumnsListWithAliseName(pQueryColumns);//         SplitColumnsList(pQueryColumns);
            //
            string JSONString = repo.GetDBRecordList(COLS, pQueryColumns, pTableName, pSQLConnectionString);
            //
            var DropDownValues = ConvertJSONToList(JSONString);
            //
            obj.DataSource = DropDownValues;
            obj.DisplayMember = DisplayMember;
            obj.ValueMember = ValueMember;
        }

        public void BindDropDownListWithCondition(object DropDownControl, string DisplayMember, string ValueMember, string pQueryColumns, string pTableName,string Conditionstring, string pSQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            
            ComboBox obj = (ComboBox)DropDownControl;

            string[] COLS = SplitColumnsList(pQueryColumns);
            //
            string JSONString = repo.GetDBRecordListWithCondition(COLS, pQueryColumns, pTableName,Conditionstring, pSQLConnectionString);
            //
            var DropDownValues = ConvertJSONToList(JSONString);
            //
            obj.DataSource = DropDownValues;
            obj.DisplayMember = DisplayMember;
            obj.ValueMember = ValueMember;
            obj.BeginUpdate();
        }

        public void BindDropDownList(object DropDownControl, string DisplayMember, string ValueMember, string JSONString)
        {
            ComboBox obj = (ComboBox)DropDownControl;
            var DropDownValues = ConvertJSONToList(JSONString);
            obj.DataSource = DropDownValues;
            obj.DisplayMember = DisplayMember;
            obj.ValueMember = ValueMember;
        }
        public void BindListBox(object DropDownControl, string DisplayMember, string ValueMember, string pQueryColumns, string pTableName, string pSQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            ListBox obj = (ListBox)DropDownControl;

            string[] COLS = SplitColumnsList(pQueryColumns);
            //
            string JSONString = repo.GetDBRecordList(COLS, pQueryColumns, pTableName, pSQLConnectionString);
            //
            var DropDownValues = ConvertJSONToList(JSONString);
            //
            obj.DataSource = DropDownValues;
            obj.DisplayMember = DisplayMember;
            obj.ValueMember = ValueMember;
        }


        
        public string[] SplitColumnsList(string pQueryColumns)
        {
            if (string.IsNullOrEmpty(pQueryColumns) == false)
            {
                return pQueryColumns.Split(',');
            }
            else
            {
                return null;
            }
        }

        public void ExcuteStringInSql(string StrVal, string pSQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            repo.ExecuteString(StrVal, pSQLConnectionString);
        }
        public int ExecuteStringRetrunCount(string StrVal, string pSQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            return repo.ExecuteStringRetrunCount(StrVal, pSQLConnectionString);
        }
        public void BindListBoxWithCondition(object DropDownControl, string DisplayMember, string ValueMember, string pQueryColumns, string pTableName, string Conditionstring, string pSQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            ListBox obj = (ListBox)DropDownControl;

            string[] COLS = SplitColumnsList(pQueryColumns);
            //
            string JSONString = repo.GetDBRecordListWithCondition(COLS, pQueryColumns, pTableName, Conditionstring, pSQLConnectionString);
            //
            var DropDownValues = ConvertJSONToList(JSONString);
            //
            obj.DataSource = DropDownValues;
            obj.DisplayMember = DisplayMember;
            obj.ValueMember = ValueMember;
        }
        public List<CommonMasterModel> getCommonMasterData(string TableName,string _SQLConStr)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.getCommonMasterData(TableName,_SQLConStr);
        }
        public CommonMasterModel SearchByMastersShortName(string TableName, string pDescription, string pSQLConString)
        {
            CommonRepository _LMR_ = new CommonRepository();
            return _LMR_.SearchByMastersShortName(TableName,pDescription, pSQLConString);
        }
        public void InsertIntoMaster(string TableName,CommonMasterModel model, string _SQLConStr)
        {
            CommonRepository repo = new CommonRepository();
            repo.InsertIntoDatabase(TableName,model, _SQLConStr);
        }


        public void UpdateRecordInvalidMasterColumn(string TableName, string ColumnName, string Condition, string Connectionstring)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            _CMMREPO_.UpdateRecordInvalidMasterColumn(TableName, ColumnName, Condition, Connectionstring);
        }

        public void UpdateIntoMaster(string TableName, CommonMasterModel model, string _SQLConStr)
        {
            CommonRepository repo = new CommonRepository();
            repo.UpdateInToDatabase(TableName,model, _SQLConStr);
        }
        //Commeted by sethu as Name Split
        public string[] SplitColumnsListWithAliseName(string pQueryColumns)
        {
            if (string.IsNullOrEmpty(pQueryColumns) == false)
            {
                var oSpilt = pQueryColumns.Split(',');
                if (oSpilt[1].Contains(" AS "))
                {
                    var Split2 = oSpilt[1].Split(new[] { "AS" }, StringSplitOptions.None);
                    oSpilt[1]= Split2[1].Trim();
                }

                return oSpilt; 
            }
            else
            {
                return null;
            }
        }
        public DataTable getDataTableRecord(string TableName, string Columnname, string condition, string SQLConnectionString)
        {

            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.getDataTableRecord(TableName, Columnname, condition, SQLConnectionString);
        }

        public void getDataTableRecorddropdown(object DropDownControl,string TableName, string Columnname, string condition, string SQLConnectionString)
        {

            CommonRepository _CMMREPO_ = new CommonRepository();
            DataTable DT= _CMMREPO_.getDataTableRecord(TableName, Columnname, condition, SQLConnectionString);
            ComboBox obj = (ComboBox)DropDownControl;
            obj.DataSource = DT;
            obj.DisplayMember = "Name";
            obj.ValueMember = "Id";

        }

        public DataSet getDataSetRecord(string Querystr,string SQLConnectionString)
        {

            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.getDataSetRecord(Querystr, SQLConnectionString);
        }


        public DataTable StringgetDataTableRecord(string Querystr, string SQLConnectionString)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.StringgetDataTableRecord(Querystr, SQLConnectionString);
        }



        //public void DataSetRecorddropdown((object DropDownControl,string Querystr, string SQLConnectionString)
        //{

        //    CommonRepository _CMMREPO_ = new CommonRepository();
        //    return _CMMREPO_.getDataSetRecord(Querystr, SQLConnectionString);
        //}

        //delete Data from dump tables For Duplicate
        public void DeleteRecordFromDumptable(string Tablename,string Columnname,string ipaddress, string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            _CMMREPO_.DeleteRecordFromDumpTable(Tablename, Columnname,ipaddress, sqlconnection);
        }
        public void DeleteRecordFromDumptableWithCondition(string Tablename, string Columnname,string Condition, string ipaddress, string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            _CMMREPO_.DeleteRecordFromDumpTablewithCondition(Tablename, Columnname,Condition,ipaddress, sqlconnection);
        }
        public void ExecuteWithoutResultSP(string SPName,int Comptype,string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            _CMMREPO_.ExecuteWithoutResultSP( SPName,  Comptype, sqlconnection);
        }
        public void ExecuteWithoutResultSPDic(string SPName, HybridDictionary hybrid , string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            _CMMREPO_.ExecuteWithoutResultSPDic(SPName, hybrid, sqlconnection);
        }
        public void UpdateIsProcessedIdDumpTable(string ConditionString,string TableName,string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            _CMMREPO_.UpdateProcessedIdFromDumpTable(ConditionString, TableName, sqlconnection);
        }
        public void InsertIntoSingleColumnHeader(PaysheetHeadersModel model, string _SQLConStr)
        {
            CommonRepository _CMR_ = new CommonRepository();
            _CMR_.InsertIntoSingleColumnHeader(model, _SQLConStr);
        }
        public void UpdateIntoColumnHeader(List<PaysheetHeadersModel> model, string _SQLConStr)
        {
            CommonRepository _CMR_ = new CommonRepository();
            _CMR_.UpdateIntoSingleColumnHeader(model, _SQLConStr);
        }
        public void InsertAndUpdate(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            CommonRepository repo = new CommonRepository();
            repo.InsertAndUpdate(TempDt, columnname, TableName, Connectionstring);
        }
        public void InsertAndUpdateRentDecl(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            CommonRepository repo = new CommonRepository();
            repo.InsertAndUpdateRentDecl(TempDt, columnname, TableName, Connectionstring);
        }
        public void InsertAndUpdateRentProof(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            CommonRepository repo = new CommonRepository();
            repo.InsertAndUpdateRentProof(TempDt, columnname, TableName, Connectionstring);
        }
        public DataTable ExecuteWithResultSPDic(string SPName, HybridDictionary hybrid, string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.ExecuteWithResultSPDic(SPName, hybrid, sqlconnection);
        }

        public void InsertAndUpdateReimburesement(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            CommonRepository repo = new CommonRepository();
            repo.InsertAndUpdateReimbursement(TempDt, columnname, TableName, Connectionstring);


        }

        public void InsertEmployee(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            CommonRepository repo = new CommonRepository();
            repo.InsertEmployee(TempDt, columnname, TableName, Connectionstring);
        }

        public DataSet ExecuteDataSetWithResultSPDic(string SPName, HybridDictionary hybrid, string sqlconnection)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.ExecuteDataSetWithResultSPDic(SPName, hybrid, sqlconnection);
        }

        public void excutestring(string qry , string ConStringSettings  )
        {
            CommonRepository _cc = new CommonRepository();
            _cc.ExecuteString(qry, ConStringSettings);
        }


        public string  BackUpDatabase(string BackUpLocation, string BackUpFileName, string DatabaseName, string ServerName,string connectionstring)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
           return _CMMREPO_.BackupDatabase(BackUpLocation, BackUpFileName, DatabaseName, ServerName,connectionstring);
        }
        
             public string BackupDatabaseClient(string types,string BackUpLocation, string BackUpFileName, string DatabaseName, string ServerName, string connectionstring)
        {
            CommonRepository _CMMREPO_ = new CommonRepository();
            return _CMMREPO_.BackupDatabaseClient(types,BackUpLocation, BackUpFileName, DatabaseName, ServerName, connectionstring);
        }


    }
}
