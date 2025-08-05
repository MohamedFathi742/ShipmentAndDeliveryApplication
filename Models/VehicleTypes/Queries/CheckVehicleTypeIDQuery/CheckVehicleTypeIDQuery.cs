

using SharedApplication;
using SharedDomain;

namespace ShipmentAndDeliveryApplication
{
    public record CheckVehicleTypeIDQuery(Guid VehicleTypeID) :IQuery<bool>;
}
