
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class AddRequiredVehicleDocumentationCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddRequiredVehicleDocumentationCommand>
    {

        

        public AddRequiredVehicleDocumentationCommandRedirectConnection(ClientConnectionString clientConnectionString, IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork
            , IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository
            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, clientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, ClientConnectionString.ConnectionString);
        }

        
    }
}
