using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public record GetVehicleTypeQuery(Guid VehicleTypeID) : IQuery<VehicleTypeDTOView>;
}
