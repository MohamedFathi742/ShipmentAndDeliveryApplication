// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;

namespace ShipmentAndDeliveryApplication
{
    // Confirm Documentation Command
    public record ConfirmDeliveryVehicleDocumentCommand(Guid DeliveryVehicleDocumentationID, bool IsConfirmed)
        : ICommand<bool>;
}
