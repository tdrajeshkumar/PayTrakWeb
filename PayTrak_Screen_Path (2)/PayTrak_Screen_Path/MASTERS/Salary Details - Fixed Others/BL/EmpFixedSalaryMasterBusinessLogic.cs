using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using PayTrak.Repository;
namespace PayTrak.BusinessLogic
{
    public class EmpFixedSalaryMasterBusinessLogic
    {
        EmpFixedSalaryMasterRepository _EMPFIXSALREPO_ = new EmpFixedSalaryMasterRepository();

        public EmpPayGroupSearchModel SearchPayGroupDetail(int Id, string pSQLConString)
        {           
            return _EMPFIXSALREPO_.SearchByShortName(Id, pSQLConString);
        }
        public EmpDetailList EmployeeSchemaDetail(int PayGroup, string Empcode,string Notinempcode, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.SearchEmployee(PayGroup, Empcode, Notinempcode, pSQLConstring);
        }

        public DataSet GetComponent(int PayGroup, int Type,int cType, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.GetComponent(PayGroup, Type, cType, pSQLConstring);
        }
        public DataSet EmpFixedSalaryComponent(int PayGroup, int Type, int cType, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.EmpFixedSalaryComponent(PayGroup, Type, cType, pSQLConstring);
        }

        public DataSet GetHeader(int PayGroup, int Type, int cType, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.GetHeader(PayGroup, Type, cType, pSQLConstring);
        }
        public DataSet GetReimbursement(int PayGroup, int Type, int cType, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.GetReimbursementheader(PayGroup, Type, cType, pSQLConstring);
        }
        public DataSet GetReimbursementClaim(int PayGroup, int Type, int cType, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.GetReimbursementClaimheader(PayGroup, Type, cType, pSQLConstring);
        }
        public DataSet EmployeeComponentDetail(int PayGroup,int ComponenetType,string Empcode,int calculationtypeid,string pSQLConstring,DateTime WagePeriodFrom,DateTime WagePeriodTo)
        {
            return _EMPFIXSALREPO_.SearchEmployeeWithComponent(PayGroup, ComponenetType, Empcode,calculationtypeid, pSQLConstring, WagePeriodFrom, WagePeriodTo);
        }
        public DataSet getEmployeeVariableDetail(int PayGroup, int ComponenetType, string Empcode,string TableName,string pSQLConstring, DateTime WagePeriodFrom, DateTime WagePeriodTo)
        {
            return _EMPFIXSALREPO_.getEmployeeVariableDetail(PayGroup, ComponenetType, Empcode, TableName, pSQLConstring, WagePeriodFrom, WagePeriodTo);
        }
        public DataSet EmployeeComponentAllDetail(int PayGroup, int ComponenetType,int calcualtion, string pSQLConstring,DateTime WagePeriodFrom, DateTime WagePeriodTo)
        {
            return _EMPFIXSALREPO_.SearchAllEmployeeWithComponent(PayGroup, ComponenetType, calcualtion,  pSQLConstring, WagePeriodFrom, WagePeriodTo);
        }
        public DataSet getAllVariableEarning(int PayGroup, int ComponenetType,string TableName, string pSQLConstring, DateTime WagePeriodFrom, DateTime WagePeriodTo)
        {
            return _EMPFIXSALREPO_.getAllVariableEarning(PayGroup, ComponenetType, TableName, pSQLConstring, WagePeriodFrom, WagePeriodTo);
        }
        public List<EmpFixedSalaryMasterModel> getEmployeeFixedSalaryMaster(string _SQLConStr)
        {
            return _EMPFIXSALREPO_.getEmployeeFixedSalaryMaster(_SQLConStr);
        }
        public void InsertIntoEmployeeFixedSalaryMaster(List<EmpFixedSalaryMasterModel> _EMPFIXSAL_, string Constring)
        {
              _EMPFIXSALREPO_.InsertIntoEmployeeFixedSalaryMaster(_EMPFIXSAL_, Constring);
        }
        public DataSet GetImportTableHeaders(int PayGroup, string TName, string pSQLConstring)
        {
            return _EMPFIXSALREPO_.GetImportTableHeaders(PayGroup, TName, pSQLConstring);
        }

    }
}
