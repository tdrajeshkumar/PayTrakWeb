using Microsoft.Data.SqlClient;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy.Slab
{
    public class SlabMasterRepository : ISlabMasterRepository
    {
        public List<SlabMasterSearch> GetAllRecord(string sqlConString)
        {
            var list = new List<SlabMasterSearch>();

            using var conn = new SqlConnection(sqlConString);
            const string query = @"
                SELECT
                    Id,
                    PTLocationId,
                    Name,
                    ShortName,
                    SlabType,
                    Month1,
                    Month2,
                    Purpose
                FROM SlabMaster
                ORDER BY Name";

            using var cmd = new SqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SlabMasterSearch
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    PTLocationId = Convert.ToInt32(reader["PTLocationId"]),
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                    SlabType = reader["SlabType"]?.ToString() ?? string.Empty,
                    Month1 = reader["Month1"]?.ToString() ?? string.Empty,
                    Month2 = reader["Month2"]?.ToString() ?? string.Empty,
                    Purpose = reader["Purpose"]?.ToString() ?? string.Empty
                });
            }

            return list;
        }

        public List<SlabMasterSearch> GetAllRecord(string description, string sqlConString)
        {
            var list = new List<SlabMasterSearch>();

            using var conn = new SqlConnection(sqlConString);
            const string query = @"
                SELECT
                    Id,
                    PTLocationId,
                    Name,
                    ShortName,
                    SlabType,
                    Month1,
                    Month2,
                    Purpose
                FROM SlabMaster
                WHERE Name LIKE @Description + '%'
                ORDER BY Name";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Description", description ?? string.Empty);
            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SlabMasterSearch
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    PTLocationId = Convert.ToInt32(reader["PTLocationId"]),
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                    SlabType = reader["SlabType"]?.ToString() ?? string.Empty,
                    Month1 = reader["Month1"]?.ToString() ?? string.Empty,
                    Month2 = reader["Month2"]?.ToString() ?? string.Empty,
                    Purpose = reader["Purpose"]?.ToString() ?? string.Empty
                });
            }

            return list;
        }

        public SlabMasterModel SearchByShortName(string shortName, string sqlConString)
        {
            var model = new SlabMasterModel();

            using var conn = new SqlConnection(sqlConString);
            conn.Open();

            const string masterQuery = @"
                SELECT TOP 1
                    Id,
                    PTLocationId,
                    Name,
                    ShortName,
                    SlabType,
                    Month1,
                    Month2,
                    Purpose
                FROM SlabMaster
                WHERE ShortName = @ShortName";

            using (var cmd = new SqlCommand(masterQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ShortName", shortName ?? string.Empty);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    return model;
                }

                model.Id = Convert.ToInt32(reader["Id"]);
                model.PTLocationId = Convert.ToInt32(reader["PTLocationId"]);
                model.Name = reader["Name"]?.ToString() ?? string.Empty;
                model.ShortName = reader["ShortName"]?.ToString() ?? string.Empty;
                model.SlabType = reader["SlabType"]?.ToString() ?? string.Empty;
                model.Month1 = reader["Month1"]?.ToString() ?? string.Empty;
                model.Month2 = reader["Month2"]?.ToString() ?? string.Empty;
                model.Purpose = reader["Purpose"]?.ToString() ?? string.Empty;
            }

            const string detailQuery = @"
                SELECT
                    Id,
                    SlabId,
                    Lower,
                    Higher,
                    PAge,
                    Value,
                    Gender,
                    MinAge,
                    MaxAge,
                    EmployeeStatusId,
                    IsToBeDeleted
                FROM SlabDetail
                WHERE SlabId = @SlabId
                ORDER BY Id";

            using (var cmd = new SqlCommand(detailQuery, conn))
            {
                cmd.Parameters.AddWithValue("@SlabId", model.Id);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    model.SlabDetails.Add(new SlabMasterDetailModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        SlabId = Convert.ToInt32(reader["SlabId"]),
                        Lower = Convert.ToDecimal(reader["Lower"]),
                        Higher = Convert.ToDecimal(reader["Higher"]),
                        PAge = Convert.ToDecimal(reader["PAge"]),
                        Value = Convert.ToDecimal(reader["Value"]),
                        Gender = reader["Gender"]?.ToString() ?? string.Empty,
                        MinAge = Convert.ToDecimal(reader["MinAge"]),
                        MaxAge = Convert.ToDecimal(reader["MaxAge"]),
                        EmployeeStatusId = Convert.ToInt32(reader["EmployeeStatusId"]),
                        IsToBeDeleted = Convert.ToBoolean(reader["IsToBeDeleted"])
                    });
                }
            }

            return model;
        }

        public bool InsertIntoDatabase(SlabMasterModel model, string sqlConString)
        {
            using var conn = new SqlConnection(sqlConString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                var slabId = InsertIntoSlabMaster(model, conn, tran);

                foreach (var detail in model.SlabDetails.Where(x => !x.IsToBeDeleted))
                {
                    detail.SlabId = slabId;
                    InsertIntoSlabDetail(detail, conn, tran);
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public bool UpdateInToDatabase(SlabMasterModel model, string sqlConString)
        {
            using var conn = new SqlConnection(sqlConString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                const string updateMaster = @"
                    UPDATE SlabMaster
                    SET
                        PTLocationId = @PTLocationId,
                        Name = @Name,
                        SlabType = @SlabType,
                        Month1 = @Month1,
                        Month2 = @Month2,
                        Purpose = @Purpose
                    WHERE Id = @Id";

                using (var cmd = new SqlCommand(updateMaster, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@PTLocationId", model.PTLocationId);
                    cmd.Parameters.AddWithValue("@Name", model.Name ?? string.Empty);
                    cmd.Parameters.AddWithValue("@SlabType", model.SlabType ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Month1", model.Month1 ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Month2", model.Month2 ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Purpose", model.Purpose ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }

                foreach (var detail in model.SlabDetails)
                {
                    detail.SlabId = model.Id;

                    if (detail.IsToBeDeleted && detail.Id > 0)
                    {
                        DeleteSlabDetail(detail.Id, conn, tran);
                        continue;
                    }

                    if (detail.IsToBeDeleted)
                    {
                        continue;
                    }

                    if (detail.Id == 0)
                    {
                        InsertIntoSlabDetail(detail, conn, tran);
                        continue;
                    }

                    UpdateSlabDetail(detail, conn, tran);
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private static int InsertIntoSlabMaster(SlabMasterModel model, SqlConnection conn, SqlTransaction tran)
        {
            const string query = @"
                INSERT INTO SlabMaster
                (
                    PTLocationId,
                    Name,
                    ShortName,
                    SlabType,
                    Month1,
                    Month2,
                    Purpose
                )
                VALUES
                (
                    @PTLocationId,
                    @Name,
                    @ShortName,
                    @SlabType,
                    @Month1,
                    @Month2,
                    @Purpose
                );
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@PTLocationId", model.PTLocationId);
            cmd.Parameters.AddWithValue("@Name", model.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@ShortName", model.ShortName ?? string.Empty);
            cmd.Parameters.AddWithValue("@SlabType", model.SlabType ?? string.Empty);
            cmd.Parameters.AddWithValue("@Month1", model.Month1 ?? string.Empty);
            cmd.Parameters.AddWithValue("@Month2", model.Month2 ?? string.Empty);
            cmd.Parameters.AddWithValue("@Purpose", model.Purpose ?? string.Empty);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void InsertIntoSlabDetail(SlabMasterDetailModel detail, SqlConnection conn, SqlTransaction tran)
        {
            const string query = @"
                INSERT INTO SlabDetail
                (
                    SlabId,
                    Lower,
                    Higher,
                    PAge,
                    Value,
                    Gender,
                    MinAge,
                    MaxAge,
                    EmployeeStatusId,
                    IsToBeDeleted
                )
                VALUES
                (
                    @SlabId,
                    @Lower,
                    @Higher,
                    @PAge,
                    @Value,
                    @Gender,
                    @MinAge,
                    @MaxAge,
                    @EmployeeStatusId,
                    @IsToBeDeleted
                )";

            using var cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@SlabId", detail.SlabId);
            cmd.Parameters.AddWithValue("@Lower", detail.Lower);
            cmd.Parameters.AddWithValue("@Higher", detail.Higher);
            cmd.Parameters.AddWithValue("@PAge", detail.PAge);
            cmd.Parameters.AddWithValue("@Value", detail.Value);
            cmd.Parameters.AddWithValue("@Gender", detail.Gender ?? string.Empty);
            cmd.Parameters.AddWithValue("@MinAge", detail.MinAge);
            cmd.Parameters.AddWithValue("@MaxAge", detail.MaxAge);
            cmd.Parameters.AddWithValue("@EmployeeStatusId", detail.EmployeeStatusId);
            cmd.Parameters.AddWithValue("@IsToBeDeleted", detail.IsToBeDeleted);
            cmd.ExecuteNonQuery();
        }

        private static void UpdateSlabDetail(SlabMasterDetailModel detail, SqlConnection conn, SqlTransaction tran)
        {
            const string query = @"
                UPDATE SlabDetail
                SET
                    Lower = @Lower,
                    Higher = @Higher,
                    PAge = @PAge,
                    Value = @Value,
                    Gender = @Gender,
                    MinAge = @MinAge,
                    MaxAge = @MaxAge,
                    EmployeeStatusId = @EmployeeStatusId,
                    IsToBeDeleted = @IsToBeDeleted
                WHERE Id = @Id";

            using var cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@Id", detail.Id);
            cmd.Parameters.AddWithValue("@Lower", detail.Lower);
            cmd.Parameters.AddWithValue("@Higher", detail.Higher);
            cmd.Parameters.AddWithValue("@PAge", detail.PAge);
            cmd.Parameters.AddWithValue("@Value", detail.Value);
            cmd.Parameters.AddWithValue("@Gender", detail.Gender ?? string.Empty);
            cmd.Parameters.AddWithValue("@MinAge", detail.MinAge);
            cmd.Parameters.AddWithValue("@MaxAge", detail.MaxAge);
            cmd.Parameters.AddWithValue("@EmployeeStatusId", detail.EmployeeStatusId);
            cmd.Parameters.AddWithValue("@IsToBeDeleted", detail.IsToBeDeleted);
            cmd.ExecuteNonQuery();
        }

        private static void DeleteSlabDetail(int detailId, SqlConnection conn, SqlTransaction tran)
        {
            const string query = "DELETE FROM SlabDetail WHERE Id = @Id";
            using var cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@Id", detailId);
            cmd.ExecuteNonQuery();
        }
    }
}
