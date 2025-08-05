// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;

namespace ShipmentAndDeliveryApplication
{
    public record ValidateDeliveryVehicleDocumentCommand(Guid DeliveryVehicleDocumentationID, bool IsValid)
        : ICommand<bool>;
}
