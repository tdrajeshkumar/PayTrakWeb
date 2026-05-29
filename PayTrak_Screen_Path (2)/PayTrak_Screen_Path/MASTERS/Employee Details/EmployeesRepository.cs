using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayTrak.Repository
{
    public class EmployeesRepository
    {
        CommonRepository _COMMREPO_ = new CommonRepository();
        EmployeesModel _EMPMODL_ = null;

        public EmployeesModel SearchByShortName(int pDescription, string pSQLConString)
        {
                       
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = _COMMREPO_.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select top 1 Id,EmpCode,ClientCode,Title,Name,MiddleName,LastName,Gender,DOB,DOJ,JoiningAppliedFrom,DOL,DOR,PayGroupId,LeaveGroupId,DepartmentID,CostCentreId,GradeId,DivisionId,DesignationId,CategoryId,LocationId,PTLocationId,TDSLocationId,State,PayModeId,Bank,ACNo,IFSCCode,PFNo,UANNo,AadhaarNo,ESINo,FatherName,CompanyAddress1,CompanyAddress2,CompanyCity,CompanyState,OfficialEmailId,MaritalStatusId,NoOfChildren,ReimbursementPayModeId,ReimbursementBank,ReimbursementAcNo,PreCompanyPFNo,PreCompanyUANNo,NewJoineePensionEligibility,ProcessStatusId,ActiveStatusId,IncEffectiveFrom,IncAppliedFrom,Col1,Col2,Col3,Col4,Col5,Col6,Col7,Col8,Col9,Col10,CreatedOn,CreatedBy,PANNo,LevelGroupId,ReimbursementIFSCCode,IsPFApplicable,IsESIApplicable,IsPensionApplicable,DORStatus,DOLStatus from Employees where Id= " + pDescription ;

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _EMPMODL_ = new EmployeesModel();

                    _EMPMODL_.Id = Convert.ToInt32(_DR_["Id"] == DBNull.Value ? 0 : _DR_["Id"]);
                    _EMPMODL_.EmpCode = _DR_["EmpCode"].ToString();
                    _EMPMODL_.ClientCode = _DR_["ClientCode"].ToString();
                    _EMPMODL_.Title = _DR_["Title"].ToString();
                    _EMPMODL_.Name = _DR_["Name"].ToString();
                    _EMPMODL_.MiddleName = _DR_["MiddleName"].ToString();
                    _EMPMODL_.LastName = _DR_["LastName"].ToString();
                    _EMPMODL_.Gender = _DR_["Gender"].ToString();
                    _EMPMODL_.DOB = _DR_["DOB"].ToString();
                    _EMPMODL_.DOJ = _DR_["DOJ"].ToString();
                    _EMPMODL_.JoiningAppliedFrom = _DR_["JoiningAppliedFrom"].ToString();
                    _EMPMODL_.DOL = _DR_["DOL"].ToString();
                    _EMPMODL_.DOR = _DR_["DOR"].ToString();
                    _EMPMODL_.PayGroupId = _DR_["PayGroupId"].ToString();
                    _EMPMODL_.LeaveGroupId = _DR_["LeaveGroupId"].ToString();
                    _EMPMODL_.DepartmentID = _DR_["DepartmentID"].ToString();
                    _EMPMODL_.CostCentreId = _DR_["CostCentreId"].ToString();
                    _EMPMODL_.GradeId = _DR_["GradeId"].ToString();
                    _EMPMODL_.DivisionId = _DR_["DivisionId"].ToString();
                    _EMPMODL_.DesignationId = _DR_["DesignationId"].ToString();
                    _EMPMODL_.CategoryId = _DR_["CategoryId"].ToString();
                    _EMPMODL_.LocationId = _DR_["LocationId"].ToString();
                    _EMPMODL_.PTLocationId = _DR_["PTLocationId"].ToString();
                    _EMPMODL_.TDSLocationId = _DR_["TDSLocationId"].ToString();
                    _EMPMODL_.State = _DR_["State"].ToString();
                    _EMPMODL_.PayModeId = _DR_["PayModeId"].ToString();
                    _EMPMODL_.Bank = _DR_["Bank"].ToString();
                    _EMPMODL_.ACNo = _DR_["ACNo"].ToString();
                    _EMPMODL_.IFSCCode = _DR_["IFSCCode"].ToString();
                    _EMPMODL_.PFNo = _DR_["PFNo"].ToString();
                    _EMPMODL_.UANNo = _DR_["UANNo"].ToString();
                    _EMPMODL_.AadhaarNo = _DR_["AadhaarNo"].ToString();
                    _EMPMODL_.ESINo = _DR_["ESINo"].ToString();
                    _EMPMODL_.FatherName = _DR_["FatherName"].ToString();
                    _EMPMODL_.CompanyAddress1 = _DR_["CompanyAddress1"].ToString();
                    _EMPMODL_.CompanyAddress2 = _DR_["CompanyAddress2"].ToString();
                    _EMPMODL_.CompanyCity = _DR_["CompanyCity"].ToString();
                    _EMPMODL_.CompanyState = _DR_["CompanyState"].ToString();
                    _EMPMODL_.OfficialEmailId = _DR_["OfficialEmailId"].ToString();
                    _EMPMODL_.MaritalStatusId = _DR_["MaritalStatusId"].ToString();
                    _EMPMODL_.NoOfChildren = Convert.ToInt32(_DR_["NoOfChildren"]==DBNull.Value ? 0 : _DR_["NoOfChildren"]);
                    _EMPMODL_.ReimbursementPayModeId = _DR_["ReimbursementPayModeId"].ToString();
                    _EMPMODL_.ReimbursementBank = _DR_["ReimbursementBank"].ToString();
                    _EMPMODL_.ReimbursementAcNo = _DR_["ReimbursementAcNo"].ToString();
                    _EMPMODL_.PreCompanyPFNo = _DR_["PreCompanyPFNo"].ToString();
                    _EMPMODL_.PreCompanyUANNo = _DR_["PreCompanyUANNo"].ToString();
                    _EMPMODL_.NewJoineePensionEligibility = Convert.ToBoolean(_DR_["NewJoineePensionEligibility"]==DBNull.Value ? false:_DR_["NewJoineePensionEligibility"]);
                    _EMPMODL_.ProcessStatusId = _DR_["ProcessStatusId"].ToString();
                    _EMPMODL_.ActiveStatusId = _DR_["ActiveStatusId"].ToString();
                    _EMPMODL_.IncEffectiveFrom = _DR_["IncEffectiveFrom"].ToString();
                    _EMPMODL_.IncAppliedFrom = _DR_["IncAppliedFrom"].ToString();
                    _EMPMODL_.Col1 = _DR_["Col1"].ToString();
                    _EMPMODL_.Col2 = _DR_["Col2"].ToString();
                    _EMPMODL_.Col3 = _DR_["Col3"].ToString();
                    _EMPMODL_.Col4 = _DR_["Col4"].ToString();
                    _EMPMODL_.Col5 = _DR_["Col5"].ToString();
                    _EMPMODL_.Col6 = _DR_["Col6"].ToString();
                    _EMPMODL_.Col7 = _DR_["Col7"].ToString();
                    _EMPMODL_.Col8 = _DR_["Col8"].ToString();
                    _EMPMODL_.Col9 = _DR_["Col9"].ToString();
                    _EMPMODL_.Col10 = _DR_["Col10"].ToString();
                    _EMPMODL_.CreatedOn = _DR_["CreatedOn"].ToString();
                    _EMPMODL_.CreatedBy = _DR_["CreatedBy"].ToString();
                    _EMPMODL_.PANNo = _DR_["PANNo"].ToString();
                    _EMPMODL_.LevelGroupId = _DR_["LevelGroupId"].ToString();
                    _EMPMODL_.ReimbursementIFSCCode = _DR_["ReimbursementIFSCCode"].ToString();
                    _EMPMODL_.IsPFApplicable = Convert.ToBoolean(_DR_["IsPFApplicable"] == DBNull.Value ? false : _DR_["IsPFApplicable"]);
                    _EMPMODL_.IsESIApplicable = Convert.ToBoolean(_DR_["IsESIApplicable"] == DBNull.Value ? false : _DR_["IsESIApplicable"]);
                    _EMPMODL_.IsPensionApplicable = Convert.ToBoolean(_DR_["IsPensionApplicable"] == DBNull.Value ? false : _DR_["IsPensionApplicable"]);

                    _EMPMODL_.DOLStatus = Convert.ToBoolean(_DR_["DOLStatus"] == DBNull.Value ? false : _DR_["DOLStatus"]);
                    _EMPMODL_.DORStatus = Convert.ToBoolean(_DR_["DORStatus"] == DBNull.Value ? false : _DR_["DORStatus"]);
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _EMPMODL_;
            }
        }

        public int GetEmpId(string pDescription, string pSQLConString)
        {
            int intValue = 0;
            string _QryStr_ = string.Empty;
            SqlConnection _SQLCON_ = _COMMREPO_.OpenSQLConnection(pSQLConString);
            _QryStr_ = "select top 1 Id from Employees where EmpCode= '" + pDescription+"'";
            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;
                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();
                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
                    _EMPMODL_ = new EmployeesModel();
                    intValue = Convert.ToInt32(_DR_["Id"] == DBNull.Value ? 0 : _DR_["Id"]);
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                _DR_.Close();
                _DR_ = null;
                return intValue;
            }
        }



        public List<EmpDetailModel> SearchGetList(string pDescription, string pSQLConString)
        {
            List<EmpDetailModel> _EMPDTLMODL_ = new List<EmpDetailModel>();
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = _COMMREPO_.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select Id, Name, EmpCode  from Employees where Name like '" + pDescription + "%' Or EmpCode like '" + pDescription + "%'";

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
                        _EMPDTLMODL_.Add(new EmpDetailModel
                        {

                            EmpId = Convert.ToInt32(_DR_["Id"]),
                            EmpCode = _DR_["EmpCode"].ToString(),
                            Name = _DR_["Name"].ToString()
                        });
                    }
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }
                return _EMPDTLMODL_;
            }
        }


        public EmployeeValidationModel EmployeeValidation(string Columnstring,string pDescription,string Conditionstring, string pSQLConString)
        {
            EmployeeValidationModel _EMPVALMODL_ = null;
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = _COMMREPO_.OpenSQLConnection(pSQLConString);

            _QryStr_ = string.Format("select top 1 Id,EmpCode,ACNo,PFNo,AadhaarNo,ESINo,PANNo,UANNo from Employees where {0}='" + pDescription + "' and {1}" , Columnstring,Conditionstring);

            using (SqlCommand _SQLCMD_ = new SqlCommand(_QryStr_))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    _DR_.Read();
               _EMPVALMODL_ = new EmployeeValidationModel();
               _EMPVALMODL_.EmpCode = _DR_["EmpCode"].ToString();
               _EMPVALMODL_.ACNo = _DR_["ACNo"].ToString();
               _EMPVALMODL_.PFNo = _DR_["PFNo"].ToString();
               _EMPVALMODL_.AadhaarNo = _DR_["AadhaarNo"].ToString();
               _EMPVALMODL_.ESINo = _DR_["ESINo"].ToString();
               _EMPVALMODL_.PANNo = _DR_["PANNo"].ToString();
                    _EMPVALMODL_.UANNo = _DR_["UANNo"].ToString();
                }
                else
                {
                   
                }

                _DR_.Close();
                _DR_ = null;

                return _EMPVALMODL_;
            }
        }

        public void UpdateIntoDatabase(EmployeesModel _EMPMODL_, string SQLConnectionString)
        {
            SqlConnection _SQLCON_ = _COMMREPO_.OpenSQLConnection(SQLConnectionString);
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
                        UpdateIntoEmployees(_EMPMODL_, _CMD_);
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
        private void UpdateIntoEmployees(EmployeesModel _EMPMODL_, SqlCommand _SQLCMD_)
        {
            
            //new
            //SqlParameter Id=new SqlParameter("@Id", System.Data.SqlDbType.Int);
            SqlParameter EmpCode = new SqlParameter("@EmpCode", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter ClientCode = new SqlParameter("@ClientCode", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter Title = new SqlParameter("@Title", System.Data.SqlDbType.Int);
            SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter MiddleName = new SqlParameter("@MiddleName", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter LastName = new SqlParameter("@LastName", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Gender = new SqlParameter("@Gender", System.Data.SqlDbType.Char, 2);
            SqlParameter DOB = new SqlParameter("@DOB", System.Data.SqlDbType.DateTime, 20);
            SqlParameter DOJ = new SqlParameter("@DOJ", System.Data.SqlDbType.DateTime, 20);
            SqlParameter JoiningAppliedFrom=new SqlParameter("@JoiningAppliedFrom", System.Data.SqlDbType.DateTime, 20);
            SqlParameter DOL = new SqlParameter("@DOL", System.Data.SqlDbType.DateTime, 20);
            SqlParameter DOR = new SqlParameter("@DOR", System.Data.SqlDbType.DateTime, 20);

            SqlParameter PayGroupId = new SqlParameter("@PayGroupId", System.Data.SqlDbType.Int);
            SqlParameter LeaveGroupId = new SqlParameter("@LeaveGroupId", System.Data.SqlDbType.Int);
            SqlParameter DepartmentID = new SqlParameter("@DepartmentID", System.Data.SqlDbType.Int);
            SqlParameter CostCentreId = new SqlParameter("@CostCentreId", System.Data.SqlDbType.Int);
            SqlParameter GradeId = new SqlParameter("@GradeId", System.Data.SqlDbType.Int);
            SqlParameter DivisionId = new SqlParameter("@DivisionId", System.Data.SqlDbType.Int);
            SqlParameter DesignationId = new SqlParameter("@DesignationId", System.Data.SqlDbType.Int);
            SqlParameter CategoryId = new SqlParameter("@CategoryId", System.Data.SqlDbType.Int);
            SqlParameter LocationId = new SqlParameter("@LocationId", System.Data.SqlDbType.Int);
            SqlParameter PTLocationId = new SqlParameter("@PTLocationId", System.Data.SqlDbType.Int);
            SqlParameter TDSLocationId = new SqlParameter("@TDSLocationId", System.Data.SqlDbType.Int);
            SqlParameter State = new SqlParameter("@State", System.Data.SqlDbType.Int );
            SqlParameter PayModeId = new SqlParameter("@PayModeId", System.Data.SqlDbType.Int);
            
            SqlParameter Bank = new SqlParameter("@Bank", System.Data.SqlDbType.Int);
            SqlParameter ACNo = new SqlParameter("@ACNo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter IFSCCode = new SqlParameter("@IFSCCode", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter PFNo = new SqlParameter("@PFNo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter UANNo = new SqlParameter("@UANNo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter AadhaarNo = new SqlParameter("@AadhaarNo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter ESINo = new SqlParameter("@ESINo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter FatherName = new SqlParameter("@FatherName", System.Data.SqlDbType.NVarChar, -1);
       
            SqlParameter CompanyAddress1 = new SqlParameter("@CompanyAddress1", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CompanyAddress2 = new SqlParameter("@CompanyAddress2", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CompanyCity = new SqlParameter("@CompanyCity", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CompanyState = new SqlParameter("@CompanyState", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter OfficialEmailId = new SqlParameter("@OfficialEmailId", System.Data.SqlDbType.NVarChar, -1);
          
            SqlParameter MaritalStatusId = new SqlParameter("@MaritalStatusId", System.Data.SqlDbType.Int);
            SqlParameter NoOfChildren = new SqlParameter("@NoOfChildren", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementPayModeId = new SqlParameter("@ReimbursementPayModeId", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementBank = new SqlParameter("@ReimbursementBank", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementAcNo = new SqlParameter("@ReimbursementAcNo", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter PreCompanyPFNo = new SqlParameter("@PreCompanyPFNo", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter PreCompanyUANNo = new SqlParameter("@PreCompanyUANNo", System.Data.SqlDbType.NVarChar, 60);

            SqlParameter NewJoineePensionEligibility = new SqlParameter("@NewJoineePensionEligibility", System.Data.SqlDbType.Bit, 2);
            SqlParameter ProcessStatusId = new SqlParameter("@ProcessStatusId", System.Data.SqlDbType.Int);
            SqlParameter ActiveStatusId = new SqlParameter("@ActiveStatusId", System.Data.SqlDbType.Int);
            SqlParameter IncEffectiveFrom = new SqlParameter("@IncEffectiveFrom", System.Data.SqlDbType.DateTime, 60);
            SqlParameter IncAppliedFrom = new SqlParameter("@IncAppliedFrom", System.Data.SqlDbType.DateTime, 20);
          

            SqlParameter Col1 = new SqlParameter("@Col1", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col2 = new SqlParameter("@Col2", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col3 = new SqlParameter("@Col3", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col4 = new SqlParameter("@Col4", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col5 = new SqlParameter("@Col5", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col6 = new SqlParameter("@Col6", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col7 = new SqlParameter("@Col7", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col8 = new SqlParameter("@Col8", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col9 = new SqlParameter("@Col9", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col10 = new SqlParameter("@Col10", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CreatedOn = new SqlParameter("@CreatedOn", System.Data.SqlDbType.DateTime, 60);
            SqlParameter CreatedBy = new SqlParameter("@CreatedBy", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter PANNo = new SqlParameter("@PANNo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter LevelGroupId = new SqlParameter("@LevelGroupId", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementIFSCCode = new SqlParameter("@ReimbursementIFSCCode", System.Data.SqlDbType.NVarChar, -1);

            SqlParameter IsPFApplicable = new SqlParameter("@IsPFApplicable", System.Data.SqlDbType.Bit, 2);
            SqlParameter IsESIApplicable = new SqlParameter("@IsESIApplicable", System.Data.SqlDbType.Bit, 2);
            SqlParameter IsPensionApplicable = new SqlParameter("@IsPensionApplicable", System.Data.SqlDbType.Bit, 2);

            SqlParameter DOLStatus = new SqlParameter("@DOLStatus", System.Data.SqlDbType.Bit, 2);
            SqlParameter DORStatus = new SqlParameter("@DORStatus", System.Data.SqlDbType.Bit, 2);





            _SQLCMD_.Parameters.Add(EmpCode);
            _SQLCMD_.Parameters.Add(ClientCode);
            _SQLCMD_.Parameters.Add(Title);
            _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(MiddleName);
            _SQLCMD_.Parameters.Add(LastName);
            _SQLCMD_.Parameters.Add(Gender);
            _SQLCMD_.Parameters.Add(DOB);
            _SQLCMD_.Parameters.Add(DOJ);
            _SQLCMD_.Parameters.Add(JoiningAppliedFrom);
            _SQLCMD_.Parameters.Add(DOL);
            _SQLCMD_.Parameters.Add(DOR);
       
            _SQLCMD_.Parameters.Add(PayGroupId);
            _SQLCMD_.Parameters.Add(LeaveGroupId);
            _SQLCMD_.Parameters.Add(DepartmentID);
            _SQLCMD_.Parameters.Add(CostCentreId);
            _SQLCMD_.Parameters.Add(GradeId);
            _SQLCMD_.Parameters.Add(DivisionId);
            _SQLCMD_.Parameters.Add(DesignationId);
            _SQLCMD_.Parameters.Add(CategoryId);
            _SQLCMD_.Parameters.Add(LocationId);
            _SQLCMD_.Parameters.Add(PTLocationId);
            _SQLCMD_.Parameters.Add(TDSLocationId);
            _SQLCMD_.Parameters.Add(State);
            _SQLCMD_.Parameters.Add(PayModeId);
           _SQLCMD_.Parameters.Add(Bank);
          _SQLCMD_.Parameters.Add(ACNo);
          _SQLCMD_.Parameters.Add(IFSCCode);
          _SQLCMD_.Parameters.Add(PFNo);
          _SQLCMD_.Parameters.Add(UANNo);
          _SQLCMD_.Parameters.Add(AadhaarNo);
          _SQLCMD_.Parameters.Add(ESINo);
          _SQLCMD_.Parameters.Add(FatherName);
          _SQLCMD_.Parameters.Add(CompanyAddress1);
          _SQLCMD_.Parameters.Add(CompanyAddress2);
          _SQLCMD_.Parameters.Add(CompanyCity);
          _SQLCMD_.Parameters.Add(CompanyState);
          _SQLCMD_.Parameters.Add(OfficialEmailId);
              _SQLCMD_.Parameters.Add(MaritalStatusId);
           _SQLCMD_.Parameters.Add(NoOfChildren);
           _SQLCMD_.Parameters.Add(ReimbursementPayModeId);
           _SQLCMD_.Parameters.Add(ReimbursementBank);
           _SQLCMD_.Parameters.Add(ReimbursementAcNo);
           _SQLCMD_.Parameters.Add(PreCompanyPFNo);
           _SQLCMD_.Parameters.Add(PreCompanyUANNo);
           _SQLCMD_.Parameters.Add(NewJoineePensionEligibility);
           _SQLCMD_.Parameters.Add(ProcessStatusId);
           _SQLCMD_.Parameters.Add(ActiveStatusId);
           _SQLCMD_.Parameters.Add(IncEffectiveFrom);
           _SQLCMD_.Parameters.Add(IncAppliedFrom);
           _SQLCMD_.Parameters.Add(Col1);
           _SQLCMD_.Parameters.Add(Col2);
           _SQLCMD_.Parameters.Add(Col3);
           _SQLCMD_.Parameters.Add(Col4);
           _SQLCMD_.Parameters.Add(Col5);
           _SQLCMD_.Parameters.Add(Col6);
           _SQLCMD_.Parameters.Add(Col7);
           _SQLCMD_.Parameters.Add(Col8);
           _SQLCMD_.Parameters.Add(Col9);
           _SQLCMD_.Parameters.Add(Col10);
           _SQLCMD_.Parameters.Add(CreatedOn);
           _SQLCMD_.Parameters.Add(CreatedBy);
           _SQLCMD_.Parameters.Add(PANNo);
           _SQLCMD_.Parameters.Add(LevelGroupId);
           _SQLCMD_.Parameters.Add(ReimbursementIFSCCode);

            _SQLCMD_.Parameters.Add(IsPFApplicable);
            _SQLCMD_.Parameters.Add(IsESIApplicable);
            _SQLCMD_.Parameters.Add(IsPensionApplicable);

            _SQLCMD_.Parameters.Add(DOLStatus);
            _SQLCMD_.Parameters.Add(DORStatus);


            string UpdataString = "Update [Dbo].[Employees] set EmpCode=@EmpCode,ClientCode=@ClientCode,Title=@Title,Name=@Name,MiddleName=@MiddleName,LastName=@LastName,Gender=@Gender,DOB=@DOB,DOJ=@DOJ,JoiningAppliedFrom=@JoiningAppliedFrom, DOL=@DOL,DOR=@DOR,PayGroupId=@PayGroupId,LeaveGroupId=@LeaveGroupId,DepartmentID=@DepartmentID,CostCentreId=@CostCentreId,GradeId=@GradeId,DivisionId=@DivisionId,DesignationId=@DesignationId,CategoryId=@CategoryId,LocationId=@LocationId,PTLocationId=@PTLocationId,TDSLocationId=@TDSLocationId,State=@State,PayModeId=@PayModeId,Bank=@Bank,ACNo=@ACNo,IFSCCode=@IFSCCode,PFNo=@PFNo,UANNo=@UANNo,AadhaarNo=@AadhaarNo,ESINo=@ESINo,FatherName=@FatherName,CompanyAddress1=@CompanyAddress1,CompanyAddress2=@CompanyAddress2,CompanyCity=@CompanyCity,CompanyState=@CompanyState,OfficialEmailId=@OfficialEmailId,MaritalStatusId=@MaritalStatusId,NoOfChildren=@NoOfChildren,ReimbursementPayModeId=@ReimbursementPayModeId,ReimbursementBank=@ReimbursementBank,ReimbursementAcNo=@ReimbursementAcNo,PreCompanyPFNo=@PreCompanyPFNo,PreCompanyUANNo=@PreCompanyUANNo,NewJoineePensionEligibility=@NewJoineePensionEligibility,ProcessStatusId=@ProcessStatusId,ActiveStatusId=@ActiveStatusId,IncEffectiveFrom=@IncEffectiveFrom,IncAppliedFrom=@IncAppliedFrom,Col1=@Col1,Col2=@Col2,Col3=@Col3,Col4=@Col4,Col5=@Col5,Col6=@Col6,Col7=@Col7,Col8=@Col8,Col9=@Col9,Col10=@Col10,CreatedOn=@CreatedOn,CreatedBy=@CreatedBy,PANNo=@PANNo,LevelGroupId=@LevelGroupId,ReimbursementIFSCCode=@ReimbursementIFSCCode,IsPFApplicable=@IsPFApplicable,IsESIApplicable=@IsESIApplicable,IsPensionApplicable=@IsPensionApplicable,DORStatus=@DORStatus,DOLStatus=@DOLStatus  where EmpCode=@EmpCode";


            _SQLCMD_.Parameters["@EmpCode"].Value = _EMPMODL_.EmpCode;
            _SQLCMD_.Parameters["@ClientCode"].Value = _EMPMODL_.ClientCode;
            _SQLCMD_.Parameters["@Title"].Value = _EMPMODL_.Title;
            _SQLCMD_.Parameters["@Name"].Value = _EMPMODL_.Name;
            _SQLCMD_.Parameters["@MiddleName"].Value = _EMPMODL_.MiddleName;
            _SQLCMD_.Parameters["@LastName"].Value = _EMPMODL_.LastName;
            _SQLCMD_.Parameters["@Gender"].Value = _EMPMODL_.Gender;
            _SQLCMD_.Parameters["@DOB"].Value = _EMPMODL_.DOB;
            _SQLCMD_.Parameters["@DOJ"].Value = _EMPMODL_.DOJ;
            _SQLCMD_.Parameters["@JoiningAppliedFrom"].Value = _EMPMODL_.JoiningAppliedFrom;
            if (_EMPMODL_.DOLStatus == true)
            {
                _SQLCMD_.Parameters["@DOL"].Value = _EMPMODL_.DOL;
            }
            else
            {
                _SQLCMD_.Parameters["@DOL"].Value = DBNull.Value; 
            }
            if (_EMPMODL_.DORStatus == true)
            {
                _SQLCMD_.Parameters["@DOR"].Value = _EMPMODL_.DOR;
            }
            else
            {
                _SQLCMD_.Parameters["@DOR"].Value = DBNull.Value;
            }
                _SQLCMD_.Parameters["@PayGroupId"].Value = _EMPMODL_.PayGroupId == "" ? (object)DBNull.Value : _EMPMODL_.PayGroupId;
            _SQLCMD_.Parameters["@LeaveGroupId"].Value = _EMPMODL_.LeaveGroupId == "" ? (object)DBNull.Value : _EMPMODL_.LeaveGroupId;
            _SQLCMD_.Parameters["@DepartmentID"].Value = _EMPMODL_.DepartmentID == "" ? (object)DBNull.Value : _EMPMODL_.DepartmentID;
            _SQLCMD_.Parameters["@CostCentreId"].Value = _EMPMODL_.CostCentreId == "" ? (object)DBNull.Value : _EMPMODL_.CostCentreId ;
            _SQLCMD_.Parameters["@GradeId"].Value = _EMPMODL_.GradeId == "" ? (object)DBNull.Value : _EMPMODL_.GradeId;
            _SQLCMD_.Parameters["@DivisionId"].Value = _EMPMODL_.DivisionId == "" ? (object)DBNull.Value : _EMPMODL_.DivisionId;
            _SQLCMD_.Parameters["@DesignationId"].Value = _EMPMODL_.DesignationId == "" ? (object)DBNull.Value : _EMPMODL_.DesignationId;
            _SQLCMD_.Parameters["@CategoryId"].Value = _EMPMODL_.CategoryId == "" ? (object)DBNull.Value : _EMPMODL_.CategoryId;
            _SQLCMD_.Parameters["@LocationId"].Value = _EMPMODL_.LocationId == "" ? (object)DBNull.Value : _EMPMODL_.LocationId;
            _SQLCMD_.Parameters["@PTLocationId"].Value = _EMPMODL_.PTLocationId == "" ? (object)DBNull.Value : _EMPMODL_.PTLocationId;
            _SQLCMD_.Parameters["@TDSLocationId"].Value = _EMPMODL_.TDSLocationId == "" ? (object)DBNull.Value : _EMPMODL_.TDSLocationId;
            _SQLCMD_.Parameters["@State"].Value = _EMPMODL_.State == "" ? (object)DBNull.Value : _EMPMODL_.State;
            _SQLCMD_.Parameters["@PayModeId"].Value = _EMPMODL_.PayModeId == "" ? (object)DBNull.Value : _EMPMODL_.PayModeId;
            _SQLCMD_.Parameters["@Bank"].Value = _EMPMODL_.Bank == "" ? (object)DBNull.Value : _EMPMODL_.Bank;
             _SQLCMD_.Parameters["@ACNo"].Value = _EMPMODL_.ACNo;
             _SQLCMD_.Parameters["@IFSCCode"].Value = _EMPMODL_.IFSCCode;
             _SQLCMD_.Parameters["@PFNo"].Value = _EMPMODL_.PFNo;
             _SQLCMD_.Parameters["@UANNo"].Value = _EMPMODL_.UANNo;
             _SQLCMD_.Parameters["@AadhaarNo"].Value = _EMPMODL_.AadhaarNo;
             _SQLCMD_.Parameters["@ESINo"].Value = _EMPMODL_.ESINo;
             _SQLCMD_.Parameters["@FatherName"].Value = _EMPMODL_.FatherName;
             _SQLCMD_.Parameters["@CompanyAddress1"].Value = _EMPMODL_.CompanyAddress1;
             _SQLCMD_.Parameters["@CompanyAddress2"].Value = _EMPMODL_.CompanyAddress2;
             _SQLCMD_.Parameters["@CompanyCity"].Value = _EMPMODL_.CompanyCity;
             _SQLCMD_.Parameters["@CompanyState"].Value = _EMPMODL_.CompanyState;
            _SQLCMD_.Parameters["@OfficialEmailId"].Value = _EMPMODL_.OfficialEmailId;
            _SQLCMD_.Parameters["@MaritalStatusId"].Value = _EMPMODL_.MaritalStatusId == "" ? (object)DBNull.Value : _EMPMODL_.MaritalStatusId;
            _SQLCMD_.Parameters["@NoOfChildren"].Value = _EMPMODL_.NoOfChildren;
          _SQLCMD_.Parameters["@ReimbursementPayModeId"].Value = _EMPMODL_.ReimbursementPayModeId == "" ? (object)DBNull.Value : _EMPMODL_.ReimbursementPayModeId;
          _SQLCMD_.Parameters["@ReimbursementBank"].Value = _EMPMODL_.ReimbursementBank == "" ? (object)DBNull.Value : _EMPMODL_.ReimbursementBank;
          _SQLCMD_.Parameters["@ReimbursementAcNo"].Value = _EMPMODL_.ReimbursementAcNo;
          _SQLCMD_.Parameters["@PreCompanyPFNo"].Value = _EMPMODL_.PreCompanyPFNo;
          _SQLCMD_.Parameters["@PreCompanyUANNo"].Value = _EMPMODL_.PreCompanyUANNo;
          _SQLCMD_.Parameters["@NewJoineePensionEligibility"].Value = _EMPMODL_.NewJoineePensionEligibility;
          _SQLCMD_.Parameters["@ProcessStatusId"].Value = _EMPMODL_.ProcessStatusId == "" ? (object)DBNull.Value : _EMPMODL_.ProcessStatusId;
            _SQLCMD_.Parameters["@ActiveStatusId"].Value = _EMPMODL_.ActiveStatusId == "" ? (object)DBNull.Value : _EMPMODL_.ActiveStatusId;
          _SQLCMD_.Parameters["@IncEffectiveFrom"].Value = _EMPMODL_.IncEffectiveFrom;
          _SQLCMD_.Parameters["@IncAppliedFrom"].Value = _EMPMODL_.IncAppliedFrom;       
          _SQLCMD_.Parameters["@Col1"].Value = _EMPMODL_.Col1;
          _SQLCMD_.Parameters["@Col2"].Value = _EMPMODL_.Col2;
          _SQLCMD_.Parameters["@Col3"].Value = _EMPMODL_.Col3;
          _SQLCMD_.Parameters["@Col4"].Value = _EMPMODL_.Col4;
          _SQLCMD_.Parameters["@Col5"].Value = _EMPMODL_.Col5;
          _SQLCMD_.Parameters["@Col6"].Value = _EMPMODL_.Col6;
          _SQLCMD_.Parameters["@Col7"].Value = _EMPMODL_.Col7;
          _SQLCMD_.Parameters["@Col8"].Value = _EMPMODL_.Col8;
          _SQLCMD_.Parameters["@Col9"].Value = _EMPMODL_.Col9;
          _SQLCMD_.Parameters["@Col10"].Value = _EMPMODL_.Col10;
          _SQLCMD_.Parameters["@CreatedOn"].Value = _EMPMODL_.CreatedOn;
          _SQLCMD_.Parameters["@CreatedBy"].Value = _EMPMODL_.CreatedBy;
          _SQLCMD_.Parameters["@PANNo"].Value = _EMPMODL_.PANNo;
          _SQLCMD_.Parameters["@LevelGroupId"].Value = _EMPMODL_.LevelGroupId == "" ? (object)DBNull.Value : _EMPMODL_.LevelGroupId;
            _SQLCMD_.Parameters["@ReimbursementIFSCCode"].Value = _EMPMODL_.ReimbursementIFSCCode;

            _SQLCMD_.Parameters["@IsPFApplicable"].Value = _EMPMODL_.IsPFApplicable;
            _SQLCMD_.Parameters["@IsESIApplicable"].Value = _EMPMODL_.IsESIApplicable;
            _SQLCMD_.Parameters["@IsPensionApplicable"].Value = _EMPMODL_.IsPensionApplicable;

            _SQLCMD_.Parameters["@DOLStatus"].Value = _EMPMODL_.DOLStatus;
            _SQLCMD_.Parameters["@DORStatus"].Value = _EMPMODL_.DORStatus;

            _SQLCMD_.CommandText = UpdataString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();



        }

            public void InsertIntoDatabase(EmployeesModel _EMPMODL_, string SQLConnectionString)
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
                        InsertIntoEmployees(_EMPMODL_, _CMD_);
                        //
                       // MaxId = GetId(_EMPMODL_, _CMD_);

                        ////
                        //if (MaxId == 0)
                        //    throw new ApplicationException("Could not get value of maxid.");

                        //
                        _EMPMODL_.Id = MaxId;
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

        public void InsertIntoEmployees(EmployeesModel _EMPMODL_, SqlCommand _SQLCMD_)
        {

          
            //new
            //SqlParameter Id=new SqlParameter("@Id", System.Data.SqlDbType.Int);
            SqlParameter EmpCode = new SqlParameter("@EmpCode", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter ClientCode = new SqlParameter("@ClientCode", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter Title = new SqlParameter("@Title", System.Data.SqlDbType.Int);
           SqlParameter Name = new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter MiddleName = new SqlParameter("@MiddleName", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter LastName = new SqlParameter("@LastName", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Gender = new SqlParameter("@Gender", System.Data.SqlDbType.Char, 2);
            SqlParameter DOB = new SqlParameter("@DOB", System.Data.SqlDbType.DateTime,20);
            SqlParameter DOJ = new SqlParameter("@DOJ", System.Data.SqlDbType.DateTime, 20);
            SqlParameter JoiningAppliedFrom = new SqlParameter("@JoiningAppliedFrom", System.Data.SqlDbType.DateTime, 20);
           SqlParameter DOL = new SqlParameter("@DOL", System.Data.SqlDbType.DateTime, 20);
            SqlParameter DOR = new SqlParameter("@DOR", System.Data.SqlDbType.DateTime, 20);
            SqlParameter PayGroupId = new SqlParameter("@PayGroupId", System.Data.SqlDbType.Int);
            SqlParameter LeaveGroupId = new SqlParameter("@LeaveGroupId", System.Data.SqlDbType.Int);
            SqlParameter DepartmentID = new SqlParameter("@DepartmentID", System.Data.SqlDbType.Int);
            SqlParameter CostCentreId = new SqlParameter("@CostCentreId", System.Data.SqlDbType.Int);
            SqlParameter GradeId = new SqlParameter("@GradeId", System.Data.SqlDbType.Int);
            SqlParameter DivisionId = new SqlParameter("@DivisionId", System.Data.SqlDbType.Int);
            SqlParameter DesignationId = new SqlParameter("@DesignationId", System.Data.SqlDbType.Int);
            SqlParameter CategoryId = new SqlParameter("@CategoryId", System.Data.SqlDbType.Int);
            SqlParameter LocationId = new SqlParameter("@LocationId", System.Data.SqlDbType.Int);
            SqlParameter PTLocationId = new SqlParameter("@PTLocationId", System.Data.SqlDbType.Int);
            SqlParameter TDSLocationId = new SqlParameter("@TDSLocationId", System.Data.SqlDbType.Int);
            SqlParameter State = new SqlParameter("@State", System.Data.SqlDbType.Int);
           SqlParameter PayModeId = new SqlParameter("@PayModeId", System.Data.SqlDbType.Int);

            SqlParameter Bank = new SqlParameter("@Bank", System.Data.SqlDbType.Int);
           SqlParameter ACNo = new SqlParameter("@ACNo", System.Data.SqlDbType.NVarChar, -1);
        SqlParameter IFSCCode = new SqlParameter("@IFSCCode", System.Data.SqlDbType.NVarChar, -1);
        SqlParameter PFNo = new SqlParameter("@PFNo", System.Data.SqlDbType.NVarChar, -1);
          SqlParameter UANNo = new SqlParameter("@UANNo", System.Data.SqlDbType.NVarChar, -1);
           SqlParameter AadhaarNo = new SqlParameter("@AadhaarNo", System.Data.SqlDbType.NVarChar, -1);
        SqlParameter ESINo = new SqlParameter("@ESINo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter FatherName = new SqlParameter("@FatherName", System.Data.SqlDbType.NVarChar, -1);

            SqlParameter CompanyAddress1 = new SqlParameter("@CompanyAddress1", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CompanyAddress2 = new SqlParameter("@CompanyAddress2", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CompanyCity = new SqlParameter("@CompanyCity", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CompanyState = new SqlParameter("@CompanyState", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter OfficialEmailId = new SqlParameter("@OfficialEmailId", System.Data.SqlDbType.NVarChar, -1);

            SqlParameter MaritalStatusId = new SqlParameter("@MaritalStatusId", System.Data.SqlDbType.Int);
            SqlParameter NoOfChildren = new SqlParameter("@NoOfChildren", System.Data.SqlDbType.Int);
           SqlParameter ReimbursementPayModeId = new SqlParameter("@ReimbursementPayModeId", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementBank = new SqlParameter("@ReimbursementBank", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementAcNo = new SqlParameter("@ReimbursementAcNo", System.Data.SqlDbType.NVarChar, 60);
            SqlParameter PreCompanyPFNo = new SqlParameter("@PreCompanyPFNo", System.Data.SqlDbType.NVarChar, 60);
           SqlParameter PreCompanyUANNo = new SqlParameter("@PreCompanyUANNo", System.Data.SqlDbType.NVarChar, 60);

           SqlParameter NewJoineePensionEligibility = new SqlParameter("@NewJoineePensionEligibility", System.Data.SqlDbType.Bit, 2);
           SqlParameter ProcessStatusId = new SqlParameter("@ProcessStatusId", System.Data.SqlDbType.Int);
            SqlParameter ActiveStatusId = new SqlParameter("@ActiveStatusId", System.Data.SqlDbType.Int);
            SqlParameter IncEffectiveFrom = new SqlParameter("@IncEffectiveFrom", System.Data.SqlDbType.DateTime, 60);
             SqlParameter IncAppliedFrom = new SqlParameter("@IncAppliedFrom", System.Data.SqlDbType.DateTime, 20);


              SqlParameter Col1 = new SqlParameter("@Col1", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter Col2 = new SqlParameter("@Col2", System.Data.SqlDbType.NVarChar, -1);
              SqlParameter Col3 = new SqlParameter("@Col3", System.Data.SqlDbType.NVarChar, -1);
              SqlParameter Col4 = new SqlParameter("@Col4", System.Data.SqlDbType.NVarChar, -1);
              SqlParameter Col5 = new SqlParameter("@Col5", System.Data.SqlDbType.NVarChar, -1);
             SqlParameter Col6 = new SqlParameter("@Col6", System.Data.SqlDbType.NVarChar, -1);
             SqlParameter Col7 = new SqlParameter("@Col7", System.Data.SqlDbType.NVarChar, -1);
             SqlParameter Col8 = new SqlParameter("@Col8", System.Data.SqlDbType.NVarChar, -1);
             SqlParameter Col9 = new SqlParameter("@Col9", System.Data.SqlDbType.NVarChar, -1);
              SqlParameter Col10 = new SqlParameter("@Col10", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter CreatedOn = new SqlParameter("@CreatedOn", System.Data.SqlDbType.DateTime, 60);
            SqlParameter CreatedBy = new SqlParameter("@CreatedBy", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter PANNo = new SqlParameter("@PANNo", System.Data.SqlDbType.NVarChar, -1);
            SqlParameter LevelGroupId = new SqlParameter("@LevelGroupId", System.Data.SqlDbType.Int);
            SqlParameter ReimbursementIFSCCode = new SqlParameter("@ReimbursementIFSCCode", System.Data.SqlDbType.NVarChar, -1);

            SqlParameter IsPFApplicable = new SqlParameter("@IsPFApplicable", System.Data.SqlDbType.Bit, 2);
            SqlParameter IsESIApplicable = new SqlParameter("@IsESIApplicable", System.Data.SqlDbType.Bit, 2);
            SqlParameter IsPensionApplicable = new SqlParameter("@IsPensionApplicable", System.Data.SqlDbType.Bit, 2);





            _SQLCMD_.Parameters.Add(EmpCode);
            _SQLCMD_.Parameters.Add(ClientCode);
            _SQLCMD_.Parameters.Add(Title);
              _SQLCMD_.Parameters.Add(Name);
            _SQLCMD_.Parameters.Add(MiddleName);
            _SQLCMD_.Parameters.Add(LastName);
            _SQLCMD_.Parameters.Add(Gender);
            _SQLCMD_.Parameters.Add(DOB);
            _SQLCMD_.Parameters.Add(DOJ);
            _SQLCMD_.Parameters.Add(JoiningAppliedFrom);
            _SQLCMD_.Parameters.Add(DOL);
            _SQLCMD_.Parameters.Add(DOR);
            _SQLCMD_.Parameters.Add(PayGroupId);
            _SQLCMD_.Parameters.Add(LeaveGroupId);
            _SQLCMD_.Parameters.Add(DepartmentID);
            _SQLCMD_.Parameters.Add(CostCentreId);
            _SQLCMD_.Parameters.Add(GradeId);
            _SQLCMD_.Parameters.Add(DivisionId);
            _SQLCMD_.Parameters.Add(DesignationId);
            _SQLCMD_.Parameters.Add(CategoryId);
            _SQLCMD_.Parameters.Add(LocationId);
            _SQLCMD_.Parameters.Add(PTLocationId);
            _SQLCMD_.Parameters.Add(TDSLocationId);
            _SQLCMD_.Parameters.Add(State);
            _SQLCMD_.Parameters.Add(PayModeId);
            _SQLCMD_.Parameters.Add(Bank);
            _SQLCMD_.Parameters.Add(ACNo);
            _SQLCMD_.Parameters.Add(IFSCCode);
            _SQLCMD_.Parameters.Add(PFNo);
            _SQLCMD_.Parameters.Add(UANNo);
            _SQLCMD_.Parameters.Add(AadhaarNo);
            _SQLCMD_.Parameters.Add(ESINo);
            _SQLCMD_.Parameters.Add(FatherName);
           _SQLCMD_.Parameters.Add(CompanyAddress1);
            _SQLCMD_.Parameters.Add(CompanyAddress2);
            _SQLCMD_.Parameters.Add(CompanyCity);
            _SQLCMD_.Parameters.Add(CompanyState);
            _SQLCMD_.Parameters.Add(OfficialEmailId);
             _SQLCMD_.Parameters.Add(MaritalStatusId);
            _SQLCMD_.Parameters.Add(NoOfChildren);
            _SQLCMD_.Parameters.Add(ReimbursementPayModeId);
            _SQLCMD_.Parameters.Add(ReimbursementBank);
            _SQLCMD_.Parameters.Add(ReimbursementAcNo);
            _SQLCMD_.Parameters.Add(PreCompanyPFNo);
            _SQLCMD_.Parameters.Add(PreCompanyUANNo);
            _SQLCMD_.Parameters.Add(NewJoineePensionEligibility);
            _SQLCMD_.Parameters.Add(ProcessStatusId);
            _SQLCMD_.Parameters.Add(ActiveStatusId);
            _SQLCMD_.Parameters.Add(IncEffectiveFrom);
             _SQLCMD_.Parameters.Add(IncAppliedFrom);
            _SQLCMD_.Parameters.Add(Col1);
            _SQLCMD_.Parameters.Add(Col2);
            _SQLCMD_.Parameters.Add(Col3);
            _SQLCMD_.Parameters.Add(Col4);
            _SQLCMD_.Parameters.Add(Col5);
            _SQLCMD_.Parameters.Add(Col6);
            _SQLCMD_.Parameters.Add(Col7);
            _SQLCMD_.Parameters.Add(Col8);
            _SQLCMD_.Parameters.Add(Col9);
            _SQLCMD_.Parameters.Add(Col10);
            _SQLCMD_.Parameters.Add(CreatedOn);
            _SQLCMD_.Parameters.Add(CreatedBy);
             _SQLCMD_.Parameters.Add(PANNo);
            _SQLCMD_.Parameters.Add(LevelGroupId);
            _SQLCMD_.Parameters.Add(ReimbursementIFSCCode);


            _SQLCMD_.Parameters.Add(IsPFApplicable);
            _SQLCMD_.Parameters.Add(IsESIApplicable);
            _SQLCMD_.Parameters.Add(IsPensionApplicable);
            

            string InsertString = "INSERT INTO [DBO].[Employees](EmpCode,ClientCode,Title,Name,MiddleName,LastName,Gender,DOB,DOJ,JoiningAppliedFrom, DOL,DOR,PayGroupId,LeaveGroupId,DepartmentID,CostCentreId,GradeId,DivisionId,DesignationId,CategoryId,LocationId,PTLocationId,TDSLocationId,State,PayModeId,Bank,ACNo,IFSCCode,PFNo,UANNo,AadhaarNo,ESINo,FatherName,CompanyAddress1,CompanyAddress2,CompanyCity,CompanyState,OfficialEmailId,MaritalStatusId,NoOfChildren,ReimbursementPayModeId,ReimbursementBank,ReimbursementAcNo,PreCompanyPFNo,PreCompanyUANNo,NewJoineePensionEligibility,ProcessStatusId,ActiveStatusId,IncEffectiveFrom,IncAppliedFrom,col1,col2,col3,col4,col5,col6,col7,col8,col9,col10,CreatedOn,CreatedBy,PANNo,LevelGroupId,ReimbursementIFSCCode,IsPFApplicable,IsESIApplicable,IsPensionApplicable)values" +
                                                              "(@EmpCode,@ClientCode,@Title,@Name,@MiddleName,@LastName,@Gender,@DOB,@DOJ,@JoiningAppliedFrom,@DOL,@DOR,@PayGroupId,@LeaveGroupId,@DepartmentID,@CostCentreId,@GradeId,@DivisionId,@DesignationId,@CategoryId,@LocationId,@PTLocationId,@TDSLocationId,@State,@PayModeId,@Bank,@ACNo,@IFSCCode,@PFNo,@UANNo,@AadhaarNo,@ESINo,@FatherName,@CompanyAddress1,@CompanyAddress2,@CompanyCity,@CompanyState,@OfficialEmailId,@MaritalStatusId,@NoOfChildren,@ReimbursementPayModeId,@ReimbursementBank,@ReimbursementAcNo,@PreCompanyPFNo,@PreCompanyUANNo,@NewJoineePensionEligibility,@ProcessStatusId,@ActiveStatusId,@IncEffectiveFrom,@IncAppliedFrom,@Col1,@Col2,@Col3,@Col4,@Col5,@Col6,@Col7,@Col8,@Col9,@Col10,@CreatedOn,@CreatedBy,@PANNo,@LevelGroupId,@ReimbursementIFSCCode,@IsPFApplicable,@IsESIApplicable,@IsPensionApplicable)";


            _SQLCMD_.Parameters["@EmpCode"].Value = _EMPMODL_.EmpCode;
            _SQLCMD_.Parameters["@ClientCode"].Value = _EMPMODL_.ClientCode;
            _SQLCMD_.Parameters["@Title"].Value = _EMPMODL_.Title;
            _SQLCMD_.Parameters["@Name"].Value = _EMPMODL_.Name;
            _SQLCMD_.Parameters["@MiddleName"].Value = _EMPMODL_.MiddleName;
            _SQLCMD_.Parameters["@LastName"].Value = _EMPMODL_.LastName;
            _SQLCMD_.Parameters["@Gender"].Value = _EMPMODL_.Gender; 
            _SQLCMD_.Parameters["@DOB"].Value = _EMPMODL_.DOB;
            _SQLCMD_.Parameters["@DOJ"].Value = _EMPMODL_.DOJ;
            _SQLCMD_.Parameters["@JoiningAppliedFrom"].Value =  _EMPMODL_.JoiningAppliedFrom;
            if (_EMPMODL_.DOLStatus == true)
            {
                _SQLCMD_.Parameters["@DOL"].Value = _EMPMODL_.DOL;
            }
            else
            {
                _SQLCMD_.Parameters["@DOL"].Value = DBNull.Value;
                
            }

            if (_EMPMODL_.DORStatus == true)
            {
                _SQLCMD_.Parameters["@DOR"].Value = _EMPMODL_.DOR;
            }
            else
            {

                _SQLCMD_.Parameters["@DOR"].Value = DBNull.Value;
            }
            _SQLCMD_.Parameters["@PayGroupId"].Value = _EMPMODL_.PayGroupId==""? (object)DBNull.Value : _EMPMODL_.PayGroupId;
            _SQLCMD_.Parameters["@LeaveGroupId"].Value = _EMPMODL_.LeaveGroupId == "" ? (object)DBNull.Value : _EMPMODL_.LeaveGroupId;
            _SQLCMD_.Parameters["@DepartmentID"].Value = _EMPMODL_.DepartmentID == "" ? (object)DBNull.Value : _EMPMODL_.DepartmentID;
            _SQLCMD_.Parameters["@CostCentreId"].Value = _EMPMODL_.CostCentreId == "" ? (object)DBNull.Value : _EMPMODL_.CostCentreId;
            _SQLCMD_.Parameters["@GradeId"].Value = _EMPMODL_.GradeId == "" ? (object)DBNull.Value : _EMPMODL_.GradeId;
            _SQLCMD_.Parameters["@DivisionId"].Value = _EMPMODL_.DivisionId == "" ? (object)DBNull.Value : _EMPMODL_.DivisionId;
            _SQLCMD_.Parameters["@DesignationId"].Value = _EMPMODL_.DesignationId == "" ? (object)DBNull.Value : _EMPMODL_.DesignationId;
            _SQLCMD_.Parameters["@CategoryId"].Value = _EMPMODL_.CategoryId == "" ? (object)DBNull.Value : _EMPMODL_.CategoryId;
            _SQLCMD_.Parameters["@LocationId"].Value = _EMPMODL_.LocationId == "" ? (object)DBNull.Value : _EMPMODL_.LocationId;
            _SQLCMD_.Parameters["@PTLocationId"].Value = _EMPMODL_.PTLocationId == "" ? (object)DBNull.Value : _EMPMODL_.PTLocationId;
            _SQLCMD_.Parameters["@TDSLocationId"].Value = _EMPMODL_.TDSLocationId == "" ? (object)DBNull.Value : _EMPMODL_.TDSLocationId;
            _SQLCMD_.Parameters["@State"].Value = _EMPMODL_.State == "" ? (object)DBNull.Value : _EMPMODL_.State;
            _SQLCMD_.Parameters["@PayModeId"].Value = _EMPMODL_.PayModeId == "" ? (object)DBNull.Value : _EMPMODL_.PayModeId;
            _SQLCMD_.Parameters["@Bank"].Value = _EMPMODL_.Bank == "" ? (object)DBNull.Value : _EMPMODL_.Bank;
            _SQLCMD_.Parameters["@ACNo"].Value = _EMPMODL_.ACNo;
            _SQLCMD_.Parameters["@IFSCCode"].Value = _EMPMODL_.IFSCCode;
            _SQLCMD_.Parameters["@PFNo"].Value = _EMPMODL_.PFNo;
            _SQLCMD_.Parameters["@UANNo"].Value = _EMPMODL_.UANNo;
            _SQLCMD_.Parameters["@AadhaarNo"].Value = _EMPMODL_.AadhaarNo;
            _SQLCMD_.Parameters["@ESINo"].Value = _EMPMODL_.ESINo;
            _SQLCMD_.Parameters["@FatherName"].Value = _EMPMODL_.FatherName;
            _SQLCMD_.Parameters["@CompanyAddress1"].Value = _EMPMODL_.CompanyAddress1;
            _SQLCMD_.Parameters["@CompanyAddress2"].Value = _EMPMODL_.CompanyAddress2;
            _SQLCMD_.Parameters["@CompanyCity"].Value = _EMPMODL_.CompanyCity;
            _SQLCMD_.Parameters["@CompanyState"].Value = _EMPMODL_.CompanyState;
            _SQLCMD_.Parameters["@OfficialEmailId"].Value = _EMPMODL_.OfficialEmailId;
            _SQLCMD_.Parameters["@MaritalStatusId"].Value = _EMPMODL_.MaritalStatusId == "" ? (object)DBNull.Value : _EMPMODL_.MaritalStatusId;
            _SQLCMD_.Parameters["@NoOfChildren"].Value = Convert.ToInt32( _EMPMODL_.NoOfChildren);
            _SQLCMD_.Parameters["@ReimbursementPayModeId"].Value = _EMPMODL_.ReimbursementPayModeId == "" ? (object)DBNull.Value : _EMPMODL_.ReimbursementPayModeId;
            _SQLCMD_.Parameters["@ReimbursementBank"].Value = _EMPMODL_.ReimbursementBank == "" ? (object)DBNull.Value : _EMPMODL_.ReimbursementBank;
            _SQLCMD_.Parameters["@ReimbursementAcNo"].Value = _EMPMODL_.ReimbursementAcNo;
            _SQLCMD_.Parameters["@PreCompanyPFNo"].Value = _EMPMODL_.PreCompanyPFNo;
            _SQLCMD_.Parameters["@PreCompanyUANNo"].Value = _EMPMODL_.PreCompanyUANNo;
            _SQLCMD_.Parameters["@NewJoineePensionEligibility"].Value = _EMPMODL_.NewJoineePensionEligibility;
           _SQLCMD_.Parameters["@ProcessStatusId"].Value = _EMPMODL_.ProcessStatusId == "" ? (object)DBNull.Value : _EMPMODL_.ProcessStatusId;
            _SQLCMD_.Parameters["@ActiveStatusId"].Value = _EMPMODL_.ActiveStatusId == "" ? (object)DBNull.Value : _EMPMODL_.ActiveStatusId;
            _SQLCMD_.Parameters["@IncEffectiveFrom"].Value = _EMPMODL_.IncEffectiveFrom;
            _SQLCMD_.Parameters["@IncAppliedFrom"].Value = _EMPMODL_.IncAppliedFrom;
            _SQLCMD_.Parameters["@Col1"].Value = _EMPMODL_.Col1;
            _SQLCMD_.Parameters["@Col2"].Value = _EMPMODL_.Col2;
            _SQLCMD_.Parameters["@Col3"].Value = _EMPMODL_.Col3;
            _SQLCMD_.Parameters["@Col4"].Value = _EMPMODL_.Col4;
            _SQLCMD_.Parameters["@Col5"].Value = _EMPMODL_.Col5;
            _SQLCMD_.Parameters["@Col6"].Value = _EMPMODL_.Col6;
            _SQLCMD_.Parameters["@Col7"].Value = _EMPMODL_.Col7;
            _SQLCMD_.Parameters["@Col8"].Value = _EMPMODL_.Col8;
            _SQLCMD_.Parameters["@Col9"].Value = _EMPMODL_.Col9;
            _SQLCMD_.Parameters["@Col10"].Value = _EMPMODL_.Col10;
            _SQLCMD_.Parameters["@CreatedOn"].Value = _EMPMODL_.CreatedOn;
            _SQLCMD_.Parameters["@CreatedBy"].Value = _EMPMODL_.CreatedBy;
            _SQLCMD_.Parameters["@PANNo"].Value = _EMPMODL_.PANNo;
            _SQLCMD_.Parameters["@LevelGroupId"].Value = _EMPMODL_.LevelGroupId == "" ? (object)DBNull.Value : _EMPMODL_.LevelGroupId;
            _SQLCMD_.Parameters["@ReimbursementIFSCCode"].Value = _EMPMODL_.ReimbursementIFSCCode;

            _SQLCMD_.Parameters["@IsPFApplicable"].Value = _EMPMODL_.IsPFApplicable;
            _SQLCMD_.Parameters["@IsESIApplicable"].Value = _EMPMODL_.IsESIApplicable;
            _SQLCMD_.Parameters["@IsPensionApplicable"].Value = _EMPMODL_.IsPensionApplicable;
            
            _SQLCMD_.CommandText = InsertString;
            _SQLCMD_.Prepare();
            _SQLCMD_.ExecuteNonQuery();
        }

        private int GetId(EmployeesModel _EMPMODL_, SqlCommand _SQLCMD_)
        {
            int MaxId = 0;
   

            _SQLCMD_.CommandText = @"SELECT TOP 1 Id FROM [DBO].[Employees] where  
                EmpCode = @EmpCode and  
                ClientCode = @ClientCode and
                Title = @Title and
                Name=@Name and
                MiddleName=@MiddleName and
                LastName=@LastName  and
                Gender = @Gender and 
                DOB=@DOB And
                DOJ=@DOJ and 
                JoiningAppliedFrom=@JoiningAppliedFrom and
                DOL=@DOL and
                DOR=@DOR and
                PayGroupId=@PayGroupId and
                LeaveGroupId=@LeaveGroupId and
                DepartmentID=@DepartmentID and
                CostCentreId=@CostCentreId and
                GradeId=@GradeId and
                DivisionId=@DivisionId and
                DesignationId=@DesignationId and
                CategoryId=@CategoryId and
                LocationId=@LocationId and
                PTLocationId=@PTLocationId and
                TDSLocationId=@TDSLocationId and
                State=@State and
                PayModeId=@PayModeId and
                Bank=@Bank and
                ACNo=@ACNo and
                IFSCCode=@IFSCCode and
                PFNo=@PFNo and
                UANNo=@UANNo and
                AadhaarNo=@AadhaarNo and
                ESINo=@ESINo and
                FatherName=@FatherName and
                CompanyAddress1=@CompanyAddress1 and
                CompanyAddress2=@CompanyAddress2 and
                CompanyCity=@CompanyCity and
                CompanyState=@CompanyState and
                OfficialEmailId=@OfficialEmailId and
                MaritalStatusId=@MaritalStatusId and
                NoOfChildren=@NoOfChildren and
                ReimbursementPayModeId=@ReimbursementPayModeId and
                ReimbursementBank=@ReimbursementBank and
                ReimbursementAcNo=@ReimbursementAcNo and
                PreCompanyPFNo=@PreCompanyPFNo and
                PreCompanyUANNo=@PreCompanyUANNo and
                NewJoineePensionEligibility=@NewJoineePensionEligibility and
                ProcessStatusId=@ProcessStatusId and
                ActiveStatusId = @ActiveStatusId And
                IncEffectiveFrom=@IncEffectiveFrom And
                IncAppliedFrom=@IncAppliedFrom And
                CreatedOn = @CreatedOn and
                CreatedBy = @CreatedBy and
                Col1 = @Col1 and
                Col2 = @Col2 and
                Col3 = @Col3 and
                Col4 = @Col4 and
                Col5 = @Col5 and
                Col6 = @Col6 and
                Col7 = @Col7 and
                Col8 = @Col8 and
                Col9 = @Col9 and
                Col10 = @Col10 and
                CreatedOn = @CreatedOn and
                CreatedBy = @CreatedBy and
                PANNo = @PANNo and
                LevelGroupId = @LevelGroupId and
                ReimbursementIFSCCode=@ReimbursementIFSCCode";



            _SQLCMD_.Parameters["@EmpCode"].Value = _EMPMODL_.EmpCode;
            _SQLCMD_.Parameters["@ClientCode"].Value = _EMPMODL_.ClientCode;
            _SQLCMD_.Parameters["@Title"].Value = _EMPMODL_.Title;
            _SQLCMD_.Parameters["@Name"].Value = _EMPMODL_.Name;
            _SQLCMD_.Parameters["@MiddleName"].Value = _EMPMODL_.MiddleName;
            _SQLCMD_.Parameters["@LastName"].Value = _EMPMODL_.LastName;

            _SQLCMD_.Parameters["@Gender"].Value = _EMPMODL_.Gender;
              _SQLCMD_.Parameters["@DOB"].Value = _EMPMODL_.DOB;
              _SQLCMD_.Parameters["@DOJ"].Value = _EMPMODL_.DOJ;
            _SQLCMD_.Parameters["@JoiningAppliedFrom"].Value = _EMPMODL_.JoiningAppliedFrom;
            if (_EMPMODL_.DOLStatus == true)
            {
                _SQLCMD_.Parameters["@DOL"].Value = _EMPMODL_.DOL;
            }
            else
            {
                _SQLCMD_.Parameters["@DOL"].Value = DBNull.Value;
            }
            if (_EMPMODL_.DORStatus == true)
            {
                _SQLCMD_.Parameters["@DOR"].Value = _EMPMODL_.DOR;
            }
            else
            {
                _SQLCMD_.Parameters["@DOR"].Value = DBNull.Value; 
            }
              _SQLCMD_.Parameters["@PayGroupId"].Value = _EMPMODL_.PayGroupId;
              _SQLCMD_.Parameters["@LeaveGroupId"].Value = _EMPMODL_.LeaveGroupId;
              _SQLCMD_.Parameters["@DepartmentID"].Value = _EMPMODL_.DepartmentID;
              _SQLCMD_.Parameters["@CostCentreId"].Value = _EMPMODL_.CostCentreId;
              _SQLCMD_.Parameters["@GradeId"].Value = _EMPMODL_.GradeId;
              _SQLCMD_.Parameters["@DivisionId"].Value = _EMPMODL_.DivisionId;
              _SQLCMD_.Parameters["@DesignationId"].Value = _EMPMODL_.DesignationId;


              _SQLCMD_.Parameters["@CategoryId"].Value = _EMPMODL_.CategoryId;
              _SQLCMD_.Parameters["@LocationId"].Value = _EMPMODL_.LocationId;
              _SQLCMD_.Parameters["@PTLocationId"].Value = _EMPMODL_.PTLocationId;
              _SQLCMD_.Parameters["@TDSLocationId"].Value = _EMPMODL_.TDSLocationId;
              _SQLCMD_.Parameters["@State"].Value = _EMPMODL_.State;
              _SQLCMD_.Parameters["@PayModeId"].Value = _EMPMODL_.PayModeId;

              _SQLCMD_.Parameters["@Bank"].Value = _EMPMODL_.Bank;
            _SQLCMD_.Parameters["@ACNo"].Value = _EMPMODL_.ACNo;
            _SQLCMD_.Parameters["@IFSCCode"].Value = _EMPMODL_.IFSCCode;
            _SQLCMD_.Parameters["@PFNo"].Value = _EMPMODL_.PFNo;
            _SQLCMD_.Parameters["@UANNo"].Value = _EMPMODL_.UANNo;
            _SQLCMD_.Parameters["@AadhaarNo"].Value = _EMPMODL_.AadhaarNo;
            _SQLCMD_.Parameters["@ESINo"].Value = _EMPMODL_.ESINo;
            _SQLCMD_.Parameters["@FatherName"].Value = _EMPMODL_.FatherName;

            _SQLCMD_.Parameters["@CompanyAddress1"].Value = _EMPMODL_.CompanyAddress1;
            _SQLCMD_.Parameters["@CompanyAddress2"].Value = _EMPMODL_.CompanyAddress2;
            _SQLCMD_.Parameters["@CompanyCity"].Value = _EMPMODL_.CompanyCity;
            _SQLCMD_.Parameters["@CompanyState"].Value = _EMPMODL_.CompanyState;
            _SQLCMD_.Parameters["@OfficialEmailId"].Value = _EMPMODL_.OfficialEmailId;
            _SQLCMD_.Parameters["@MaritalStatusId"].Value = _EMPMODL_.MaritalStatusId;
            _SQLCMD_.Parameters["@NoOfChildren"].Value = _EMPMODL_.NoOfChildren;


            _SQLCMD_.Parameters["@ReimbursementPayModeId"].Value = _EMPMODL_.ReimbursementPayModeId;
            _SQLCMD_.Parameters["@ReimbursementBank"].Value = _EMPMODL_.ReimbursementBank;
            _SQLCMD_.Parameters["@ReimbursementAcNo"].Value = _EMPMODL_.ReimbursementAcNo;
            _SQLCMD_.Parameters["@PreCompanyPFNo"].Value = _EMPMODL_.PreCompanyPFNo;
            _SQLCMD_.Parameters["@PreCompanyUANNo"].Value = _EMPMODL_.PreCompanyUANNo;
            _SQLCMD_.Parameters["@NewJoineePensionEligibility"].Value = _EMPMODL_.NewJoineePensionEligibility;
            _SQLCMD_.Parameters["@ProcessStatusId"].Value = _EMPMODL_.ProcessStatusId;
            _SQLCMD_.Parameters["@ActiveStatusId"].Value = _EMPMODL_.ActiveStatusId;
             _SQLCMD_.Parameters["@IncEffectiveFrom"].Value = _EMPMODL_.IncEffectiveFrom;
            _SQLCMD_.Parameters["@IncAppliedFrom"].Value = _EMPMODL_.IncAppliedFrom;
            _SQLCMD_.Parameters["@Col1"].Value = _EMPMODL_.Col1;
            _SQLCMD_.Parameters["@Col2"].Value = _EMPMODL_.Col2;
            _SQLCMD_.Parameters["@Col3"].Value = _EMPMODL_.Col3;
            _SQLCMD_.Parameters["@Col4"].Value = _EMPMODL_.Col4;
            _SQLCMD_.Parameters["@Col5"].Value = _EMPMODL_.Col5;
            _SQLCMD_.Parameters["@Col6"].Value = _EMPMODL_.Col6;
            _SQLCMD_.Parameters["@Col7"].Value = _EMPMODL_.Col7;
            _SQLCMD_.Parameters["@Col8"].Value = _EMPMODL_.Col8;
            _SQLCMD_.Parameters["@Col9"].Value = _EMPMODL_.Col9;
            _SQLCMD_.Parameters["@Col10"].Value = _EMPMODL_.Col10;
            _SQLCMD_.Parameters["@CreatedOn"].Value = _EMPMODL_.CreatedOn;
            _SQLCMD_.Parameters["@CreatedBy"].Value = _EMPMODL_.CreatedBy;
            _SQLCMD_.Parameters["@PANNo"].Value = _EMPMODL_.PANNo;
            _SQLCMD_.Parameters["@LevelGroupId"].Value = _EMPMODL_.LevelGroupId;
            _SQLCMD_.Parameters["@ReimbursementIFSCCode"].Value = _EMPMODL_.ReimbursementIFSCCode;

            _SQLCMD_.Parameters["@IsPFApplicable"].Value = _EMPMODL_.IsPFApplicable;
            _SQLCMD_.Parameters["@IsESIApplicable"].Value = _EMPMODL_.IsESIApplicable;
            _SQLCMD_.Parameters["@IsPensionApplicable"].Value = _EMPMODL_.IsPensionApplicable;
            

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

        public List<EmployeesImportModel> getImportList(string qry,string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            List<EmployeesImportModel> _EMPMODL_ = new List<EmployeesImportModel>();
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);
            using (SqlCommand _SQLCMD_ = new SqlCommand(qry))
            {
                _SQLCMD_.Connection = _SQLCON_;
                _SQLCMD_.CommandTimeout = 3;
                _SQLCMD_.CommandType = System.Data.CommandType.Text;

                SqlDataReader _DR_ = _SQLCMD_.ExecuteReader();

                if (_DR_.HasRows == true)
                {
                    while (_DR_.Read())
                    {
                        _EMPMODL_.Add(new EmployeesImportModel
                        {

                          //  Id = Convert.ToInt32(_DR_["Id"] == DBNull.Value ? 0 : _DR_["Id"]),
                            EmpCode = _DR_["EmpCode"].ToString(),
                            ClientCode = _DR_["ClientCode"].ToString(),
                            Title = _DR_["Title"] == DBNull.Value ? string.Empty : _DR_["Title"].ToString(),
                            Name = _DR_["Name"] == DBNull.Value ? string.Empty : _DR_["Name"].ToString(),
                            MiddleName = _DR_["MiddleName"] == DBNull.Value ? string.Empty : _DR_["MiddleName"].ToString(),
                            LastName = _DR_["LastName"] == DBNull.Value ? string.Empty : _DR_["LastName"].ToString(),
                            Gender = _DR_["Gender"] == DBNull.Value ? string.Empty : _DR_["Gender"].ToString(),
                            DOB = Convert.ToDateTime(_DR_["DOB"] == DBNull.Value ? string.Empty : _DR_["DOB"]).ToShortDateString(),
                            DOJ = Convert.ToDateTime(_DR_["DOJ"] == DBNull.Value ? string.Empty : _DR_["DOJ"]).ToShortDateString(),
                            JoiningAppliedFrom = Convert.ToDateTime(_DR_["JoiningAppliedFrom"] == DBNull.Value ? string.Empty : _DR_["JoiningAppliedFrom"]).ToShortDateString(),
                            DOL = _DR_["DOL"] == DBNull.Value ? string.Empty : _DR_["DOL"].ToString(),
                            DOR = _DR_["DOR"] == DBNull.Value ? string.Empty : _DR_["DOR"].ToString(),
                            PayGroupName =( _DR_["PayGroupName"] == DBNull.Value ? string.Empty : _DR_["PayGroupName"]).ToString(),
                            LeaveGroupName =(_DR_["LeaveGroupName"] == DBNull.Value ? string.Empty : _DR_["LeaveGroupName"]).ToString(),
                            DepartmentName = (_DR_["DepartmentName"] == DBNull.Value ? string.Empty: _DR_["DepartmentName"]).ToString(),
                            CostCentreName = (_DR_["CostCentreName"] ==DBNull.Value ?  string.Empty: _DR_["CostCentreName"]).ToString(),
                            GradeName   = (_DR_["GradeName"] == DBNull.Value ? string.Empty : _DR_["GradeName"]).ToString(),
                            DivisionName = (_DR_["DivisionName"] == DBNull.Value ? string.Empty : _DR_["DivisionName"]).ToString(),
                            DesignationName = (_DR_["DesignationName"] == DBNull.Value ? string.Empty : _DR_["DesignationName"]).ToString(),
                            CategoryName = (_DR_["CategoryName"] == DBNull.Value ? string.Empty: _DR_["CategoryName"]).ToString(),
                            LocationName = (_DR_["LocationName"] == DBNull.Value ? string.Empty : _DR_["LocationName"]).ToString(),
                            PTLocationName = Convert.ToString(_DR_["PTLocationName"] == DBNull.Value ? string.Empty : _DR_["PTLocationName"]),
                            TDSLocationName = Convert.ToString(_DR_["TDSLocationName"] == DBNull.Value ? (int?)null : _DR_["TDSLocationName"]),
                            State = _DR_["State"] == DBNull.Value ? string.Empty : _DR_["State"].ToString(),
                            PayModeName = Convert.ToString(_DR_["PayModeName"] == DBNull.Value ? string.Empty : _DR_["PayModeName"]),
                            
                            Bank = _DR_["Bank"] == DBNull.Value ? string.Empty : _DR_["Bank"].ToString(),
                            ACNo = _DR_["ACNo"] == DBNull.Value ? string.Empty : _DR_["ACNo"].ToString(),
                            IFSCCode = _DR_["IFSCCode"] == DBNull.Value ? string.Empty : _DR_["IFSCCode"].ToString(),
                            PFNo = _DR_["PFNo"] == DBNull.Value ? string.Empty : _DR_["PFNo"].ToString(),
                            UANNo = _DR_["UANNo"] == DBNull.Value ? string.Empty : _DR_["UANNo"].ToString(),
                            AadhaarNo = _DR_["AadhaarNo"] == DBNull.Value ? string.Empty : _DR_["AadhaarNo"].ToString(),
                            ESINo = _DR_["ESINo"] == DBNull.Value ? string.Empty : _DR_["ESINo"].ToString(),
                            FatherName = _DR_["FatherName"] == DBNull.Value ? string.Empty : _DR_["FatherName"].ToString(),
                            CompanyAddress1 = _DR_["CompanyAddress1"] == DBNull.Value ? string.Empty : _DR_["CompanyAddress1"].ToString(),
                            CompanyAddress2 = _DR_["CompanyAddress2"] == DBNull.Value ? string.Empty : _DR_["CompanyAddress2"].ToString(),
                            CompanyCity = _DR_["CompanyCity"] == DBNull.Value ? string.Empty : _DR_["CompanyCity"].ToString(),
                            CompanyState = _DR_["CompanyState"] == DBNull.Value ? string.Empty : _DR_["CompanyState"].ToString(),
                            OfficialEmailId = _DR_["OfficialEmailId"] == DBNull.Value ? string.Empty : _DR_["OfficialEmailId"].ToString(),
                            
                            MaritalStatus = Convert.ToString(_DR_["MaritalStatus"] == DBNull.Value ? string.Empty: _DR_["MaritalStatus"]),
                           
                            NoOfChildren = Convert.ToInt32(_DR_["NoOfChildren"] == DBNull.Value ? (int?)null : _DR_["NoOfChildren"]),
                           
                            ReimbursementPayMode = Convert.ToString(_DR_["ReimbursementPayMode"] == DBNull.Value ?string.Empty : _DR_["ReimbursementPayMode"]),
                          
                            ReimbursementBank = _DR_["ReimbursementBank"] == DBNull.Value ? string.Empty : _DR_["ReimbursementBank"].ToString(),
                            ReimbursementAcNo = _DR_["ReimbursementAcNo"] == DBNull.Value ? string.Empty : _DR_["ReimbursementAcNo"].ToString(),
                            PreCompanyPFNo = _DR_["PreCompanyPFNo"] == DBNull.Value ? string.Empty : _DR_["PreCompanyPFNo"].ToString(),
                            PreCompanyUANNo = _DR_["PreCompanyUANNo"] == DBNull.Value ? string.Empty : _DR_["PreCompanyUANNo"].ToString(),
                            NewJoineePensionEligibility = Convert.ToString(_DR_["NewJoineePensionEligibility"] == DBNull.Value ? (int?)null : _DR_["NewJoineePensionEligibility"]),
                            ProcessStatus = Convert.ToString(_DR_["ProcessStatus"] == DBNull.Value ? string.Empty : _DR_["ProcessStatus"]),
                            Active = Convert.ToString(_DR_["Active"] == DBNull.Value ? string.Empty : _DR_["Active"]),
                            EffectiveFrom = _DR_["EffectiveFrom"] == DBNull.Value ? string.Empty : _DR_["EffectiveFrom"].ToString(),
                            AppliedFrom = _DR_["AppliedFrom"] == DBNull.Value ? string.Empty : _DR_["AppliedFrom"].ToString(),
                            Col1 = _DR_["Col1"] == DBNull.Value ? string.Empty : _DR_["Col1"].ToString(),
                            Col2 = _DR_["Col2"] == DBNull.Value ? string.Empty : _DR_["Col2"].ToString(),
                            Col3 = _DR_["Col3"] == DBNull.Value ? string.Empty : _DR_["Col3"].ToString(),
                            Col4 = _DR_["Col4"] == DBNull.Value ? string.Empty : _DR_["Col4"].ToString(),
                            Col5 = _DR_["Col5"] == DBNull.Value ? string.Empty : _DR_["Col5"].ToString(),
                            Col6 = _DR_["Col6"] == DBNull.Value ? string.Empty : _DR_["Col6"].ToString(),
                            Col7 = _DR_["Col7"] == DBNull.Value ? string.Empty : _DR_["Col7"].ToString(),
                            Col8 = _DR_["Col8"] == DBNull.Value ? string.Empty : _DR_["Col8"].ToString(),
                            Col9 = _DR_["Col9"] == DBNull.Value ? string.Empty : _DR_["Col9"].ToString(),
                            Col10 = _DR_["Col10"] == DBNull.Value ? string.Empty : _DR_["Col10"].ToString(),
                          
                            PANNo = _DR_["PANNo"] == DBNull.Value ? string.Empty : _DR_["PANNo"].ToString(),
                            LevelGroupName = Convert.ToString(_DR_["LevelGroupName"] == DBNull.Value ? string.Empty : _DR_["LevelGroupName"]),
                            ReimbursementIFSCCode = _DR_["ReimbursementIFSCCode"] == DBNull.Value ? string.Empty : _DR_["ReimbursementIFSCCode"].ToString(),
                            IsPFApplicable = Convert.ToBoolean(_DR_["IsPFApplicable"] == DBNull.Value ? false : _DR_["IsPFApplicable"]),
                            IsESIApplicable = Convert.ToBoolean(_DR_["IsESIApplicable"] == DBNull.Value ? false : _DR_["IsESIApplicable"]),
                            IsPensionApplicable = Convert.ToBoolean(_DR_["IsPensionApplicable"] == DBNull.Value ? false : _DR_["IsPensionApplicable"]),
                            IsError= Convert.ToBoolean(_DR_["IsError"] == DBNull.Value ? false : _DR_["IsError"]),
                            ErrorDesc = Convert.ToString(_DR_["ErrorDesc"] == DBNull.Value ? string.Empty : _DR_["ErrorDesc"]),

                            TitleId = Convert.ToInt32(_DR_["TitleId"] == DBNull.Value ? (int?)null : _DR_["TitleId"]),
                            PayGroupId = Convert.ToInt32(_DR_["PayGroupId"] == DBNull.Value ? (int?)null : _DR_["PayGroupId"]),
                            LeaveGroupId = Convert.ToInt32(_DR_["LevelGroupId"] == DBNull.Value ? (int?)null : _DR_["LevelGroupId"]),
                            DepartmentID = Convert.ToInt32(_DR_["DepartmentID"] == DBNull.Value ? (int?)null : _DR_["DepartmentID"]),
                            CostCentreId = Convert.ToInt32(_DR_["CostCentreId"] == DBNull.Value ? (int?)null : _DR_["CostCentreId"]),
                            GradeId = Convert.ToInt32(_DR_["GradeId"] == DBNull.Value ? (int?)null : _DR_["GradeId"]),
                            DivisionId = Convert.ToInt32(_DR_["DivisionId"] == DBNull.Value ? (int?)null : _DR_["DivisionId"]),
                            DesignationId = Convert.ToInt32(_DR_["DesignationId"] == DBNull.Value ? (int?)null : _DR_["DesignationId"]),
                            CategoryId = Convert.ToInt32(_DR_["CategoryId"] == DBNull.Value ? (int?)null : _DR_["CategoryId"]),
                            LocationId = Convert.ToInt32(_DR_["LocationId"] == DBNull.Value ? (int?)null : _DR_["LocationId"]),
                            PTLocationId = Convert.ToInt32(_DR_["PTLocationId"] == DBNull.Value ? (int?)null : _DR_["PTLocationId"]),
                            TDSLocationId = Convert.ToInt32(_DR_["TDSLocationId"] == DBNull.Value ? (int?)null : _DR_["TDSLocationId"]),
                            StateId = Convert.ToInt32(_DR_["StateId"] == DBNull.Value ? (int?)null : _DR_["StateId"]),
                            PayModeId = Convert.ToInt32(_DR_["PayModeId"] == DBNull.Value ? (int?)null : _DR_["PayModeId"]),
                            BankId = Convert.ToInt32(_DR_["BankId"] == DBNull.Value ? (int?)null : _DR_["BankId"]),
                            MaritalStatusId = Convert.ToInt32(_DR_["MaritalStatusId"] == DBNull.Value ? (int?)null : _DR_["MaritalStatusId"]),
                            ReimbursementPayModeId = Convert.ToInt32(_DR_["ReimbursementPayModeId"] == DBNull.Value ? (int?)null : _DR_["ReimbursementPayModeId"]),
                            ReimbursementBankId = Convert.ToInt32(_DR_["ReimbursementBankId"] == DBNull.Value ? (int?)null : _DR_["ReimbursementBankId"]),
                            ProcessStatusId = Convert.ToInt32(_DR_["ProcessStatusId"] == DBNull.Value ? (int?)null : _DR_["ProcessStatusId"]),
                            ActiveStatusId = Convert.ToInt32(_DR_["ActiveStatusId"] == DBNull.Value ? (int?)null : _DR_["ActiveStatusId"]),
                            LevelGroupId = Convert.ToInt32(_DR_["LevelGroupId"] == DBNull.Value ? (int?)null : _DR_["LevelGroupId"])



                        });
                    }
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _EMPMODL_;
            }
        }



        public List<EmployeesModel> getEmployeesList(string parameter,string pSQLConString)
        {
            CommonRepository repo = new CommonRepository();
            List<EmployeesModel> _EMPMODL_ = new List<EmployeesModel>();
            string _QryStr_ = string.Empty;

            SqlConnection _SQLCON_ = repo.OpenSQLConnection(pSQLConString);

            _QryStr_ = "select e.Id,EmpCode,ClientCode,Title,e.Name,MiddleName,LastName,Gender,DOB,DOJ,JoiningAppliedFrom,DOL,DOR,PayGroupId,LeaveGroupId,DepartmentID,CostCentreId,GradeId,DivisionId,DesignationId,CategoryId,LocationId,PTLocationId,TDSLocationId,State,PayModeId,Bank,ACNo,IFSCCode,PFNo,UANNo,AadhaarNo,ESINo,FatherName,CompanyAddress1,CompanyAddress2,CompanyCity,CompanyState,OfficialEmailId,MaritalStatusId,NoOfChildren,ReimbursementPayModeId,ReimbursementBank,ReimbursementAcNo,PreCompanyPFNo,PreCompanyUANNo,NewJoineePensionEligibility,ProcessStatusId,ActiveStatusId,IncEffectiveFrom,IncAppliedFrom,Col1,Col2,Col3,Col4,Col5,Col6,Col7,Col8,Col9,Col10,CreatedOn,CreatedBy,PANNo,LevelGroupId,ReimbursementIFSCCode,IsPFApplicable,IsESIApplicable,IsPensionApplicable,DM.Name as Department from Employees e" +
                     " left Join DepartmentMaster DM on  e.DepartmentID=DM.Id   where empcode like '%" + parameter + "%'  or e.Name like '%"+parameter+"%'";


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
                        _EMPMODL_.Add(new EmployeesModel
                        {

                            Id = Convert.ToInt32(_DR_["Id"] == DBNull.Value ? 0 : _DR_["Id"]),
                            EmpCode = _DR_["EmpCode"].ToString(),
                            ClientCode = _DR_["ClientCode"].ToString(),
                            Title = _DR_["Title"].ToString(),
                            Name = _DR_["Name"].ToString(),
                            MiddleName = _DR_["MiddleName"].ToString(),
                            LastName = _DR_["LastName"].ToString(),
                            Gender = _DR_["Gender"].ToString(),
                            DOB = Convert.ToDateTime(_DR_["DOB"]).ToShortDateString(),
                            DOJ = Convert.ToDateTime(_DR_["DOJ"]).ToShortDateString(),
                            JoiningAppliedFrom = Convert.ToDateTime(_DR_["JoiningAppliedFrom"]).ToShortDateString(),
                            DOL = _DR_["DOL"].ToString(),
                            DOR = _DR_["DOR"].ToString(),
                            PayGroupId = _DR_["PayGroupId"].ToString(),
                            LeaveGroupId = _DR_["LeaveGroupId"].ToString(),
                            DepartmentID = _DR_["DepartmentID"].ToString(),
                            CostCentreId = _DR_["CostCentreId"].ToString(),
                            GradeId = _DR_["GradeId"].ToString(),
                            DivisionId = _DR_["DivisionId"].ToString(),
                            DesignationId = _DR_["DesignationId"].ToString(),
                            CategoryId = _DR_["CategoryId"].ToString(),
                            LocationId = _DR_["LocationId"].ToString(),
                            PTLocationId = _DR_["PTLocationId"].ToString(),
                            TDSLocationId = _DR_["TDSLocationId"].ToString(),
                            State = _DR_["State"].ToString(),
                            PayModeId = _DR_["PayModeId"].ToString(),
                            Bank = _DR_["Bank"].ToString(),
                            ACNo = _DR_["ACNo"].ToString(),
                            IFSCCode = _DR_["IFSCCode"].ToString(),
                            PFNo = _DR_["PFNo"].ToString(),
                            UANNo = _DR_["UANNo"].ToString(),
                            AadhaarNo = _DR_["AadhaarNo"].ToString(),
                            ESINo = _DR_["ESINo"].ToString(),
                            FatherName = _DR_["FatherName"].ToString(),
                            CompanyAddress1 = _DR_["CompanyAddress1"].ToString(),
                            CompanyAddress2 = _DR_["CompanyAddress2"].ToString(),
                            CompanyCity = _DR_["CompanyCity"].ToString(),
                            CompanyState = _DR_["CompanyState"].ToString(),
                            OfficialEmailId = _DR_["OfficialEmailId"].ToString(),
                            MaritalStatusId = _DR_["MaritalStatusId"].ToString(),
                            NoOfChildren = Convert.ToInt32(_DR_["NoOfChildren"] == DBNull.Value ? 0 : _DR_["NoOfChildren"]),
                            ReimbursementPayModeId = _DR_["ReimbursementPayModeId"].ToString(),
                            ReimbursementBank = _DR_["ReimbursementBank"].ToString(),
                            ReimbursementAcNo = _DR_["ReimbursementAcNo"].ToString(),
                            PreCompanyPFNo = _DR_["PreCompanyPFNo"].ToString(),
                            PreCompanyUANNo = _DR_["PreCompanyUANNo"].ToString(),
                            NewJoineePensionEligibility = Convert.ToBoolean(_DR_["NewJoineePensionEligibility"] == DBNull.Value ? false : _DR_["NewJoineePensionEligibility"]),
                            ProcessStatusId = _DR_["ProcessStatusId"].ToString(),
                            ActiveStatusId = _DR_["ActiveStatusId"].ToString(),
                            IncEffectiveFrom = _DR_["IncEffectiveFrom"].ToString(),
                            IncAppliedFrom = _DR_["IncAppliedFrom"].ToString(),
                            Col1 = _DR_["Col1"].ToString(),
                            Col2 = _DR_["Col2"].ToString(),
                            Col3 = _DR_["Col3"].ToString(),
                            Col4 = _DR_["Col4"].ToString(),
                            Col5 = _DR_["Col5"].ToString(),
                            Col6 = _DR_["Col6"].ToString(),
                            Col7 = _DR_["Col7"].ToString(),
                            Col8 = _DR_["Col8"].ToString(),
                            Col9 = _DR_["Col9"].ToString(),
                            Col10 = _DR_["Col10"].ToString(),
                            CreatedOn = _DR_["CreatedOn"].ToString(),
                            CreatedBy = _DR_["CreatedBy"].ToString(),
                            PANNo = _DR_["PANNo"].ToString(),
                            LevelGroupId = _DR_["LevelGroupId"].ToString(),
                            ReimbursementIFSCCode = _DR_["ReimbursementIFSCCode"].ToString(),
                            IsPFApplicable = Convert.ToBoolean(_DR_["IsPFApplicable"] == DBNull.Value ? false : _DR_["IsPFApplicable"]),
                            IsESIApplicable = Convert.ToBoolean(_DR_["IsESIApplicable"] == DBNull.Value ? false : _DR_["IsESIApplicable"]),
                            IsPensionApplicable = Convert.ToBoolean(_DR_["IsPensionApplicable"] == DBNull.Value ? false : _DR_["IsPensionApplicable"]),
                            DepartmentName = _DR_["Department"].ToString(),

                        });
                    }
                }
                else
                {
                    throw new ApplicationException("No record has been found.");
                }

                _DR_.Close();
                _DR_ = null;

                return _EMPMODL_;
            }
        }

        public void ExecuteRawQueryString(string QueryString, string IpAddress, string _SQLConStr)
        {
            CommonRepository repo = new CommonRepository();
            string _QryStr_ = string.Empty;
            
            try
            {
                SqlConnection _SQLCON_ = repo.OpenSQLConnection(_SQLConStr);

                using (SqlCommand _SQLCMD_ = new SqlCommand(QueryString))
                {
                    _SQLCMD_.Connection = _SQLCON_;
                    _SQLCMD_.CommandTimeout = 0;
                    _SQLCMD_.CommandType = System.Data.CommandType.Text;
                    _SQLCMD_.ExecuteNonQuery();
                    
                }
                _SQLCON_.Close();
                
            }
            catch(Exception ex)
            {
                throw;
            }
            finally
            {
               
            }
        }

        public void EmployeeDumpEmpCodeDuplicateCheck(string IpAddress,string pSQLConnectionString)
        {
            try
            {

                string Qurerystr = string.Format( @"update dbo.[EmployeeImportDump] set ErrorDesc='',IsError=0 where IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE EMPLOYEE CODE.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,EmpCode, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' GROUP BY EmpCode
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- EMPLOYEE CODE ALREADY IN MASTER.'
                                    WHERE EmpCode IN ( SELECT EmpCode FROM [DBO].[Employees] ) and IPaddress='{0}'



                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Pay Group NOT IN Pay Group Master.'
                                    WHERE PayGroupName NOT IN ( SELECT [Name] FROM [DBO].[PayGroupMaster] ) and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Title NOT IN Title Master.'
                                    WHERE Title NOT IN ( SELECT [Name] FROM [DBO].[TitleMaster] ) and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Leave Group NOT IN Leave Group Master.'
                                    WHERE LeaveGroupName NOT IN ( SELECT [Name] FROM [DBO].[LeaveGroupMaster] ) and (LeaveGroupName is not null or LeaveGroupName <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Department NOT IN Department Master.'
                                    WHERE DepartmentName NOT IN ( SELECT [Name] FROM [DBO].[DepartmentMaster] ) and (DepartmentName is not null or DepartmentName <> '') and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- CostCentre NOT IN CostCentre Master.'
                                    WHERE CostCentreName NOT IN ( SELECT [Name] FROM [DBO].CostCentreMaster ) and (CostCentreName is not null or CostCentreName <> '') and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Grade NOT IN Grade Master.'
                                    WHERE GradeName NOT IN ( SELECT [Name] FROM [DBO].GradeMaster ) and (GradeName is not null or GradeName <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Division NOT IN Division Master.'
                                    WHERE DivisionName NOT IN ( SELECT [Name] FROM [DBO].DivisionMAster ) and (DivisionName is not null or DivisionName <> '') and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Designation NOT IN Designation Master.'
                                    WHERE DesignationName NOT IN ( SELECT [Name] FROM [DBO].DesignationMaster ) and (DesignationName is not null or DesignationName <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Category NOT IN Category Master.'
                                    WHERE CategoryName NOT IN ( SELECT [Name] FROM [DBO].CategoryMaster ) and (CategoryName is not null or CategoryName <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- LOCATION NOT IN Location Master.'
                                    WHERE LocationName NOT IN ( SELECT [Name] FROM [DBO].[LocationMaster] ) and (LocationName is not null or LocationName <> '') and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- PT Location NOT IN PT Location Master.'
                                    WHERE PTLocationName NOT IN ( SELECT [Name] FROM [DBO].PTLocationMaster ) and (PTLocationName is not null or PTLocationName <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- TDS Location NOT IN TDS Location Master.'
                                    WHERE TDSLocationName NOT IN ( SELECT [Name] FROM [DBO].TDSLocationMaster ) and (TDSLocationName is not null or TDSLocationName <> '') and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Pay Mode NOT IN Pay Mode Master.'
                                    WHERE PayModeName NOT IN ( SELECT [Name] FROM [DBO].PayModeMaster ) and (PayModeName is not null or PayModeName <> '') and IPaddress='{0}'



                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Bank NOT IN Bank Master.'
                                    WHERE Bank NOT IN ( SELECT [Name] FROM [DBO].BankMaster ) and (Bank is not null or Bank <> '') and IPaddress='{0}'




                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Marital Status NOT IN Marital Status Master.'
                                    WHERE MaritalStatus NOT IN ( SELECT [Name] FROM [DBO].MaritalStatusMaster ) and (MaritalStatus is not null or MaritalStatus <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Reimbursement Pay Mode NOT IN Reimbursement Pay Mode Master.'
                                    WHERE ReimbursementPayMode NOT IN ( SELECT [Name] FROM [DBO].PayModeMaster ) and (ReimbursementPayMode is not null or ReimbursementPayMode <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Reimbursement Bank NOT IN Reimbursement Bank Master.'
                                    WHERE ReimbursementBank NOT IN ( SELECT [Name] FROM [DBO].BankMaster ) and (ReimbursementBank is not null or ReimbursementBank <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Process Status NOT IN Process Status Master.'
                                    WHERE ProcessStatus NOT IN ( SELECT [Name] FROM [DBO].ProcessStatusMaster ) and (ProcessStatus is not null or ProcessStatus <> '') and IPaddress='{0}'



                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Active Status NOT IN Active Status Master.'
                                    WHERE Active NOT IN ( SELECT [Name] FROM [DBO].ActiveStatusMAster ) and (Active is not null or LeaveGroupName <> '') and IPaddress='{0}'

                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Level Group NOT IN Level Group Master.'
                                    WHERE LevelGroupName NOT IN ( SELECT [Name] FROM [DBO].LevelMaster ) and (LevelGroupName is not null or LevelGroupName <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- State NOT IN State Master.'
                                    WHERE State NOT IN ( SELECT [Name] FROM [DBO].StateMaster ) and (State is not null or State <> '') and IPaddress='{0}'


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE PF NO.' WHERE  IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,PFNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}'and (PFNO IS NOT NULL OR PFNO <> '' ) GROUP BY PFNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- PF NO ALREADY IN EMPLOYEE MASTER.'
                                    WHERE  IPaddress='{0}' and PFNO IN ( SELECT PFNO FROM [DBO].[Employees] where (PFNO IS NOT NULL OR PFNO <> '' ))




                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE UAN No.' WHERE IPaddress='{0}' and  Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,UANNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (UANNo IS NOT NULL OR UANNo <> '' ) GROUP BY UANNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- UAN No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and UANNo IN ( SELECT UANNo FROM [DBO].[Employees] where (UANNo IS NOT NULL OR UANNo <> '' ))







                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE Aadhaar No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,AadhaarNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (AadhaarNo IS NOT NULL OR AadhaarNo <> '' ) GROUP BY AadhaarNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Aadhaar No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and AadhaarNo IN ( SELECT AadhaarNo FROM [DBO].[Employees] where (AadhaarNo IS NOT NULL OR AadhaarNo <> '' ))







                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE PAN No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,PANNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (PANNo IS NOT NULL OR PANNo <> '' ) GROUP BY PANNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- PAN No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and PANNo IN ( SELECT PANNo FROM [DBO].[Employees] where (PANNo IS NOT NULL OR PANNo <> '' ))







                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE ESI No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,ESINo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (ESINo IS NOT NULL OR ESINo <> '' ) GROUP BY ESINo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- ESI No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and ESINo IN ( SELECT ESINo FROM [DBO].[Employees] where (ESINo IS NOT NULL OR ESINo <> '' ))



                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE A/C No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,ACNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (ACNo IS NOT NULL OR ACNo <> '' ) GROUP BY ACNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- A/C No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and ACNo IN ( SELECT ACNo FROM [DBO].[Employees] where (ACNo IS NOT NULL OR ACNo <> '' ))






                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE Reimbursement A/C No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,ReimbursementAcNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (ReimbursementAcNo IS NOT NULL OR ReimbursementAcNo <> '' ) GROUP BY ReimbursementAcNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Reimbursement A/C No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and ReimbursementAcNo IN ( SELECT ReimbursementAcNo FROM [DBO].[Employees] where (ReimbursementAcNo IS NOT NULL OR ReimbursementAcNo <> '' ))





                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE Previous Company PF No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,PreCompanyPFNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (PreCompanyPFNo IS NOT NULL OR PreCompanyPFNo <> '' ) GROUP BY PreCompanyPFNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Previous Company PF No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and PreCompanyPFNo IN ( SELECT PreCompanyPFNo FROM [DBO].[Employees] where (PreCompanyPFNo IS NOT NULL OR PreCompanyPFNo <> '' ))




                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE Previous Company UAN No.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,PreCompanyUANNo, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (PreCompanyUANNo IS NOT NULL OR PreCompanyUANNo <> '' ) GROUP BY PreCompanyUANNo
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Previous Company UAN No ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and PreCompanyUANNo IN ( SELECT PreCompanyUANNo FROM [DBO].[Employees] where (PreCompanyUANNo IS NOT NULL OR PreCompanyUANNo <> '' ))





                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1 , ErrorDesc = ErrorDesc + '- DUPLICATE Official EmailId.' WHERE IPaddress='{0}' and Id IN (
                                    SELECT ID FROM (
                                    SELECT MAX(ID) AS ID ,OfficialEmailId, Count(*) AS TOTALCOUNT FROM  [DBO].[EmployeeImportDump] where IPaddress='{0}' and (OfficialEmailId IS NOT NULL OR OfficialEmailId <> '' ) GROUP BY OfficialEmailId
                                    HAVING COUNT(*) > 1 ) AS X ) 


                                    UPDATE [DBO].[EmployeeImportDump] SET IsError = 1, ErrorDesc = ErrorDesc + '- Official EmailId ALREADY IN EMPLOYEE MASTER.'
                                    WHERE IPaddress='{0}' and OfficialEmailId IN ( SELECT OfficialEmailId FROM [DBO].[Employees] where (OfficialEmailId IS NOT NULL OR OfficialEmailId <> '' ))



                                    UPDATE EMPLOYEEIMPORTDUMP SET IsError = 1 , ErrorDesc = ErrorDesc + '- Employee is a minor.' WHERE DATEDIFF ( YY, DOB, DOJ ) <= 18 and IPaddress='{0}'

                                 
                                     ",IpAddress);

                SqlConnection pSQLCON = OpenSQLConnection(pSQLConnectionString);
                SqlCommand cmd = new SqlCommand(Qurerystr, pSQLCON);
                cmd.ExecuteNonQuery();
                pSQLCON.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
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



    }
}
