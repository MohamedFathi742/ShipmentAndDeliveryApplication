
using SharedApplication;
using ShipmentAndDeliveryDomain;
namespace ShipmentAndDeliveryApplication
{

    public record AddClientStandardShipmentVehicleCommand(ClientStandardShipmentVehicleDTO ClientStandardShipmentVehicle) : ICommand<ClientStandardShipmentVehicle>;
}
