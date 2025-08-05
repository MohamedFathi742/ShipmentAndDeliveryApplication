// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;

namespace ShipmentAndDeliveryApplication
{
    public record GetDeliveryVehicleDocumentationQuery(Guid DocumentationID)
        : IQuery<DeliveryVehicleDocumentationDTOView>;
}
