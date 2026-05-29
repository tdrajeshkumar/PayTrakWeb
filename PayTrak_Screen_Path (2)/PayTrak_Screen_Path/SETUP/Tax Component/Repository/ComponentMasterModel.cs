using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayTrak.Repository
{
    public class ComponentMasterModel
    {
        public int      Id                  { get; set; }
        public string   Name                { get; set; }
        public string   ShortName           { get; set; }
        public string   GLCode              { get; set; }
        public bool     ProRata             { get; set; }
        public bool     Arrears             { get; set; }
        public string   ComponentTypeId     { get; set; }
        public string   DataTypeId          { get; set; }
        public string   CalculationTypeId   { get; set; }
        public string   Formula             { get; set; }
        public string   ListValues          { get; set; }
        public string   SequenceOrder       { get; set; }
        public bool     ShowInPayReg        { get; set; }
        public bool     Abstract_CTC        { get; set; }
        public bool     ESI                 { get; set; }
        public string   RoundOffTo          { get; set; }
        public byte     RoundOffValue       { get; set; }
        public bool     CarryForward        { get; set; }
        public bool     ShowInPaySlip       { get; set; }
        public bool     AffectedByUnpaid    { get; set; }
        public bool     AffectedByHalfPaid  { get; set; }
        public bool     AffectedByQtrPaid   { get; set; }
        public bool     TakenForEncash      { get; set; }
        public string   CreatedBy           { get; set; }
        public bool chkImport { get; set; }
        public List<PayGroupMaster> PayGroupDetails { get; set; }

        public bool chkIsFormulaMultiPayGroup { get; set; }
    }

    public class PayGroupMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
    }

    public class PayGroupList
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public List<PayGroupMaster> PayGroupDetails { get; set; }

    }


    public class PayGroupDetails
    {
        public int Id { get; set; }
        public int PayGroupId { get; set; }
        public int ComponentId { get; set; }
    }

    public class FormulaComponent
    {
        public int Id { get; set; }
        public int ComponentId { get; set; }
        public string ShortName { get; set; }
        public string FinancialYear { get; set;}
        public string FinancialStart { get; set; }
        public string FinancialEnd { get; set; }
        public string FuncitonName { get; set; }
        public string Formula { get; set; }
        public DateTime DateOFChange { get; set; }
    }

    public class ComponenetMasterList
    {     
        public List<ComponentModel> ComponentDetail { get; set; }
    }

    public class ComponentModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string GLCode { get; set; }
        public bool ProRata { get; set; }
        public bool Arrears { get; set; }
        public string ComponentTypeId { get; set; }
        public string DataTypeId { get; set; }
        public string CalculationTypeId { get; set; }
        public string Formula { get; set; }
        public string ListValues { get; set; }
        public string SequenceOrder { get; set; }
        public bool ShowInPayReg { get; set; }
        public bool Abstract_CTC { get; set; }
        public bool ESI { get; set; }
        public string RoundOffTo { get; set; }
        public byte RoundOffValue { get; set; }
        public bool CarryForward { get; set; }
        public bool ShowInPaySlip { get; set; }
        public bool AffectedByUnpaid { get; set; }
        public bool AffectedByHalfPaid { get; set; }
        public bool AffectedByQtrPaid { get; set; }
        public bool TakenForEncash { get; set; }
        public string CreatedBy { get; set; }
        public bool chkImport { get; set; }
        public bool chkIsFormulaMultiPayGroup { get; set; }

    }    

   

    public class TaxComponentModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string ComponentType { get; set; }
        public string ComponentValue { get; set; }
        public string EntryType { get; set; }
        public string SeqOrder { get; set; }
        public bool ShowInTaxReg { get; set; }
        public string Formula { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string NDeclarationId { get; set; }
        public bool IsFormulaReq { get; set; }
        public string RoundOffTo { get; set; }
        public byte RoundOffValue { get; set; }
        public bool TaxAdjustmentChk { get; set; }
    }

    public class TaxComponentMasterList
    {
        public List<TaxComponentModel> TaxComponentMasters { get; set; }
    }

    public class Formulamodle
    {
        public int Id { get; set; }
        public int PayGroupId { get; set; }
        public string PayGroupName { get; set; }
        public int ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string Formula { get; set; }
    }

   
}
