using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace PayTrak.Repository
{
    public class FinancialYearRepository
    {
        public void InsertIntoFYDatabase(FinancialYearModel model, string SQLConnectionString)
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
                        InsertIntoDatabase(model, _CMD_);
                        //
                        //MaxId = GetId(model, _CMD_);

                        ////
                        //if (MaxId == 0)
                        //    throw new ApplicationException("Could not get value of maxid.");

                        ////
                        //model.Id = MaxId;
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
        public void InsertIntoDatabase(FinancialYearModel model, SqlCommand _SQLCMD_)
        {
            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter FYStartDate = new SqlParameter("@FYStartDate", System.Data.SqlDbType.DateTime);
            SqlParameter FYEndDate = new SqlParameter("@FYEndDate", System.Data.SqlDbType.DateTime);
            SqlParameter IsActive = new SqlParameter("@IsActive", System.Data.SqlDbType.Bit);

            _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(FYStartDate);
            _SQLCMD_.Parameters.Add(FYEndDate);
            _SQLCMD_.Parameters.Add(IsActive);

            string InsertString = "INSERT INTO [DBO].[FinancialYear] ([Name],[FYStartDate],[FYEndDate],[IsActive]) VALUES (@Name,@FYStartDate,@FYEndDate,@IsActive)";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@FYStartDate"].Value = model.FYStartDate;
            _SQLCMD_.Parameters["@FYEndDate"].Value = model.FYEndDate;
            _SQLCMD_.Parameters["@IsActive"].Value = model.IsActive;

            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }

        public void UpdateInToFYDatabase(FinancialYearModel model, string SQLConnectionString)
        {
            CommonRepository CR = new CommonRepository();
            SqlConnection _SQLCON_ = CR.OpenSQLConnection(SQLConnectionString);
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
                        UpdateIntoDatabase(model, _CMD_);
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

        private void UpdateIntoDatabase(FinancialYearModel model, SqlCommand _SQLCMD_)
        {

            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter FYStartDate = new SqlParameter("@FYStartDate", System.Data.SqlDbType.DateTime);
            SqlParameter FYEndDate = new SqlParameter("@FYEndDate", System.Data.SqlDbType.DateTime);
            SqlParameter IsActive = new SqlParameter("@IsActive", System.Data.SqlDbType.Bit);

            string UpdateString = "UPDATE [DBO].[PayGroupMaster] SET [FYStartDate] = @FYStartDate, [FYEndDate] = @FYEndDate, [IsActive] = @IsActive WHERE Name = @Name ";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@FYStartDate"].Value = model.FYStartDate;
            _SQLCMD_.Parameters["@FYEndDate"].Value = model.FYEndDate;
            _SQLCMD_.Parameters["@IsActive"].Value = model.IsActive;

            _SQLCMD_.CommandText = UpdateString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
        public List<FinancialYearModel> GetAllRecord(string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            List<FinancialYearModel> _SMM_ = new List<FinancialYearModel>();
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id,Name,FYStartDate,FYEndDate,IsActive From FinancialYear";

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
                        _SMM_.Add(new FinancialYearModel
                        {
                            Id = Convert.ToInt16(_DR_["Id"]),
                            Name = _DR_["Name"].ToString(),

                            //DateTime.Parse(enteredString);
                            FYStartDate = DateTime.Parse(_DR_["FYStartDate"].ToString()).ToString("dd/MM/yyyy"),
                            FYEndDate = DateTime.Parse(_DR_["FYEndDate"].ToString()).ToString("dd/MM/yyyy"),
                            IsActive = Convert.ToBoolean(_DR_["IsActive"]),

                        });
                    }
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                return _SMM_;
            }
        }

        public FinancialYearModel SearchByShortName(int pDescription, string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            FinancialYearModel _FYML_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select [Id],[Name],[FYStartDate],[FYEndDate],[IsActive] from FinancialYear where Id =" + pDescription;

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _FYML_ = new FinancialYearModel();
                    _FYML_.Id = Convert.ToInt32(_DR_["Id"]);
                    _FYML_.Name = _DR_["Name"].ToString();
                    _FYML_.FYStartDate = _DR_["FYStartDate"].ToString();
                    _FYML_.FYEndDate = _DR_["FYEndDate"].ToString();
                    _FYML_.IsActive = Convert.ToBoolean(_DR_["IsActive"]);                            

                }
                  
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                _DR_.Close();
                _DR_ = null;
                return _FYML_;
            }
        }
        public FinancialYearModel getFinancialYear(string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            FinancialYearModel _FYML_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select MAX([FYStartDate]) as FYStartDate,Max([FYEndDate]) as FYEndDate  from FinancialYear";

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _FYML_ = new FinancialYearModel();                 
                    _FYML_.FYStartDate = _DR_["FYStartDate"].ToString();
                    _FYML_.FYEndDate = _DR_["FYEndDate"].ToString();
                }

                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                _DR_.Close();
                _DR_ = null;
                return _FYML_;
            }
        }
        public bool GetRecordCount(string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();

            string _QryStr_ = string.Empty;
            bool Recordcount = false;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id From FinancialYear";
            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    Recordcount = true;
                }
                else
                {
                    Recordcount = false;
                }

                _DR_.Close();
                _DR_ = null;

                return Recordcount;
            }
        }
    }
    }
