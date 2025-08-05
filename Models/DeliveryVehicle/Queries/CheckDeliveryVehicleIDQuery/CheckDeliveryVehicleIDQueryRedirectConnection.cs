
using SharedApplication;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckDeliveryVehicleIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckDeliveryVehicleIDQuery>
    {

        

        public CheckDeliveryVehicleIDQueryRedirectConnection(IGetClientConnectionString getClientConnectionString,
              //IUnitOfWorkForShopDbContext unitOfWork,
              IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository

            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, getClientConnectionString.GetConnectionString().Result);
           //SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, ClientConnectionString.ConnectionString);
        }

        
    }
}
