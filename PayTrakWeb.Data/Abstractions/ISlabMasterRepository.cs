using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions
{
    public interface ISlabMasterRepository
    {
        List<SlabMasterSearch> GetAllRecord(string sqlConString);

        List<SlabMasterSearch> GetAllRecord(string description, string sqlConString);

        SlabMasterModel SearchByShortName(string shortName, string sqlConString);

        bool InsertIntoDatabase(SlabMasterModel model, string sqlConString);

        bool UpdateInToDatabase(SlabMasterModel model, string sqlConString);
    }
}
