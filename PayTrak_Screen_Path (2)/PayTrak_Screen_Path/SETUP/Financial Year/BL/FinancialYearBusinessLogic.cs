using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PayTrak.Repository;

namespace PayTrak.BusinessLogic
{
    public class FinancialYearBusinessLogic
    {
        FinancialYearRepository FYBL = new FinancialYearRepository();

        public void InsertIntoFyYear(FinancialYearModel model, string _SQLConStr)
        {
            FYBL.InsertIntoFYDatabase(model, _SQLConStr);
        }
        public void UpdateIntoFyYear(FinancialYearModel model, string _SQLConStr)
        {
            FYBL.UpdateInToFYDatabase(model, _SQLConStr);
        }
        public List<FinancialYearModel> GetAllRecord(string _SQLConStr)
        {
            return FYBL.GetAllRecord(_SQLConStr);
        }
        public FinancialYearModel SearchByShortName(int pDescription, string pSQLConString)
        {
            return FYBL.SearchByShortName(pDescription, pSQLConString);
        }
        public bool RecordCount(string pSQLConString)
        {
            return FYBL.GetRecordCount(pSQLConString);
        }
        public FinancialYearModel getFinancialYear(string pSQLConString)
        {
            return FYBL.getFinancialYear(pSQLConString);
        }
    }
}
