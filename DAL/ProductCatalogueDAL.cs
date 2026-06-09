using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class ProductCatalogueDAL
    {
        public List<ProductCatalogue> GetAll()
        {
            var list = new List<ProductCatalogue>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public ProductCatalogue? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE product_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<ProductCatalogue> GetActive()
        {
            var list = new List<ProductCatalogue>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE is_active=1", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public List<ProductCatalogue> GetLowStock()
        {
            var list = new List<ProductCatalogue>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                SelectSql + " WHERE stock_quantity < minimum_stock_level AND is_active=1", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(ProductCatalogue p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO product_catalogue (supplier_id, product_name, category, manufacturer, model, " +
                "specifications, unit_price, currency, stock_quantity, minimum_stock_level, unit, warranty_period, " +
                "is_active) VALUES (@supplier_id, @product_name, @category, @manufacturer, @model, @specifications, " +
                "@unit_price, @currency, @stock_quantity, @minimum_stock_level, @unit, @warranty_period, @is_active); " +
                "SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, p);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(ProductCatalogue p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE product_catalogue SET supplier_id=@supplier_id, product_name=@product_name, category=@category, " +
                "manufacturer=@manufacturer, model=@model, specifications=@specifications, unit_price=@unit_price, " +
                "currency=@currency, stock_quantity=@stock_quantity, minimum_stock_level=@minimum_stock_level, " +
                "unit=@unit, warranty_period=@warranty_period, is_active=@is_active WHERE product_id=@product_id", conn);
            cmd.Parameters.AddWithValue("@product_id", p.ProductId);
            BindParams(cmd, p);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateStock(int productId, int quantity)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE product_catalogue SET stock_quantity=@stock_quantity WHERE product_id=@product_id", conn);
            cmd.Parameters.AddWithValue("@product_id", productId);
            cmd.Parameters.AddWithValue("@stock_quantity", quantity);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM product_catalogue WHERE product_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT product_id, supplier_id, product_name, category, manufacturer, model, specifications, " +
            "unit_price, currency, stock_quantity, minimum_stock_level, unit, warranty_period, is_active, " +
            "created_at, updated_at FROM product_catalogue";

        private static void BindParams(MySqlCommand cmd, ProductCatalogue p)
        {
            cmd.Parameters.AddWithValue("@supplier_id", DalHelper.DbValue(p.SupplierId));
            cmd.Parameters.AddWithValue("@product_name", p.ProductName);
            cmd.Parameters.AddWithValue("@category", p.Category);
            cmd.Parameters.AddWithValue("@manufacturer", DalHelper.DbValue(p.Manufacturer));
            cmd.Parameters.AddWithValue("@model", DalHelper.DbValue(p.Model));
            cmd.Parameters.AddWithValue("@specifications", DalHelper.DbValue(p.Specifications));
            cmd.Parameters.AddWithValue("@unit_price", p.UnitPrice);
            cmd.Parameters.AddWithValue("@currency", p.Currency);
            cmd.Parameters.AddWithValue("@stock_quantity", p.StockQuantity);
            cmd.Parameters.AddWithValue("@minimum_stock_level", p.MinimumStockLevel);
            cmd.Parameters.AddWithValue("@unit", p.Unit);
            cmd.Parameters.AddWithValue("@warranty_period", DalHelper.DbValue(p.WarrantyPeriod));
            cmd.Parameters.AddWithValue("@is_active", p.IsActive);
        }

        private static ProductCatalogue Map(MySqlDataReader r)
        {
            return new ProductCatalogue
            {
                ProductId = r.GetInt32("product_id"),
                SupplierId = DalHelper.ReadIntNull(r, "supplier_id"),
                ProductName = r.GetString("product_name"),
                Category = r.GetString("category"),
                Manufacturer = DalHelper.ReadStringNull(r, "manufacturer"),
                Model = DalHelper.ReadStringNull(r, "model"),
                Specifications = DalHelper.ReadStringNull(r, "specifications"),
                UnitPrice = r.GetDecimal("unit_price"),
                Currency = r.GetString("currency"),
                StockQuantity = r.GetInt32("stock_quantity"),
                MinimumStockLevel = r.GetInt32("minimum_stock_level"),
                Unit = r.GetString("unit"),
                WarrantyPeriod = DalHelper.ReadIntNull(r, "warranty_period"),
                IsActive = DalHelper.ReadBool(r, "is_active"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
