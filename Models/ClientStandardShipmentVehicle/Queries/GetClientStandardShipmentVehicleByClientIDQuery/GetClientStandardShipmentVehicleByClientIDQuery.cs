using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public record GetClientStandardShipmentVehicleByClientIDQuery(Guid ClientID) : IQuery<ClientStandardShipmentVehicleDTOView>;
}
