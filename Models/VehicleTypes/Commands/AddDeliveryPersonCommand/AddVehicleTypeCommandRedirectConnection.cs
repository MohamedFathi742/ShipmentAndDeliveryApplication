
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class AddVehicleTypeCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddVehicleTypeCommand>
    {

        

        public AddVehicleTypeCommandRedirectConnection(IGetClientConnectionString getClientConnectionString, IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork,
             IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository, IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> translationRepository

            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository,
                getClientConnectionString.GetConnectionString().Result);
           SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, getClientConnectionString.ConnectionString);
        }

        
    }
}
