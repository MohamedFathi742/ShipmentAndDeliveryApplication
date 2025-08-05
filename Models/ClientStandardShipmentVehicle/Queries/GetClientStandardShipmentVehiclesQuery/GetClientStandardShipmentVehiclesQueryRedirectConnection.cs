
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetClientStandardShipmentVehiclesQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetClientStandardShipmentVehiclesQuery>
    {

        

        public GetClientStandardShipmentVehiclesQueryRedirectConnection(ClientConnectionString clientConnectionString, IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
