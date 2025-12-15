using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ScottishGlen
{
    public class AssetHelper
    {
        public List<Asset> GetAllAssets()
        {
            var assets = new List<Asset>();

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT AssetID, Name, Model, Manufacturer, Type, IPAddress, PurchaseDate, Notes FROM Assets";

                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            assets.Add(new Asset
                            {
                                AssetID = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Model = reader.GetString(2),
                                Manufacturer = reader.GetString(3),
                                Type = reader.GetString(4),
                                IPAddress = reader.GetString(5),
                                PurchaseDate = reader.GetDateTime(6),
                                Notes = reader.GetString(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assets: " + ex.Message);
            }

            return assets;
        }

        // --- Add asset ---
        public bool AddAsset(Asset asset)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Assets (Name, Model, Manufacturer, Type, IPAddress, PurchaseDate, Notes)
                                     VALUES (@Name, @Model, @Manufacturer, @Type, @IPAddress, @PurchaseDate, @Notes)";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", asset.Name);
                        cmd.Parameters.AddWithValue("@Model", asset.Model);
                        cmd.Parameters.AddWithValue("@Manufacturer", asset.Manufacturer);
                        cmd.Parameters.AddWithValue("@Type", asset.Type);
                        cmd.Parameters.AddWithValue("@IPAddress", asset.IPAddress);
                        cmd.Parameters.AddWithValue("@PurchaseDate", asset.PurchaseDate);
                        cmd.Parameters.AddWithValue("@Notes", asset.Notes);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding asset: " + ex.Message);
                return false;
            }
        }

        // --- Delete asset ---
        public bool DeleteAsset(int assetID)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Assets WHERE AssetID = @AssetID";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AssetID", assetID);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting asset: " + ex.Message);
                return false;
            }
        }
    }   
}       
