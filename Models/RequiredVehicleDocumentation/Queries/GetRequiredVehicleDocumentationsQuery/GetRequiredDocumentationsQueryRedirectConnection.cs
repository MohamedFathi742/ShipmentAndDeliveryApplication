
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetRequiredDocumentationsQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetRequiredVehicleDocumentationQuery>
    {

        

        public GetRequiredDocumentationsQueryRedirectConnection(
            //IUnitOfWorkForHumanResourcesDbContext unitOfWork
            ClientConnectionString clientConnectionString,
             IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(updateMemberTypeFromPatch, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
