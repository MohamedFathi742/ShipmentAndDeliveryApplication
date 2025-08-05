
using SharedApplication;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckClientStandardShipmentVehicleIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckClientStandardShipmentVehicleIDQuery>
    {

        

        public CheckClientStandardShipmentVehicleIDQueryRedirectConnection(IGetClientConnectionString getClientConnectionString,
              //IUnitOfWorkForShopDbContext unitOfWork,
              IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository

            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, getClientConnectionString.GetConnectionString().Result);
           //SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, ClientConnectionString.ConnectionString);
        }

        
    }
}
