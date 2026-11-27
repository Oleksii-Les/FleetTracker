namespace FleetTracker.Core
{
        public enum VehicleType
        {
            Car,
            Truck,
            Excavator,
            Bulldozer,
            Crane,
            Loader

        }

        public enum VehicleStatus
        {
            Active,
            Inactive,
            Maintenance,
            Decommissioned
        }
    public class Vehicle
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public VehicleType Type { get; set; }
        public VehicleStatus Status { get; set; }
        public int EngineHours { get; set; }
        public decimal purchasePrice { get; set; }
        public DateOnly PurchaseDate { get; set; }

    }
}
