
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetDeliveryVehiclesQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetVehicleTypesQuery>
    {

        

        public GetDeliveryVehiclesQueryRedirectConnection(ClientConnectionString clientConnectionString,
            IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
