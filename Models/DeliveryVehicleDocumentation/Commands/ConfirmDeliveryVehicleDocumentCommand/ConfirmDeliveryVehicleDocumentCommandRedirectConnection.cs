// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    // AddDeliveryDocumentationCommandRedirectConnection.cs
    public sealed class ConfirmDeliveryVehicleDocumentCommandRedirectConnection
        : AbstractRedirectClientConnectionDirection<ConfirmDeliveryVehicleDocumentCommand>
    {
        public ConfirmDeliveryVehicleDocumentCommandRedirectConnection(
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
