
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class AddDeliveryVehicleCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddDeliveryVehicleCommand>
    {

        

        public AddDeliveryVehicleCommandRedirectConnection(IGetClientConnectionString getClientConnectionString, IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork,
             IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository
            
            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository,
                getClientConnectionString.GetConnectionString().Result);
          // SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, NodeConnectionString.ConnectionString);
        }

        
    }
}
