using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public record GetClientStandardShipmentVehicleQuery(Guid ClientStandardShipmentVehicleID) : IQuery<ClientStandardShipmentVehicleDTOView>;
}
