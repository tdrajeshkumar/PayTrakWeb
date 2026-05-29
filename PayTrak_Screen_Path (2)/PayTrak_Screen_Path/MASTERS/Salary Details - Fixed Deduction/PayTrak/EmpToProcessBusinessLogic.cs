using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PayTrak.Repository;


namespace PayTrak.BusinessLogic
{
    public class EmpToProcessBusinessLogic
    {
        public void InsertintoEmpProcess(string ProcessTable,List<EmpToProcessModel> EmpProcessList, string _SQLConStr)
        {
            EmpToProcessRepository repo = new EmpToProcessRepository();
            repo.InsertintoEmpProcess(ProcessTable,EmpProcessList, _SQLConStr);
        }
    }
}
