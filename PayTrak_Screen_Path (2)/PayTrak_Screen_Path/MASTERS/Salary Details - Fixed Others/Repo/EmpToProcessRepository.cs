using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace PayTrak.Repository
{
    public class EmpToProcessRepository
    {
        public void InsertintoEmpProcess(string ProcessTable,List<EmpToProcessModel> _EMPTOPROCESS_, string SQLConnectionString)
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
                        foreach (var item in _EMPTOPROCESS_)
                        {
                            _CMD_.Parameters.Clear();
                            InsertintoEmpProcessList(ProcessTable, item, _CMD_);
                            //if (repo.ExecuteStringRetrunCount("select count(Empcode) from emptoprocess where Empcode='"+item.EmpCode+"'", SQLConnectionString)==0)
                            //{
                            //    InsertintoEmpProcessList(ProcessTable, item, _CMD_);
                            //}
                            //else
                            //{

                            //}
                        }
                        TRANS.Commit();
                        _SQLCON_.Close();
                        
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
        public void InsertintoEmpProcessList(string ProcessTable,EmpToProcessModel _EMPTOPROCESS_, SqlCommand _SQLCMD_)
        {


            //new
            //SqlParameter Id=new SqlParameter("@Id", System.Data.SqlDbType.Int);
            SqlParameter PayGroupId = new SqlParameter("@PayGroupId", System.Data.SqlDbType.Int, 60);
            SqlParameter EmpCode = new SqlParameter("@EmpCode", System.Data.SqlDbType.NVarChar, 20);
            _SQLCMD_.Parameters.Add(PayGroupId);
            _SQLCMD_.Parameters.Add(EmpCode);
            
            string InsertString = "INSERT INTO [DBO]."+ ProcessTable + "(PayGroupId,EmpCode)values" +
                                                              "(@PayGroupId,@EmpCode)";
            _SQLCMD_.Parameters["@PayGroupId"].Value = _EMPTOPROCESS_.PayGroupId;
            _SQLCMD_.Parameters["@EmpCode"].Value = _EMPTOPROCESS_.EmpCode;

            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }
    }
}
