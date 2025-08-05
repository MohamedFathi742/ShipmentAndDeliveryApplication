
using SharedApplication;
using ShipmentAndDeliveryDomain;
namespace ShipmentAndDeliveryApplication
{

    public record AddDeliveryVehicleCommand(DeliveryVehicleDTO DeliveryVehicle) : ICommand<DeliveryVehicle>;
}
