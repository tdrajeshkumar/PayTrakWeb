using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Specialized;
using System.Collections;
using GeneralAssembly;


namespace PayTrak.Repository
{
    public class CommonRepository
    {

        string _ErrorLogFolder = string.Empty;
        string _ActionLogFolder = string.Empty;
        string _ErrorLogDateFolder = string.Empty;
        string _ActionLogDateFolder = string.Empty;
        const string APPLICATION_NAME = "Common Repo";
        public string GetDBRecordList(string[] COLS, string pQueryColumns, string pTableName, string pSQLConnectionString)
        {
            string _QryStr = string.Empty;
            string _RetValue = string.Empty;
            StringBuilder JSONString = new StringBuilder();
            StringBuilder JSONCols = new StringBuilder();

            SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);

            _QryStr = string.Format("select {0} from {1}", pQueryColumns, pTableName);

            using (SqlCommand _CMD_ = new SqlCommand(_QryStr))
            {
                _CMD_.Connection = pSQLCON;
                _CMD_.CommandTimeout = 3;
                _CMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _CMD_.ExecuteReader();

                if (_DR_.HasRows == false)
                {
                    return string.Empty;
                }
                else
                {
                    while (_DR_.Read())
                    {
                        if (JSONString.Length > 0)
                            JSONString.Append("},{");
                        else
                            JSONString.Append("{");

                        for (int i = 0; i < COLS.Length; i += 1)
                        {
                            if (JSONCols.Length > 0)
                                JSONCols.Append(",");

                            JSONCols.Append(string.Format("\"{0}\":\"{1}\"", COLS[i].Trim(), _DR_[COLS[i]]));
                        }

                        JSONString.Append(JSONCols);
                        JSONCols.Clear();
                    }

                    if (JSONString.Length > 0)
                        JSONString.Append("}");

                }
            }

            return JSONString.ToString();
        }

        public string GetDBRecordListWithCondition(string[] COLS, string pQueryColumns, string pTableName, string Conditionstring, string pSQLConnectionString)
        {
            string _QryStr = string.Empty;
            string _RetValue = string.Empty;
            StringBuilder JSONString = new StringBuilder();
            StringBuilder JSONCols = new StringBuilder();

            SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);

            _QryStr = string.Format("select {0} from {1} where {2}", pQueryColumns, pTableName, Conditionstring);

            using (SqlCommand _CMD_ = new SqlCommand(_QryStr))
            {
                _CMD_.Connection = pSQLCON;
                _CMD_.CommandTimeout = 3;
                _CMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _CMD_.ExecuteReader();

                if (_DR_.HasRows == false)
                {
                    return string.Empty;
                }
                else
                {
                    while (_DR_.Read())
                    {
                        if (JSONString.Length > 0)
                            JSONString.Append("},{");
                        else
                            JSONString.Append("{");

                        for (int i = 0; i < COLS.Length; i += 1)
                        {
                            if (JSONCols.Length > 0)
                                JSONCols.Append(",");

                            JSONCols.Append(string.Format("\"{0}\":\"{1}\"", COLS[i], _DR_[COLS[i]]));
                        }

                        JSONString.Append(JSONCols);
                        JSONCols.Clear();
                    }

                    if (JSONString.Length > 0)
                        JSONString.Append("}");

                }
            }

