using System;

namespace ScottishGlen
{
    public class Asset
    {
        public int AssetID { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public string Type { get; set; }
        public string IPAddress { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Notes { get; set; }
        public int EmployeeID { get; set; }
    }
}
// test