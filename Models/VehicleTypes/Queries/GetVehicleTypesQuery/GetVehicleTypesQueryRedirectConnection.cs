
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetVehicleTypesQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetVehicleTypesQuery>
    {

        

        public GetVehicleTypesQueryRedirectConnection(ClientConnectionString clientConnectionString, IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
