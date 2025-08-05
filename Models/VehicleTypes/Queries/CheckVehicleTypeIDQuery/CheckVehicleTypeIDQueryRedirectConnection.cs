
using SharedApplication;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckVehicleTypeIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckVehicleTypeIDQuery>
    {

        

        public CheckVehicleTypeIDQueryRedirectConnection(IGetClientConnectionString getClientConnectionString,
              //IUnitOfWorkForShopDbContext unitOfWork,
              IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository

            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, getClientConnectionString.GetConnectionString().Result);
           //SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, ClientConnectionString.ConnectionString);
        }

        
    }
}
