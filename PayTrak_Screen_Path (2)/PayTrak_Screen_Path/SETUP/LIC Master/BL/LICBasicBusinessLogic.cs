using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PayTrak.Repository;

namespace PayTrak.BusinessLogic
{
    public class LICBasicBusinessLogic
    {
        LICBasicRepository _LMR_ = new LICBasicRepository();
        public LICBasicDetialModel SearchByName(int pDescription, string pSQLConString)
        {
           
            return _LMR_.SearchByName(pDescription, pSQLConString);
        }
        public void InsertIntoLICBasic(LICBasicDetialModel model, string _SQLConStr)
        {
            _LMR_.InsertIntoDatabase(model, _SQLConStr);
        }
        public void UpdateIntoLICBasic(LICBasicDetialModel model, string _SQLConStr)
        {
            _LMR_.UpdateInToDatabase(model, _SQLConStr);
        }
        public List<CommonMasterModel> GetSearchList(string pDescription, string pSQLConString)
        {
            return _LMR_.SearchGetList(pDescription, pSQLConString);
        }
        public List<LICBasicDetialModel> GetAllrecord(string pSQLConString)
        {
            return _LMR_.GetAllRecord( pSQLConString);
        }


    }
}
