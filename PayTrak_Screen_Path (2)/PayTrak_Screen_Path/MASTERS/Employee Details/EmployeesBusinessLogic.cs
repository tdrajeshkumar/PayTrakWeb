using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PayTrak.Repository;

namespace PayTrak.BusinessLogic
{
    public class EmployeesBusinessLogic
    {
        EmployeesRepository _EMPREPO_ = new EmployeesRepository();

        public void InsertIntEmployees(EmployeesModel model, string _SQLConStr)
        {
            _EMPREPO_.InsertIntoDatabase(model, _SQLConStr);
        }
        public void UpdateIntoEmployees(EmployeesModel model, string _SQLConStr)
        {           
            _EMPREPO_.UpdateIntoDatabase(model, _SQLConStr);
        }
        public EmployeesModel SearchByShortName(int pDescription, string pSQLConString)
        {
            return _EMPREPO_.SearchByShortName(pDescription, pSQLConString);
        }

        public EmployeeValidationModel EmployeeCodeVerification(string ColumnName, string pDescription,string Conditionstring, string pSQLConString)
        {
            return _EMPREPO_.EmployeeValidation(ColumnName, pDescription, Conditionstring, pSQLConString);
        }

        public List<EmpDetailModel> SearchGetList(string Searchtxt, string _SQLConStr)
        {
            return _EMPREPO_.SearchGetList(Searchtxt, _SQLConStr);
        }

        public int GetId(string Empcode,string _SQLConStr)
        {
           return _EMPREPO_.GetEmpId(Empcode, _SQLConStr);
        }
        public List<EmployeesModel> getEmployeesList(string parameter,string _SQLConStr)
        {
           return _EMPREPO_.getEmployeesList(parameter,_SQLConStr);
        }
        public List<EmployeesImportModel> getImportList(string qry,string _SQLConStr)
        {
            return _EMPREPO_.getImportList(qry,_SQLConStr);
        }
        public void EmployeeDumpEmpCodeDuplicateCheck(string IpAddress,string _SQLConStr)
        {
             _EMPREPO_.EmployeeDumpEmpCodeDuplicateCheck(IpAddress,_SQLConStr);
        }

        public void ExecuteRawQueryString(string QueryString, string IpAddress, string _SQLConStr)
        {
            _EMPREPO_.ExecuteRawQueryString(QueryString,IpAddress, _SQLConStr);
        }

       

    }
}
