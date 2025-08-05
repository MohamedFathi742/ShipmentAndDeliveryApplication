

using SharedApplication;
using SharedDomain;

namespace ShipmentAndDeliveryApplication
{
    public record CheckDeliveryVehicleIDQuery(Guid DeliveryVehicleID) :IQuery<bool>;
}
