using SharedApplication;


namespace ShipmentAndDeliveryApplication
{
    public record GetRequiredVehicleDocumentationQuery(Guid RequiredVehicleDocumentationID) : IQuery<RequiredVehicleDocumentationDTOView>;
}
