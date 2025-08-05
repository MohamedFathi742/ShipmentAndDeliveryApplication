
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckRequiredVehicleDocumentationIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckRequiredVehicleDocumentationIDQuery>
    {

        

        public CheckRequiredVehicleDocumentationIDQueryRedirectConnection(ClientConnectionString clientConnectionString,IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
