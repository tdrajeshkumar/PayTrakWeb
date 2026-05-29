using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PayTrak.Repository;

namespace PayTrak.BusinessLogic
{
    public class ComponentMasterBusinessLogic
    {
        ComponentMasterRepository CMR = new ComponentMasterRepository();
        public ComponenetMasterList SearchByName(string pDescription, string pSQLConString)
        {
            
            return CMR.SearchByName(pDescription, pSQLConString);
        }

        public PayGroupList PayGroupDetail( string pSQLConString)
        {
            return CMR.GetPayGroupDetail(pSQLConString);
        }

        public List<PayGroupDetails> GetEditPayGroup(int Id,string pSQLConString)
        {
            return CMR.GetPayGroupDetailEdit(Id, pSQLConString);
        }
        public void InsertIntoPayGroupDetail(List<PayGroupDetails> model,string Deletestring,string pSQLConString)
        {
            CMR.InsertIntoPayGroupDetail(model,Deletestring, pSQLConString);
        }


        public void InsertIntoComponentMaster(ComponentMasterModel model,List<Formulamodle> listformula, string _SQLConStr)
        {
            CMR.InsertIntoDatabase(model, listformula, _SQLConStr);
        }
        public void InsertFormulaHistory(FormulaComponent model, string _SQLConStr)
        {
            CMR.InsertFormulaHistory(model, _SQLConStr);
        }
        public void UpdateFormulaHistory(FormulaComponent model, string _SQLConStr)
        {
            CMR.UpdateFormulaHistory(model, _SQLConStr);
        }

        public void UpdateIntoComponentMaster(ComponentMasterModel model,List<Formulamodle> listformula, string _SQLConStr)
        {
            CMR.UpdateIntoDatabase(model,listformula, _SQLConStr);
        }
        //public void InsertPayGroupDetail(int PaygroupId,int id, string pSQLConString)
        //{
        //    ComponentMasterRepository _SMR_ = new ComponentMasterRepository();
        //    _SMR_.InsertPaygroupDetail(PaygroupId, id, pSQLConString);
        //}
        //public void DeletePayGroupDetail(int PaygroupId, int id, string pSQLConString)
        //{
        //    ComponentMasterRepository _SMR_ = new ComponentMasterRepository();
        //    _SMR_.DeletePaygroupDetail(PaygroupId, id, pSQLConString);
        //}
        public List<ComponentMasterModel> getComponentMasterData(string constr, string _SQLConStr)
        {
            return CMR.getComponentMasterData(constr, _SQLConStr);
        }


        public void InsertIntoTaxComponentMaster(TaxComponentModel model, string _SQLConStr)
        {
            CMR.InsertIntoTaxComponentDatabase(model, _SQLConStr);
        }
        
        public void UpdateIntoTaxComponentMaster(TaxComponentModel model, string _SQLConStr)
        {
            CMR.UpdateIntoTaxComponentDatabase(model, _SQLConStr);
        }

        public TaxComponentMasterList SearchByTaxComponentName(string pDescription, string pSQLConString)
        {

            return CMR.SearchByTaxComponentName(pDescription, pSQLConString);
        }
        public List<TaxComponentModel> GetAllTaxComponents(string _SQLConStr)
        {
            return CMR.GetAllTaxComponents(_SQLConStr);
        }


        public List<Formulamodle> getformula(string Description,string _SQLConStr)
        {
            return CMR.GetForulaDetail(Description,_SQLConStr);
        }


    }
}
