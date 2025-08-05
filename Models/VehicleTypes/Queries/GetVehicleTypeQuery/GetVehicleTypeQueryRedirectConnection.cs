
using SharedApplication;

using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class GetVehicleTypeQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetVehicleTypeQuery>
    {

        

        public GetVehicleTypeQueryRedirectConnection(ClientConnectionString clientConnectionString, IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository
           , IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> translationRepository)
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
