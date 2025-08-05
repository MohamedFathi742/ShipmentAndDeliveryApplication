
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetClientStandardShipmentVehicleByClientIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetClientStandardShipmentVehicleByClientIDQuery>
    {

        

        public GetClientStandardShipmentVehicleByClientIDQueryRedirectConnection(ClientConnectionString clientConnectionString, IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
