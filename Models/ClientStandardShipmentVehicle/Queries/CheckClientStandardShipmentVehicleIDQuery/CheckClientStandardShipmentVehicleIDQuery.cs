

using SharedApplication;
using SharedDomain;

namespace ShipmentAndDeliveryApplication
{
    public record CheckClientStandardShipmentVehicleIDQuery(Guid ClientStandardShipmentVehicleID) :IQuery<bool>;
}
