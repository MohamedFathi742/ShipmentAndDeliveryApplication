// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    // Add Documentation Command
    public record AddDeliveryVehicleDocumentationCommand(DeliveryVehicleDocumentationDTO Documentation)
        : ICommand<DeliveryVehicleDocumentation>;
}
