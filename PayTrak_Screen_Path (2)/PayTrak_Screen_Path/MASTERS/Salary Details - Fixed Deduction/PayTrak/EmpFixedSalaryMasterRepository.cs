using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace PayTrak.Repository
{
    public class EmpFixedSalaryMasterRepository
    {
        CommonRepository _COMREPO_ = new CommonRepository();   
        
        public EmpPayGroupSearchModel SearchByShortName(int Id, string pSQLConString)
        {
            EmpPayGroupSearchModel _PAYGROUPMODL_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Top 1 Id,Name,ShortName,CONVERT(VARCHAR(10), WageDateFrom, 103) as WageDateFrom,CONVERT(VARCHAR(10), WageDateTo, 103) as WageDateTo From PayGroupMaster where Id=" + Id;

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _PAYGROUPMODL_ = new EmpPayGroupSearchModel();

                    _PAYGROUPMODL_.Id = Convert.ToInt32(_DR_["Id"] == DBNull.Value ? 0 : _DR_["Id"]);
                    _PAYGROUPMODL_.ShortNamePayGroup = _DR_["ShortName"].ToString();
                    _PAYGROUPMODL_.DescriptionPayGroup = _DR_["Name"].ToString();
                    _PAYGROUPMODL_.WagePeriodFromPayGroup = _DR_["WageDateFrom"].ToString();
                    _PAYGROUPMODL_.WagePeriodToPayGroup = _DR_["WageDateTo"].ToString();

                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _PAYGROUPMODL_;
            }
        }

        public DataSet SearchEmployeeWithComponent(int PayGroupId, int ComponenetType, string Empcode,int calculationtypeid, string pSQLConString,DateTime WagePeriodFrom,DateTime WagePeriodTo)
        {
            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);
            try
            {
                string _QryStr_ = string.Empty;
                _QryStr_ = "USPGetSalaryDetailFixed";
                using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
                {
                    _SQLCMD_.Parameters.AddWithValue("@PayGroupId", PayGroupId);
                    _SQLCMD_.Parameters.AddWithValue("@pTableName", "EmpFixedSalaryMaster");
                    _SQLCMD_.Parameters.AddWithValue("@ComponentType", ComponenetType);
                    _SQLCMD_.Parameters.AddWithValue("@Empcode", Empcode);
                    _SQLCMD_.Parameters.AddWithValue("@CalculationTypeId", calculationtypeid);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateFrom", WagePeriodFrom);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateTo", WagePeriodTo);
                    _SQLCMD_.Connection = _SQLCON_;
                    _SQLCMD_.CommandTimeout = 3;
                    _SQLCMD_.CommandType = System.Data.CommandType.StoredProcedure;
                    DataSet dsRecordSet = new DataSet();
                    //SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();
                    SqlDataAdapter sqlDap = new SqlDataAdapter();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = _SQLCMD_;
                    da.Fill(dsRecordSet);
                    return dsRecordSet;
                }
            }
            finally
            {
                _SQLCON_.Close();
            }

        }
        public DataSet getEmployeeVariableDetail(int PayGroupId, int ComponenetType, string Empcode,string TableName,string pSQLConString, DateTime WagePeriodFrom, DateTime WagePeriodTo)
        {
            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);
            try
            {
                string _QryStr_ = string.Empty;
                _QryStr_ = "USPGetSalaryDetailVariable";
                using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
                {
                    _SQLCMD_.Parameters.AddWithValue("@pTableName", TableName);
                    _SQLCMD_.Parameters.AddWithValue("@PayGroupId", PayGroupId);                   
                    _SQLCMD_.Parameters.AddWithValue("@ComponentType", ComponenetType);
                    _SQLCMD_.Parameters.AddWithValue("@Empcode", Empcode);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateFrom", WagePeriodFrom);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateTo", WagePeriodTo);
                    _SQLCMD_.Connection = _SQLCON_;
                    _SQLCMD_.CommandTimeout = 3;
                    _SQLCMD_.CommandType = System.Data.CommandType.StoredProcedure;
                    DataSet dsRecordSet = new DataSet();
                    //SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();
                    SqlDataAdapter sqlDap = new SqlDataAdapter();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = _SQLCMD_;
                    da.Fill(dsRecordSet);
                    return dsRecordSet;
                }
            }
            finally
            {
                _SQLCON_.Close();
            }

        }
        public DataSet SearchAllEmployeeWithComponent(int PayGroupId, int ComponenetType,int calcualtiontypeid, string pSQLConString, DateTime WagePeriodFrom, DateTime WagePeriodTo)
        {
         SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);
            try
            { 
                string _QryStr_ = string.Empty;
                _QryStr_ = "USPGetSalaryDetailFixedAllEmployee";
                using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
                {
                   
                    _SQLCMD_.Parameters.AddWithValue("@PayGroupId", PayGroupId);
                    _SQLCMD_.Parameters.AddWithValue("@pTableName", "EmpFixedSalaryMaster");
                    _SQLCMD_.Parameters.AddWithValue("@ComponentType", ComponenetType);
                    _SQLCMD_.Parameters.AddWithValue("@CalculationTypeId", calcualtiontypeid);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateFrom", WagePeriodFrom);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateTo", WagePeriodTo);

                    _SQLCMD_.Connection = _SQLCON_;
                    _SQLCMD_.CommandTimeout = 3;
                    
                    _SQLCMD_.CommandType = System.Data.CommandType.StoredProcedure;
                    DataSet dsRecordSet = new DataSet();
                    //SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();
                    SqlDataAdapter sqlDap = new SqlDataAdapter();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = _SQLCMD_;
                    da.Fill(dsRecordSet);
                    return dsRecordSet;
                }
            }
            finally
            {
                _SQLCON_.Close();
            }

        }
        public DataSet getAllVariableEarning(int PayGroupId, int ComponenetType,string TableName,string pSQLConString, DateTime WagePeriodFrom, DateTime WagePeriodTo)
        {
            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);
            try
            {
                string _QryStr_ = string.Empty;
                _QryStr_ = "USPGetSalaryDetailFixedAllEmployee";
                using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
                {
                    _SQLCMD_.Parameters.AddWithValue("@PayGroupId", PayGroupId);
                    _SQLCMD_.Parameters.AddWithValue("@pTableName", TableName);
                    _SQLCMD_.Parameters.AddWithValue("@ComponentType", ComponenetType);
                    _SQLCMD_.Parameters.AddWithValue("@CalculationTypeId", 3);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateFrom", WagePeriodFrom);
                    _SQLCMD_.Parameters.AddWithValue("@WageDateTo", WagePeriodTo);

                    _SQLCMD_.Connection = _SQLCON_;
                    _SQLCMD_.CommandTimeout = 3;
                    _SQLCMD_.CommandType = System.Data.CommandType.StoredProcedure;
                    DataSet dsRecordSet = new DataSet();
                    //SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();
                    SqlDataAdapter sqlDap = new SqlDataAdapter();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = _SQLCMD_;
                    da.Fill(dsRecordSet);
                    return dsRecordSet;
                }
            }
            finally
            {
                _SQLCON_.Close();
            }

        }
        public DataSet GetComponent(int PayGroupId, int TypeId, int ctype, string Connectionstring)
        {
            DataSet dt = new DataSet();
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(Connectionstring);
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

                        _CMD_.CommandText = @"select ROW_NUMBER() OVER (ORDER BY (select 2) DESC) as  Id,CM.ShortName as ActualColumn,CM.ShortName as ColumnName,convert(bit,0) as SelectHeader From paygroupmaster PGM
                                                 join paygroupdetails  PGD on PGM.Id = PGD.PayGroupId
                                                 join ComponentMaster CM on PGD.ComponentId = CM.Id
                                                 where CM.Chkimport=1 and PGD.PayGroupId =" + PayGroupId + " and CM.CalculationTypeId =" + TypeId + " and componenttypeid=" + ctype + ";" +

                                                "select EmpCode,Name from employees where PaygroupId=" + PayGroupId + ";";

                        SqlDataAdapter SQlDa = new SqlDataAdapter(_CMD_);
                        SQlDa.Fill(dt);
                    }
                    catch
                    {
                        //throw;
                    }
                }
            }
            return dt;
        }
        public DataSet EmpFixedSalaryComponent(int PayGroupId, int TypeId, int ctype, string Connectionstring)
        {
            DataSet dt = new DataSet();
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(Connectionstring);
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

                        _CMD_.CommandText = @"select ROW_NUMBER() OVER (ORDER BY (select 2) DESC) as  Id,CM.ShortName as ActualColumn,CM.ShortName as ColumnName,convert(bit,0) as SelectHeader From paygroupmaster PGM
                                                 join paygroupdetails  PGD on PGM.Id = PGD.PayGroupId
                                                 join ComponentMaster CM on PGD.ComponentId = CM.Id
                                                 where CM.chkimport=1 and PGD.PayGroupId =" + PayGroupId + " and CM.CalculationTypeId =" + TypeId + " ORDER BY  datatypeid,SequenceOrder ;" +
                                                "select EmpCode,Name from employees where PaygroupId=" + PayGroupId + ";";

                        SqlDataAdapter SQlDa = new SqlDataAdapter(_CMD_);
                        SQlDa.Fill(dt);
                    }
                    catch
                    {
                        //throw;
                    }
                }
            }
            return dt;
        }
        public DataSet GetHeader(int PayGroupId, int TypeId, int ctype, string Connectionstring)
        {
            DataSet dt = new DataSet();
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(Connectionstring);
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
                        _CMD_.CommandText = @"select 0 as Id,ActualColumn as Component,convert(bit,0) as SelectHeader From MappingColumn" +
                                               " where Tablename ='rentdeclproof';" +
                                                "select EmpCode,Name from employees where PaygroupId=" + PayGroupId + ";";
                        SqlDataAdapter SQlDa = new SqlDataAdapter(_CMD_);
                        SQlDa.Fill(dt);
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return dt;
        }
        public DataSet GetReimbursementheader(int PayGroupId, int TypeId, int ctype, string Connectionstring)
        {
            DataSet dt = new DataSet();
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(Connectionstring);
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

                        _CMD_.CommandText = @"select ActualColumn as Component,convert(bit,0) as SelectHeader From MappingColumn" +
                                               " where Tablename ='ReimbursementEligibility';" +
                                                "select EmpCode,Name from employees where PaygroupId=" + PayGroupId + ";";

                        SqlDataAdapter SQlDa = new SqlDataAdapter(_CMD_);
                        SQlDa.Fill(dt);
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return dt;
        }

        public DataSet GetReimbursementClaimheader(int PayGroupId, int TypeId, int ctype, string Connectionstring)
        {
            DataSet dt = new DataSet();
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(Connectionstring);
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

                        _CMD_.CommandText = @"select ActualColumn as Component,convert(bit,0) as SelectHeader From MappingColumn" +
                                               " where Tablename ='ReimbursementClaim';" +
                                                "select EmpCode,Name from employees where PaygroupId=" + PayGroupId + ";";

                        SqlDataAdapter SQlDa = new SqlDataAdapter(_CMD_);
                        SQlDa.Fill(dt);
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return dt;
        }



        public EmpDetailList SearchEmployee(int PayGroupId, string EmployeeCodeName,string Notinempcode, string pSQLConString)
        {
            EmpDetailList _SMM_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);

            _QryStr_ = "USPGetEmployeeDetail";


            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Parameters.AddWithValue("@PayGroup", PayGroupId);
                _SQLCMD_.Parameters.AddWithValue("@EmployeeCodeName", EmployeeCodeName);
                _SQLCMD_.Parameters.AddWithValue("@Notinempcode", Notinempcode);
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();
                if (_DR_.HasRows == true)
                {
                    //_DR_.Read();
                    _SMM_ = new EmpDetailList();
                    _SMM_.EmployeeDetail = new List<EmpDetailModel>();
                    while (_DR_.Read())
                    {
                        _SMM_.EmployeeDetail.Add(new EmpDetailModel
                        {
                            EmpId = Convert.ToInt32(_DR_["Id"] == DBNull.Value ? 0 : _DR_["Id"]),
                            EmpCode = _DR_["EmpCode"].ToString(),
                            Name = _DR_["Name"].ToString(),
                            CheckBoxShow = Convert.ToBoolean(_DR_["Select"])
                        });
                    }
                }
                else
                {
                    //throw new ApplicationException("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _SMM_;
            }
        }
        public List<EmpFixedSalaryMasterModel> getEmployeeFixedSalaryMaster(string pSQLConString)
        {
            string _QryStr_ = string.Empty;
            List<EmpFixedSalaryMasterModel> _EMPFIXSALARY_ = new List<EmpFixedSalaryMasterModel>();
            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id,[EmpCode],(select Id from PayGroupMaster where Name = PayGroupId)as PayGroupId,EffectiveDateFrom,AppliedFrom,BS,HRA,CONVE,SPL_ALLOW  from EmpFixedSalaryMasterDump ";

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
                        _EMPFIXSALARY_.Add(new EmpFixedSalaryMasterModel
                        {
                            Id = Convert.ToInt32(_DR_["Id"]),
                            EmpCode = _DR_["EmpCode"].ToString(),
                            PayGroupId = _DR_["PayGroupId"].ToString(),
                            EffectiveDateFrom = _DR_["EffectiveDateFrom"].ToString(),
                            AppliedFrom = _DR_["AppliedFrom"].ToString(),
                            BASIC = _DR_["BASIC"].ToString(),
                            HRA = _DR_["HRA"].ToString(),
                            CONVEYANCE = _DR_["CONVEYANCE"].ToString(),
                            SPL_ALLOW = _DR_["SPL_ALLOW"].ToString(),

                        });
                    }                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                _DR_.Close();
                _DR_ = null;

                return _EMPFIXSALARY_;
            }
        }
        public void InsertIntoEmployeeFixedSalaryMaster(List<EmpFixedSalaryMasterModel> _Lm_, string Constring)
        {

            //int MaxId = 0;
            SqlConnection _SQLCON_ = _COMREPO_.OpenSQLConnection(Constring);
            using (SqlTransaction TRANS = _SQLCON_.BeginTransaction())
            {
                using (SqlCommand _CMD_ = new SqlCommand())
                {
                    _CMD_.Transaction = TRANS;
                    _CMD_.CommandTimeout = 10;
                    _CMD_.CommandType = System.Data.CommandType.Text;
                    _CMD_.Connection = _SQLCON_;

                    try
                    {
                        //
                        foreach (var _MOD_ in _Lm_)
                        {

                            _CMD_.Parameters.Clear();
                            InsertIntoExcelMaster(_MOD_, _CMD_);
                            //
                            //MaxId = GetId(_MOD_, _CMD_);


                            //if (MaxId == 0)
                            //    throw new ApplicationException("Could not get value of maxid.");
                            ////
                            //_MOD_.Id = MaxId;
                            //
                            //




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
        public void InsertIntoExcelMaster(EmpFixedSalaryMasterModel EMPFIXSALMODL, SqlCommand _SQLCMD_)
        {
            SqlParameter EmpCode = new SqlParameter("@EmpCode", System.Data.SqlDbType.NVarChar, 255);
            SqlParameter PayGroupId = new SqlParameter("@PayGroupId", System.Data.SqlDbType.NVarChar, 255);             
            SqlParameter EffectiveDateFrom = new SqlParameter("@EffectiveDateFrom", System.Data.SqlDbType.DateTime, 255);
            SqlParameter AppliedFrom = new SqlParameter("@AppliedFrom", System.Data.SqlDbType.DateTime, 255);
            SqlParameter BASIC = new SqlParameter("@BASIC", System.Data.SqlDbType.Decimal, 255);
            SqlParameter HRA = new SqlParameter("@HRA", System.Data.SqlDbType.Decimal, 255);
            SqlParameter CONVEYANCE = new SqlParameter("@CONVEYANCE", System.Data.SqlDbType.Decimal, 255);
            SqlParameter SPL_ALLOW = new SqlParameter("@SPL_ALLOW", System.Data.SqlDbType.Decimal, 255);
            BASIC.Precision = 18;
            BASIC.Scale = 3;
            HRA.Precision = 18;
            HRA.Scale = 3;
            CONVEYANCE.Precision = 18;
            CONVEYANCE.Scale = 3;
            SPL_ALLOW.Precision = 18;
            SPL_ALLOW.Scale = 3;


            _SQLCMD_.Parameters.Add(EmpCode);
            _SQLCMD_.Parameters.Add(PayGroupId);
            _SQLCMD_.Parameters.Add(EffectiveDateFrom);
            _SQLCMD_.Parameters.Add(AppliedFrom);
            _SQLCMD_.Parameters.Add(BASIC);
            _SQLCMD_.Parameters.Add(HRA);
            _SQLCMD_.Parameters.Add(CONVEYANCE);
            _SQLCMD_.Parameters.Add(SPL_ALLOW);

            string InsertString = "INSERT INTO [DBO].[EmpFixedSalaryMaster] ([EmpCode],[PayGroupId],[EffectiveDateFrom],[AppliedFrom],[BASIC],[HRA],[CONVEYANCE],[SPL_ALLOW]) VALUES (@EmpCode,@PayGroupId,@EffectiveDateFrom,@AppliedFrom,@BASIC,@HRA,@CONVEYANCE,@SPL_ALLOW)";

            _SQLCMD_.Parameters["@EmpCode"].Value = EMPFIXSALMODL.EmpCode;
            if (EMPFIXSALMODL.PayGroupId == string.Empty)
            {
                _SQLCMD_.Parameters["@PayGroupId"].Value = DBNull.Value;
            }
            else
            {
                _SQLCMD_.Parameters["@PayGroupId"].Value = Convert.ToInt32(EMPFIXSALMODL.PayGroupId);
            }
            _SQLCMD_.Parameters["@EffectiveDateFrom"].Value = Convert.ToDateTime(EMPFIXSALMODL.EffectiveDateFrom == string.Empty ? DateTime.Now.ToShortDateString() : EMPFIXSALMODL.EffectiveDateFrom);
            _SQLCMD_.Parameters["@AppliedFrom"].Value = Convert.ToDateTime(EMPFIXSALMODL.AppliedFrom == string.Empty ? DateTime.Now.ToShortDateString() : EMPFIXSALMODL.AppliedFrom);
            _SQLCMD_.Parameters["@BASIC"].Value = EMPFIXSALMODL.BASIC;
            _SQLCMD_.Parameters["@HRA"].Value = EMPFIXSALMODL.HRA;
            _SQLCMD_.Parameters["@CONVEYANCE"].Value = EMPFIXSALMODL.CONVEYANCE;
            _SQLCMD_.Parameters["@SPL_ALLOW"].Value = EMPFIXSALMODL.SPL_ALLOW;
            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
        private int GetId(EmpFixedSalaryMasterModel EMPFIXSALMODL, SqlCommand _SQLCMD_)
        {
            int MaxId = 0;
            _SQLCMD_.CommandText = "SELECT TOP 1 Id FROM [DBO].[EmpFixedSalaryMaster] WHERE EmpCode =@EmpCode and PayGroupId = @PayGroupId and EffectiveDateFrom = @EffectiveDateFrom and AppliedFrom = @AppliedFrom and BASIC = @BASIC and HRA = @HRA and CONVEYANCE = @CONVEYANCE and SPL_ALLOW = @SPL_ALLOW";
            _SQLCMD_.Parameters["@EmpCode"].Value = EMPFIXSALMODL.EmpCode;
            if (EMPFIXSALMODL.PayGroupId == string.Empty)
            {
                _SQLCMD_.Parameters["@PayGroupId"].Value = DBNull.Value;
            }
            else
            {
                _SQLCMD_.Parameters["@PayGroupId"].Value = Convert.ToInt32(EMPFIXSALMODL.PayGroupId);
            }
            _SQLCMD_.Parameters["@EffectiveDateFrom"].Value = Convert.ToDateTime(EMPFIXSALMODL.EffectiveDateFrom == string.Empty ? DateTime.Now.ToShortDateString() : EMPFIXSALMODL.EffectiveDateFrom);
            _SQLCMD_.Parameters["@AppliedFrom"].Value = Convert.ToDateTime(EMPFIXSALMODL.AppliedFrom == string.Empty ? DateTime.Now.ToShortDateString() : EMPFIXSALMODL.AppliedFrom);
            _SQLCMD_.Parameters["@BASIC"].Value = EMPFIXSALMODL.BASIC;
            _SQLCMD_.Parameters["@HRA"].Value = EMPFIXSALMODL.HRA;
            _SQLCMD_.Parameters["@CONVEYANCE"].Value = EMPFIXSALMODL.CONVEYANCE;
            _SQLCMD_.Parameters["@SPL_ALLOW"].Value = EMPFIXSALMODL.SPL_ALLOW;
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

        public DataSet GetImportTableHeaders(int PayGroupId, string TName, string Connectionstring)
        {
            DataSet dt = new DataSet();
            CommonRepository repo = new CommonRepository();
            SqlConnection _SQLCON_ = repo.OpenSQLConnection(Connectionstring);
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

                        _CMD_.CommandText = @"select Id, ActualColumn,DisplayColumn as ColumnName,convert(bit,0) as SelectHeader From MappingColumn" +
                                               " where Tablename ='" + TName + "';" +
                                                "select EmpCode,Name from employees where PaygroupId=" + PayGroupId + ";";

                        SqlDataAdapter SQlDa = new SqlDataAdapter(_CMD_);
                        SQlDa.Fill(dt);
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return dt;
        }
    }
}
