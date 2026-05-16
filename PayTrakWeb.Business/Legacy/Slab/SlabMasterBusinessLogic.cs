using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;
using System.Collections.Generic;
using System.Data;

namespace PayTrakWeb.Business.Legacy.Slab
{
    public class SlabMasterBusinessLogic
    {
        private readonly ISlabMasterRepository _repository;

        public SlabMasterBusinessLogic(ISlabMasterRepository repository)
        {
            _repository = repository;
        }

        public List<SlabMasterSearch> GetAllRecord(string sqlConString)
        {
            return _repository.GetAllRecord(sqlConString);
        }

        public List<SlabMasterSearch> GetAllRecord(string description, string sqlConString)
        {
            return _repository.GetAllRecord(description, sqlConString);
        }

        public SlabMasterModel SearchByShortName(string shortName, string sqlConString)
        {
            return _repository.SearchByShortName(shortName, sqlConString);
        }

        public bool InsertIntoDatabase(SlabMasterModel model, string sqlConString)
        {
            return _repository.InsertIntoDatabase(model, sqlConString);
        }

        public bool UpdateInToDatabase(SlabMasterModel model, string sqlConString)
        {
            return _repository.UpdateInToDatabase(model, sqlConString);
        }
    }
}
