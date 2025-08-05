
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class AddClientStandardShipmentVehicleCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddClientStandardShipmentVehicleCommand>
    {

        

        public AddClientStandardShipmentVehicleCommandRedirectConnection(IGetClientConnectionString getClientConnectionString, IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork,
             IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            ,IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> vehicleTypeRepository
            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository,
                getClientConnectionString.GetConnectionString().Result);
           SharedTools.UpdateClientRepositoryDirectionForContext(vehicleTypeRepository, getClientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(repository, getClientConnectionString.ConnectionString);
        }

        
    }
}