            return JSONString.ToString();
        }


        public SqlConnection OpenSQLConnection(string pConStr)
        {
            try
            {
                SqlConnection _SQLCON_ = new SqlConnection(pConStr);
                _SQLCON_.Open();
                return _SQLCON_;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public void ExecuteString(string Qurerystr, string pSQLConnectionString)
        {
            try
            {
                SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);
                SqlCommand cmd = new SqlCommand(Qurerystr, pSQLCON);
                cmd.ExecuteNonQuery();
                pSQLCON.Close();
            }catch(Exception ex)
            {
                throw ex;
            }
        }
        public int ExecuteStringRetrunCount(string Qurerystr, string pSQLConnectionString)
        {
            int value = 0;
            SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);
            SqlCommand cmd = new SqlCommand(Qurerystr, pSQLCON);
            value= (Int32)cmd.ExecuteScalar();
            pSQLCON.Close();
            return value;
        }
        public List<CommonMasterModel> getCommonMasterData(string TableName, string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            string _QryStr_ = string.Empty;
            List<CommonMasterModel> _CMM_ = new List<CommonMasterModel>();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id,ShortName,Name from " + TableName;

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {

                    while (_DR_.Read())
                    {
                        _CMM_.Add(new CommonMasterModel
                        {
                            Id = Convert.ToInt32(_DR_["Id"]),
                            ShortName = _DR_["ShortName"].ToString(),
                            Name = _DR_["Name"].ToString(),
                        });
                    }
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                _DR_.Close();
                _DR_ = null;

                return _CMM_;
            }
        }
        public CommonMasterModel SearchByMastersShortName(string TableName, string pDescription, string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            CommonMasterModel _SMM_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id, Name, ShortName from " + TableName + " where Name like '" + pDescription + "'";

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _SMM_ = new CommonMasterModel();
                    _SMM_.ShortName = _DR_["ShortName"].ToString();
                    _SMM_.Name = _DR_["Name"].ToString();
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _SMM_;
            }

        }
        public void InsertIntoDatabase(string TableName, CommonMasterModel model, string SQLConnectionString)
        {
            int MaxId = 0;
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
            using (SqlTransaction TRANS = _SQLCON_.BeginTransaction())
            {
                using (SqlCommand _CMD_ = new SqlCommand())
                {
                    _CMD_.Transaction = TRANS;
                    _CMD_.CommandTimeout = 3;
                    _CMD_.CommandType = System.Data.CommandType.Text;
                    _CMD_.Connection = _SQLCON_;

                    try
                    {
                        //
                        InsertIntoMaster(TableName, model, _CMD_);
                        //
                        MaxId = GetId(TableName, model, _CMD_);

                        //
                        if (MaxId == 0)
                            throw new ApplicationException("Could not get value of maxid.");

                        //
                        model.Id = MaxId;
                        //

                        //
                        TRANS.Commit();
                    }
                    catch (Exception err)
                    {
                        Console.WriteLine(err.Message);
                        TRANS.Rollback();
                        throw;
                    }
                }
            }
        }
        public void InsertIntoMaster(string TableName, CommonMasterModel model, SqlCommand _SQLCMD_)
        {
            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter ShortName = new SqlParameter("@ShortName", System.Data.SqlDbType.Char, 10);

            _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(ShortName);

            string InsertString = "INSERT INTO [DBO]." + TableName + " ([Name],[ShortName]) VALUES (@Name,@ShortName)";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@ShortName"].Value = model.ShortName;
            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
        public void UpdateInToDatabase(string TableName, CommonMasterModel model, string SQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
            using (SqlTransaction TRANS = _SQLCON_.BeginTransaction())
            {
                using (SqlCommand _CMD_ = new SqlCommand())
                {
                    _CMD_.Transaction = TRANS;
                    _CMD_.CommandTimeout = 3;
                    _CMD_.CommandType = System.Data.CommandType.Text;
                    _CMD_.Connection = _SQLCON_;

                    try
                    {
                        //
                        UpdateIntoMaster(TableName, model, _CMD_);
                        //

                        //
                        TRANS.Commit();
                    }
                    catch (Exception err)
                    {
                        Console.WriteLine(err.Message);
                        TRANS.Rollback();
                        throw;
                    }
                }
            }
        }

        private void UpdateIntoMaster(string TableName, CommonMasterModel model, SqlCommand _SQLCMD_)
        {
            CommonRepository repo = new CommonRepository();

            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter ShortName = new SqlParameter("@ShortName", System.Data.SqlDbType.Char, 10);

            _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(ShortName);

            string UpdateString = "UPDATE [DBO]." + TableName + " SET [Name] = @Name, [ShortName] = @ShortName WHERE ShortName = @ShortName ";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@ShortName"].Value = model.ShortName;

            _SQLCMD_.CommandText = UpdateString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }

        public void UpdateProcessedIdFromDumpTable(string Conditionstring, string Tablename, string SQLConnectionString)
        {
            try
            {
                string Querystr = string.Format("Update {0} set IsProcessed=1 where Id in ({1})", Tablename, Conditionstring);
                SqlConnection pSQLCON = OpenSQLConnection(SQLConnectionString);
                SqlCommand cmd = new SqlCommand(Querystr, pSQLCON);
                cmd.ExecuteNonQuery();
                pSQLCON.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private int GetId(string TableName, CommonMasterModel model, SqlCommand _SQLCMD_)
        {
            int MaxId = 0;
            _SQLCMD_.CommandText = "SELECT TOP 1 Id FROM [DBO]." + TableName + " WHERE Name = @Name and ShortName = @ShortName";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@ShortName"].Value = model.ShortName;
            SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

            try
            {
                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    MaxId = Convert.ToInt16(_DR_["Id"]);
                }
                else
                {
                    MaxId = 0;
                }

                return MaxId;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (_DR_ != null)
                    _DR_.Close();
            }

        }

        public DataTable getDataTableRecord(string TableName, string Columnname, string condition, string SQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
            string SqlString = string.Format("SELECT {0} FROM {1} WHERE {2}", Columnname, TableName, condition);
            SqlDataAdapter sda = new SqlDataAdapter(SqlString, _SQLCON_);
            DataTable dt = new DataTable();
            try
            {

                sda.Fill(dt);
            }
            catch (Exception EX)
            {
                throw new ApplicationException(EX.ToString());
            }
            finally
            {
                _SQLCON_.Close();
            }
            return dt;
        }


        public DataTable StringgetDataTableRecord(string Qrystring, string SQLConnectionString)
        {
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
            string SqlString = Qrystring;
            SqlDataAdapter sda = new SqlDataAdapter(SqlString, _SQLCON_);
            DataTable dt = new DataTable();
            try
            {

                sda.Fill(dt);
            }
            catch (Exception EX)
            {
                throw new ApplicationException(EX.ToString());
            }
            finally
            {
                _SQLCON_.Close();
            }
            return dt;
        }





        public DataSet getDataSetRecord(string QueryStr, string SQLConnectionString)
        {
            try
            {
                CommonRepository repo = new CommonRepository();
                SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
                SqlDataAdapter sda = new SqlDataAdapter(QueryStr, _SQLCON_);
                DataSet DSRecord = new DataSet();
                try
                {
                    sda.Fill(DSRecord);
                }
                catch (Exception EX)
                {
                    throw new ApplicationException(EX.ToString());
                }
                finally
                {
                    _SQLCON_.Close();
                }
                return DSRecord;
            }
            catch(Exception ex)
            {
                throw new ApplicationException(ex.ToString());
            }
        }

        public void DeleteRecordFromDumpTable(string Tablename, string ColumnName,string ipaddress, string pSQLConnectionString)
        {
            string Querystr = string.Format("Delete from {0} where Isprocessed = 'NotProcess'and ipaddress='{2}'  and  id not in (" +
                                           "select  min(id) as Id From {0}  where Isprocessed = 'NotProcess' and  IPAddress='{2}'  group by {1})", Tablename, ColumnName,ipaddress);
            SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);
            SqlCommand cmd = new SqlCommand(Querystr, pSQLCON);
            cmd.ExecuteNonQuery();
            pSQLCON.Close();
        }

        public void DeleteRecordFromDumpTablewithCondition(string Tablename, string ColumnName,string Condition, string ipaddress, string pSQLConnectionString)
        {
            string Querystr = string.Format("Delete from {0} where {3} Isprocessed = 'NotProcess'and ipaddress='{2}'  and  id not in (" +
                                           "select  min(id) as Id From {0}  where {3} Isprocessed = 'NotProcess' and  IPAddress='{2}'  group by {1})", Tablename, ColumnName, ipaddress,Condition);
            SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);
            SqlCommand cmd = new SqlCommand(Querystr, pSQLCON);
            cmd.ExecuteNonQuery();
            pSQLCON.Close();
        }

        public void ExecuteWithoutResultSPDic(string SpName, HybridDictionary hybrid, string pSQLConnectionString)
        {

            try
            {
                SqlParameter sqlParam = null;
                using (SqlConnection con = new SqlConnection(pSQLConnectionString))
                {
                    
                    using (SqlCommand cmd = new SqlCommand(SpName, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (hybrid != null)
                        {
                            if (hybrid.Count > 0) // ----- Means Parameters Present
                            {
                                foreach (DictionaryEntry item in hybrid)
                                {
                                    sqlParam = new SqlParameter();
                                    sqlParam.ParameterName = item.Key.ToString();
                                    sqlParam.Value = item.Value;
                                    cmd.Parameters.Add(sqlParam);
                                    sqlParam = null;
                                }

                            }
                        }
                        // cmd.Parameters.Add("@pComponentTypeId", SqlDbType.VarChar).Value = Comptype;


                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public void ExecuteWithoutResultSP(string SpName, int Comptype, string pSQLConnectionString)
        {



            using (SqlConnection con = new SqlConnection(pSQLConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(SpName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@pComponentTypeId", SqlDbType.VarChar).Value = Comptype;


                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        public void InsertIntoSingleColumnHeader(PaysheetHeadersModel model, string SQLConnectionString)
        {
      
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
            using (SqlTransaction TRANS = _SQLCON_.BeginTransaction())
            {
                using (SqlCommand _CMD_ = new SqlCommand())
                {
                    _CMD_.Transaction = TRANS;
                    _CMD_.CommandTimeout = 3;
                    _CMD_.CommandType = System.Data.CommandType.Text;
                    _CMD_.Connection = _SQLCON_;

                    try
                    {
                        //
                        InsertIntoSingleColumnHeader(model, _CMD_);

                        TRANS.Commit();
                    }
                    catch (Exception err)
                    {
                        Console.WriteLine(err.Message);
                        TRANS.Rollback();
                        throw;
                    }
                }
            }
        }
        public void UpdateIntoSingleColumnHeader(List<PaysheetHeadersModel> model, string SQLConnectionString)
        {
            int MaxId = 0;
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(SQLConnectionString);
            using (SqlTransaction TRANS = _SQLCON_.BeginTransaction())
            {
                using (SqlCommand _CMD_ = new SqlCommand())
                {
                    _CMD_.Transaction = TRANS;
                    _CMD_.CommandTimeout = 3;
                    _CMD_.CommandType = System.Data.CommandType.Text;
                    _CMD_.Connection = _SQLCON_;

                    try
                    {
                        //
                        foreach (var m in model)
                        {
                            _CMD_.Parameters.Clear();
                            UpdateIntoColumnHeader(m, _CMD_);
                        }
                        TRANS.Commit();
                    }
                    catch (Exception err)
                    {
                        Console.WriteLine(err.Message);
                        TRANS.Rollback();
                        throw;
                    }
                }
            }
        }

        public void InsertIntoSingleColumnHeader(PaysheetHeadersModel model, SqlCommand _SQLCMD_)
        {
            SqlParameter ColumnName = new SqlParameter("@ColumnName", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter PayGroupId = new SqlParameter("@PayGroupId", System.Data.SqlDbType.Int);
            SqlParameter SequenceNo = new SqlParameter("@SequenceNo", System.Data.SqlDbType.Int);
            SqlParameter IsRequired = new SqlParameter("@IsRequired", System.Data.SqlDbType.Bit);
            SqlParameter CreatedBy = new SqlParameter("@CreatedBy", System.Data.SqlDbType.NVarChar, 20);
            SqlParameter CreatedOn = new SqlParameter("@CreatedOn", System.Data.SqlDbType.DateTime, 30);


            _SQLCMD_.Parameters.Add(ColumnName);
            _SQLCMD_.Parameters.Add(PayGroupId);
            _SQLCMD_.Parameters.Add(SequenceNo);
            _SQLCMD_.Parameters.Add(IsRequired);
            _SQLCMD_.Parameters.Add(CreatedBy);
            _SQLCMD_.Parameters.Add(CreatedOn);

            string InsertString = "INSERT INTO [DBO].[PaySheetHeaderSettingMaster] ([PayGroupId],[ColumnName],[SequenceNo],[IsRequired],[CreatedBy],[CreatedOn]) VALUES (@PayGroupId,@ColumnName,@SequenceNo,@IsRequired,@CreatedBy,@CreatedOn)";

            

            _SQLCMD_.Parameters["@PayGroupId"].Value = model.PayGroupId;
            _SQLCMD_.Parameters["@ColumnName"].Value = model.ColumnName;
            _SQLCMD_.Parameters["@SequenceNo"].Value = model.SequenceNo;
            _SQLCMD_.Parameters["@IsRequired"].Value = model.IsRequired;
            _SQLCMD_.Parameters["@CreatedOn"].Value = DateTime.Now;
            _SQLCMD_.Parameters["@CreatedBy"].Value = "-";
            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
        public  void UpdateIntoColumnHeader(PaysheetHeadersModel model, SqlCommand _SQLCMD_)
        {
            SqlParameter ColumnName = new SqlParameter("@ColumnName", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter PayGroupId = new SqlParameter("@PayGroupId", System.Data.SqlDbType.Int);
            SqlParameter SequenceNo = new SqlParameter("@SequenceNo", System.Data.SqlDbType.Int);
            SqlParameter IsRequired = new SqlParameter("@IsRequired", System.Data.SqlDbType.Bit);
            SqlParameter CreatedBy = new SqlParameter("@CreatedBy", System.Data.SqlDbType.NVarChar, 20);
            SqlParameter CreatedOn = new SqlParameter("@CreatedOn", System.Data.SqlDbType.DateTime, 30);

            _SQLCMD_.Parameters.Add(ColumnName);
            _SQLCMD_.Parameters.Add(PayGroupId);
            _SQLCMD_.Parameters.Add(SequenceNo);
            _SQLCMD_.Parameters.Add(IsRequired);
            _SQLCMD_.Parameters.Add(CreatedBy);
            _SQLCMD_.Parameters.Add(CreatedOn);

            string InsertString = "UPDATE [DBO].[PaySheetHeaderSettingMaster] set SequenceNo = @SequenceNo, IsRequired=@IsRequired where PayGroupId = @PayGroupId and ColumnName = @ColumnName";
            
            _SQLCMD_.Parameters["@PayGroupId"].Value = model.PayGroupId;
            _SQLCMD_.Parameters["@ColumnName"].Value = model.ColumnName;
            _SQLCMD_.Parameters["@SequenceNo"].Value = model.SequenceNo;
            _SQLCMD_.Parameters["@IsRequired"].Value = model.IsRequired;
            _SQLCMD_.Parameters["@CreatedOn"].Value = DateTime.Now;
            _SQLCMD_.Parameters["@CreatedBy"].Value = "-";
            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }



        public void UpdateRecordInvalidMasterColumn(string TableName, string ColumnName, string Condition, string Connectionstring)
        {
            string Querystr = string.Format("Update {0} set {1}=0 where {2}", TableName, ColumnName, Condition);
            SqlConnection pSQLCON = OpenSQLConnection(Connectionstring);
            SqlCommand cmd = new SqlCommand(Querystr, pSQLCON);
            cmd.ExecuteNonQuery();
            pSQLCON.Close();


        }

        public DataTable ExecuteWithResultSPDic(string SpName, HybridDictionary hybrid, string pSQLConnectionString)
        {

            try
            {
                SqlParameter sqlParam = null;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(pSQLConnectionString))
                {
           
                    using (SqlCommand cmd = new SqlCommand(SpName, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (hybrid != null)
                        {
                            if (hybrid.Count > 0) // ----- Means Parameters Present
                            {
                                foreach (DictionaryEntry item in hybrid)
                                {
                                    sqlParam = new SqlParameter();
                                    sqlParam.ParameterName = item.Key.ToString();
                                    sqlParam.Value = item.Value;
                                    cmd.Parameters.Add(sqlParam);
                                    sqlParam = null;
                                }

                            }
                        }
                        con.Open();
                        // cmd.Parameters.Add("@pComponentTypeId", SqlDbType.VarChar).Value = Comptype;
                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = cmd;
                        da.Fill(dt);


                        //cmd.ExecuteNonQuery();
                        con.Close();
                        return dt;
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertAndUpdate(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            string Executeqry = string.Empty;
            string[] columnarray = columnname.Split(',');
            string conditionqry = string.Empty;

            foreach (DataRow row in TempDt.Rows)
            {
                try
                {
                    string strqry = string.Format("Select Count(Empcode) from {0} where Empcode='{1}' and WageDateFrom='{2}' and WageDateTo='{3}' ", TableName, row["EmpCode"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString());
                    if (ExecuteStringRetrunCount(strqry, Connectionstring) > 0)
                    {
                        conditionqry = string.Format("where Empcode='{0}' and WageDateFrom='{1}' and WageDateTo='{2}' ", row["EmpCode"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString());
                        Executeqry = "Update " + TableName + " Set ";
                        string valstr = string.Empty;
                        int i = 0;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += columnarray[i] + "=\'" + item.ToString() + "\',";
                            i++;
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + conditionqry;
                        ExecuteString(Executeqry, Connectionstring);
                    }
                    else
                    {
                        Executeqry = "Insert Into " + TableName + "(" + columnname + ") Values(";
                        string valstr = string.Empty;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += "\'" + item.ToString() + "\',";
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + ")";
                        ExecuteString(Executeqry, Connectionstring);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }
        public void InsertAndUpdateRentProof(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            string Executeqry = string.Empty;
            string[] columnarray = columnname.Split(',');
            string conditionqry = string.Empty;

            foreach (DataRow row in TempDt.Rows)
            {
                try
                {
                    string strqry = string.Format("Select Count(Empcode) from {0} where Empcode='{1}' and WageDateFrom='{2}' and WageDateTo='{3}' and DeclProof='P' ", TableName, row["EmpCode"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString());
                    if (ExecuteStringRetrunCount(strqry, Connectionstring) > 0)
                    {
                        conditionqry = string.Format("where Empcode='{0}' and WageDateFrom='{1}' and WageDateTo='{2}' and DeclProof='P'", row["EmpCode"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString());
                        Executeqry = "Update " + TableName + " Set ";
                        string valstr = string.Empty;
                        int i = 0;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += columnarray[i] + "=\'" + item.ToString() + "\',";
                            i++;
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + conditionqry;
                        ExecuteString(Executeqry, Connectionstring);
                    }
                    else
                    {
                        Executeqry = "Insert Into " + TableName + "(" + columnname + ") Values(";
                        string valstr = string.Empty;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += "\'" + item.ToString() + "\',";
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + ")";
                        ExecuteString(Executeqry, Connectionstring);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }


        }
        public void InsertAndUpdateRentDecl(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            string Executeqry = string.Empty;
            string[] columnarray = columnname.Split(',');
            string conditionqry = string.Empty;

            foreach (DataRow row in TempDt.Rows)
            {
                try
                {
                    string strqry = string.Format("Select Count(Empcode) from {0} where Empcode='{1}' and WageDateFrom='{2}' and WageDateTo='{3}' and DeclProof='D' ", TableName, row["EmpCode"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString());
                    if (ExecuteStringRetrunCount(strqry, Connectionstring) > 0)
                    {
                        conditionqry = string.Format("where Empcode='{0}' and WageDateFrom='{1}' and WageDateTo='{2}' and DeclProof='D'", row["EmpCode"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString());
                        Executeqry = "Update " + TableName + " Set ";
                        string valstr = string.Empty;
                        int i = 0;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += columnarray[i] + "=\'" + item.ToString() + "\',";
                            i++;
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + conditionqry;
                        ExecuteString(Executeqry, Connectionstring);
                    }
                    else
                    {
                        Executeqry = "Insert Into " + TableName + "(" + columnname + ") Values(";
                        string valstr = string.Empty;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += "\'" + item.ToString() + "\',";
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + ")";
                        ExecuteString(Executeqry, Connectionstring);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }


        }




        public void InsertAndUpdateReimbursement(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            string Executeqry = string.Empty;
            string[] columnarray = columnname.Split(',');
            string conditionqry = string.Empty;

            foreach (DataRow row in TempDt.Rows)
            {
                try
                {

                    string strqry = string.Format("Select Count(Emp_code) from {0} where Emp_code='{1}' and WageDateFrom='{2}' and WageDateTo='{3}' and Reimbursement_TypeId={4}  ", TableName, row["Emp_Code"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString(), row["Reimbursement_TypeId"].ToString());
                    if (ExecuteStringRetrunCount(strqry, Connectionstring) > 0)
                    {
                        conditionqry = string.Format("where Emp_Code='{0}' and WageDateFrom='{1}' and WageDateTo='{2}' and Reimbursement_TypeId={3} ", row["Emp_Code"].ToString(), row["WageDateFrom"].ToString(), row["WageDateTo"].ToString(), row["Reimbursement_TypeId"].ToString());
                        Executeqry = "Update " + TableName + " Set ";
                        string valstr = string.Empty;
                        int i = 0;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += columnarray[i] + "=\'" + item.ToString() + "\',";
                            i++;
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + conditionqry;
                        ExecuteString(Executeqry, Connectionstring);
                    }
                    else
                    {
                        Executeqry = "Insert Into " + TableName + "(" + columnname + ") Values(";
                        string valstr = string.Empty;
                        foreach (var item in row.ItemArray)
                        {
                            valstr += "\'" + item.ToString() + "\',";
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + ")";
                        ExecuteString(Executeqry, Connectionstring);
                    }
                }
                catch (Exception ex)
                { throw ex;
                   
                }
            }
        }

        public void InsertEmployee(DataTable TempDt, string columnname, string TableName, string Connectionstring)
        {
            try
            {
                string Executeqry = string.Empty;
                string[] columnarray = columnname.Split(',');
                string conditionqry = string.Empty;

                foreach (DataRow row in TempDt.Rows)
                {
                    try
                    {
                        Executeqry = "Insert Into " + TableName + "(" + columnname + ") Values(";
                        string valstr = string.Empty;
                        foreach (var item in row.ItemArray)
                        {
                            if (item.ToString().Length > 0)
                                valstr += "\'" + item.ToString() + "\',";
                            else
                                valstr += "NULL,";
                        }
                        valstr = valstr.TrimEnd(',');
                        Executeqry = Executeqry + valstr + ")";
                        ExecuteString(Executeqry, Connectionstring);

                    }
                    catch (Exception ex)
                    {
                        servicefunctions.WriteErrorLogToFile(_ErrorLogDateFolder, APPLICATION_NAME, ex.StackTrace);
                    }

                }
            }catch(Exception ex)
            {
                throw ex;
            }

        }
        public DataSet ExecuteDataSetWithResultSPDic(string SpName, HybridDictionary hybrid, string pSQLConnectionString)
        {

            try
            {
                SqlParameter sqlParam = null;
                DataSet dt = new DataSet();
                using (SqlConnection con = new SqlConnection(pSQLConnectionString))
                {

                    using (SqlCommand cmd = new SqlCommand(SpName, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (hybrid != null)
                        {
                            if (hybrid.Count > 0) // ----- Means Parameters Present
                            {
                                foreach (DictionaryEntry item in hybrid)
                                {
                                    sqlParam = new SqlParameter();
                                    sqlParam.ParameterName = item.Key.ToString();
                                    sqlParam.Value = item.Value;
                                    cmd.Parameters.Add(sqlParam);
                                    sqlParam = null;
                                }

                            }
                        }
                        con.Open();
                        // cmd.Parameters.Add("@pComponentTypeId", SqlDbType.VarChar).Value = Comptype;
                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = cmd;
                        da.Fill(dt);


                        //cmd.ExecuteNonQuery();
                        con.Close();
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string  BackupDatabase(string BackUpLocation, string BackUpFileName, string DatabaseName, string ServerName,string connectionstring)
        {
            string issue = string.Empty;
            string svr = connectionstring;
            SqlConnection cnBk = new SqlConnection(svr);
                                                                                                                      

            DatabaseName = "[" + cnBk.Database + "]";
            issue +=DatabaseName;
            string fileUNQ =  DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + "_" + DateTime.Now.Second.ToString();

            BackUpFileName = DatabaseName+"_"+ BackUpFileName + fileUNQ + ".bak";
            string SQLBackUp = @"BACKUP DATABASE " + DatabaseName + " TO DISK = N'" + BackUpLocation + @"\" + BackUpFileName + @"'";
            issue += SQLBackUp;
            SqlCommand cmdBkUp = new SqlCommand(SQLBackUp, cnBk);
            // string svr = "Server=" + ServerName + ";Database=master;Integrated Security=True";

            try
            {
                cnBk.Open();
                issue += SQLBackUp;

                cmdBkUp.ExecuteNonQuery();
                issue += SQLBackUp;

            }

            catch (Exception ex)
            {
                issue += ex.Message+ex.StackTrace;
            }

            finally
            {
                if (cnBk.State == ConnectionState.Open)
                {

                    cnBk.Close();
                    
                }
            }
            return issue;
        }

        public string BackupDatabaseClient(string status, string BackUpLocation, string BackUpFileName, string DatabaseName, string ServerName, string connectionstring)
        {
            string issue = string.Empty;
            string svr = connectionstring;
            SqlConnection cnBk = new SqlConnection(svr);


            DatabaseName = "[" + cnBk.Database + "]";
            issue += DatabaseName;
            string fileUNQ = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + "_" + DateTime.Now.Second.ToString();

            BackUpFileName = DatabaseName + "_" + BackUpFileName + status+ fileUNQ + ".bak";
            string SQLBackUp = @"BACKUP DATABASE " + DatabaseName + " TO DISK = N'" + BackUpLocation + @"\" + BackUpFileName + @"'";
            issue += SQLBackUp;
            SqlCommand cmdBkUp = new SqlCommand(SQLBackUp, cnBk);
            // string svr = "Server=" + ServerName + ";Database=master;Integrated Security=True";

            try
            {
                cnBk.Open();
                issue += SQLBackUp;

                cmdBkUp.ExecuteNonQuery();
                issue += SQLBackUp;

            }

            catch (Exception ex)
            {
                issue += ex.Message + ex.StackTrace;
            }

            finally
            {
                if (cnBk.State == ConnectionState.Open)
                {

                    cnBk.Close();

                }
            }
            return issue;
        }






    }
}
