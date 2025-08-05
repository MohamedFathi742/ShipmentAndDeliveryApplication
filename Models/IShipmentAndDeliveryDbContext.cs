
using Microsoft.EntityFrameworkCore;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public interface IShipmentAndDeliveryDbContext
    {
        public DbSet<VehicleTypes> VehicleTypes { get; set; }
        public DbSet<VehicleTypeTranslation> VehicleTypeTranslation { get; set; }
        public DbSet<ClientStandardShipmentVehicle> ClientStandardShipmentVehicle { get; set; }
       


    }
}
