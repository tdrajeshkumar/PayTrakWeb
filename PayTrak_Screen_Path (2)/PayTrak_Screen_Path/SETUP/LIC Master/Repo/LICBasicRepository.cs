using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace PayTrak.Repository
{
    public class LICBasicRepository
    {
        public LICBasicDetialModel SearchByName(int pDescription, string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            LICBasicDetialModel _LDM_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id, Name, ShortName, ProcessFrom, ProcessTo from LICBasicDetails where Id= " + pDescription;

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _LDM_ = new LICBasicDetialModel();
                    _LDM_.ShortName = _DR_["ShortName"].ToString();
                    _LDM_.Name = _DR_["Name"].ToString();
                    _LDM_.ProcessFrom = _DR_["ProcessFrom"].ToString();
                    _LDM_.ProcessTo = _DR_["ProcessTo"].ToString();
                }
                else
                {
                    throw new Exception("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _LDM_;
            }
        }

        public List<CommonMasterModel> SearchGetList(string pDescription, string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            List<CommonMasterModel> _SMM_ = new List<CommonMasterModel>();
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id, Name, ShortName  from LICBasicDetails where Name like '" + pDescription + "%' OR shortname like '" + pDescription + "%'";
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
                        _SMM_.Add(new CommonMasterModel
                        {
                            Id = Convert.ToInt16(_DR_["Id"]),
                            ShortName = _DR_["ShortName"].ToString(),
                            Name = _DR_["Name"].ToString()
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

        public List<LICBasicDetialModel> GetAllRecord(string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            List<LICBasicDetialModel> _LDM_ = new List<LICBasicDetialModel>();
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id, Name, ShortName,ProcessFrom,ProcessTo  from LICBasicDetails";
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
                        _LDM_.Add(new LICBasicDetialModel
                        {
                            Id = Convert.ToInt16(_DR_["Id"]),
                            ShortName = _DR_["ShortName"].ToString(),
                            Name = _DR_["Name"].ToString(),
                            ProcessFrom = _DR_["ProcessFrom"].ToString(),
                            ProcessTo = _DR_["ProcessTo"].ToString(),
                        });
                    }
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                return _LDM_;
            }
        }





        private int GetId(LICBasicDetialModel model, SqlCommand _SQLCMD_)
        {
            int MaxId = 0;
            _SQLCMD_.CommandText = "SELECT TOP 1 Id FROM [DBO].[LICBasicDetails] WHERE Name = @Name and ShortName = @ShortName and ProcessFrom = @ProcessFrom and ProcessTo = @ProcessTo ";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@ShortName"].Value = model.ShortName;
            _SQLCMD_.Parameters["@ProcessFrom"].Value = model.ProcessFrom;
            _SQLCMD_.Parameters["@ProcessTo"].Value = model.ProcessTo;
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
        public void InsertIntoDatabase(LICBasicDetialModel model, string SQLConnectionString)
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
                        InsertIntoLICBasic(model, _CMD_);
                        //
                        MaxId = GetId(model, _CMD_);

                        //
                        if (MaxId == 0)
                            throw new Exception("Could not get value of maxid.");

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
        public void InsertIntoLICBasic(LICBasicDetialModel model, SqlCommand _SQLCMD_)
        {
            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter ShortName = new SqlParameter("@ShortName", System.Data.SqlDbType.Char, 10);
            SqlParameter ProcessFrom = new SqlParameter("@ProcessFrom", System.Data.SqlDbType.DateTime);
            SqlParameter ProcessTo = new SqlParameter("@ProcessTo", System.Data.SqlDbType.DateTime);
            SqlParameter CreatedBy = new SqlParameter("@CreatedBy", System.Data.SqlDbType.NVarChar, 10);

            _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(ShortName);
            _SQLCMD_.Parameters.Add(ProcessFrom);
            _SQLCMD_.Parameters.Add(ProcessTo);
            _SQLCMD_.Parameters.Add(CreatedBy);

            string InsertString = "INSERT INTO [DBO].[LICBasicDetails] ([Name],[ShortName],[ProcessFrom],[ProcessTo],[CreatedBy]) VALUES (@Name,@ShortName,@ProcessFrom,@ProcessTo,@CreatedBy)";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@ShortName"].Value = model.ShortName;
            _SQLCMD_.Parameters["@ProcessFrom"].Value = model.ProcessFrom;
            _SQLCMD_.Parameters["@ProcessTo"].Value = model.ProcessTo;
            _SQLCMD_.Parameters["@CreatedBy"].Value = model.CreatedBy;
            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
        public void UpdateInToDatabase(LICBasicDetialModel model, string SQLConnectionString)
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
                        UpdateIntoLICBasic(model, _CMD_);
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

        private void UpdateIntoLICBasic(LICBasicDetialModel model, SqlCommand _SQLCMD_)
        {
            CommonRepository repo = new CommonRepository();

            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter ShortName = new SqlParameter("@ShortName", System.Data.SqlDbType.Char, 10);
            SqlParameter ProcessFrom = new SqlParameter("@ProcessFrom", System.Data.SqlDbType.DateTime);
            SqlParameter ProcessTo = new SqlParameter("@ProcessTo", System.Data.SqlDbType.DateTime);

            _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(ShortName);
            _SQLCMD_.Parameters.Add(ProcessFrom);
            _SQLCMD_.Parameters.Add(ProcessTo);

            string UpdateString = "UPDATE [DBO].[LICBasicDetails] SET [Name] = @Name, [ShortName] = @ShortName, [ProcessFrom] = @ProcessFrom, [ProcessTo] = @ProcessTo WHERE ShortName = @ShortName ";

            _SQLCMD_.Parameters["@Name"].Value = model.Name;
            _SQLCMD_.Parameters["@ShortName"].Value = model.ShortName;
            _SQLCMD_.Parameters["@ProcessFrom"].Value = model.ProcessFrom;
            _SQLCMD_.Parameters["@ProcessTo"].Value = model.ProcessTo;

            _SQLCMD_.CommandText = UpdateString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
    }
}
