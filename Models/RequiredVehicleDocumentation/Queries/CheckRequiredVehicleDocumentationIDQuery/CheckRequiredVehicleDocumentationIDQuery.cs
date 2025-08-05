using SharedApplication;


namespace ShipmentAndDeliveryApplication
{
    public record CheckRequiredVehicleDocumentationIDQuery(Guid RequiredVehicleDocumentationID) : IQuery<bool>;
}
