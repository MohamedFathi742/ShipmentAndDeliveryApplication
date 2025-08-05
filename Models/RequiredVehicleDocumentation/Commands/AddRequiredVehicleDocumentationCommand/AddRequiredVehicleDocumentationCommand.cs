
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public record AddRequiredVehicleDocumentationCommand(RequiredVehicleDocumentationDTO RequiredVehicleDocumentation) : ICommand<RequiredVehicleDocumentation>;
}
