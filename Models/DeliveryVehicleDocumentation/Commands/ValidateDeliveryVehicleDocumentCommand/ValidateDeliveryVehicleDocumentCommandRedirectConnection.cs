// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    // AddDeliveryDocumentationCommandRedirectConnection.cs
    public sealed class ValidateDeliveryVehicleDocumentCommandRedirectConnection
        : AbstractRedirectClientConnectionDirection<ValidateDeliveryVehicleDocumentCommand>
    {
        public ValidateDeliveryVehicleDocumentCommandRedirectConnection(
            ClientConnectionString connectionString
            ,IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository,
           IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork)
        {
            SharedTools.UpdateClientDirectionForContext(
                unitOfWork,
                repository,
                connectionString.ConnectionString
            );
        }
    }
}
