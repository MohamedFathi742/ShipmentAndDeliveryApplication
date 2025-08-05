
using SharedApplication;
using ShipmentAndDeliveryDomain;
namespace ShipmentAndDeliveryApplication
{

    public record AddVehicleTypeCommand(VehicleTypeDTO VehicleType) : ICommand<VehicleTypes>;
}
