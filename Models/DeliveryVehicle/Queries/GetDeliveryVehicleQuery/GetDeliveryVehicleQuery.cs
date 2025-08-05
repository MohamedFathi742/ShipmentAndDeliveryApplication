using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public record GetDeliveryVehicleQuery(Guid DeliveryVehicleID) : IQuery<DeliveryVehicleDTOView>;
}
