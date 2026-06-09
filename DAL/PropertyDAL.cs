using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class PropertyDAL
    {
        public List<Property> GetAll()
        {
            var list = new List<Property>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT property_id, customer_id, property_name, address, city, latitude, longitude, " +
                "roof_type, roof_area, shading_analysis, grid_connection_type, monthly_electricity_usage, " +
                "created_at, updated_at FROM property", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Property? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT property_id, customer_id, property_name, address, city, latitude, longitude, " +
                "roof_type, roof_area, shading_analysis, grid_connection_type, monthly_electricity_usage, " +
                "created_at, updated_at FROM property WHERE property_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Property> GetByCustomerId(int customerId)
        {
            var list = new List<Property>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT property_id, customer_id, property_name, address, city, latitude, longitude, " +
                "roof_type, roof_area, shading_analysis, grid_connection_type, monthly_electricity_usage, " +
                "created_at, updated_at FROM property WHERE customer_id=@customer_id", conn);
            cmd.Parameters.AddWithValue("@customer_id", customerId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Property p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO property (customer_id, property_name, address, city, latitude, longitude, " +
                "roof_type, roof_area, shading_analysis, grid_connection_type, monthly_electricity_usage) " +
                "VALUES (@customer_id, @property_name, @address, @city, @latitude, @longitude, @roof_type, " +
                "@roof_area, @shading_analysis, @grid_connection_type, @monthly_electricity_usage); " +
                "SELECT LAST_INSERT_ID();", conn);
            FillInsertParams(cmd, p);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Property p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE property SET customer_id=@customer_id, property_name=@property_name, address=@address, " +
                "city=@city, latitude=@latitude, longitude=@longitude, roof_type=@roof_type, roof_area=@roof_area, " +
                "shading_analysis=@shading_analysis, grid_connection_type=@grid_connection_type, " +
                "monthly_electricity_usage=@monthly_electricity_usage WHERE property_id=@property_id", conn);
            cmd.Parameters.AddWithValue("@property_id", p.PropertyId);
            FillInsertParams(cmd, p);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM property WHERE property_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static void FillInsertParams(MySqlCommand cmd, Property p)
        {
            cmd.Parameters.AddWithValue("@customer_id", p.CustomerId);
            cmd.Parameters.AddWithValue("@property_name", DalHelper.DbValue(p.PropertyName));
            cmd.Parameters.AddWithValue("@address", p.Address);
            cmd.Parameters.AddWithValue("@city", DalHelper.DbValue(p.City));
            cmd.Parameters.AddWithValue("@latitude", DalHelper.DbValue(p.Latitude));
            cmd.Parameters.AddWithValue("@longitude", DalHelper.DbValue(p.Longitude));
            cmd.Parameters.AddWithValue("@roof_type", p.RoofType);
            cmd.Parameters.AddWithValue("@roof_area", p.RoofArea);
            cmd.Parameters.AddWithValue("@shading_analysis", DalHelper.DbValue(p.ShadingAnalysis));
            cmd.Parameters.AddWithValue("@grid_connection_type", p.GridConnectionType);
            cmd.Parameters.AddWithValue("@monthly_electricity_usage", DalHelper.DbValue(p.MonthlyElectricityUsage));
        }

        private static Property Map(MySqlDataReader r)
        {
            return new Property
            {
                PropertyId = r.GetInt32("property_id"),
                CustomerId = r.GetInt32("customer_id"),
                PropertyName = DalHelper.ReadStringNull(r, "property_name"),
                Address = r.GetString("address"),
                City = DalHelper.ReadStringNull(r, "city"),
                Latitude = DalHelper.ReadDecimalNull(r, "latitude"),
                Longitude = DalHelper.ReadDecimalNull(r, "longitude"),
                RoofType = r.GetString("roof_type"),
                RoofArea = r.GetDecimal("roof_area"),
                ShadingAnalysis = DalHelper.ReadStringNull(r, "shading_analysis"),
                GridConnectionType = r.GetString("grid_connection_type"),
                MonthlyElectricityUsage = DalHelper.ReadDecimalNull(r, "monthly_electricity_usage"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
