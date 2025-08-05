
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetRequiredVehicleDocumentationQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetRequiredVehicleDocumentationQuery>
    {

        

        public GetRequiredVehicleDocumentationQueryRedirectConnection(ClientConnectionString clientConnectionString, IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
