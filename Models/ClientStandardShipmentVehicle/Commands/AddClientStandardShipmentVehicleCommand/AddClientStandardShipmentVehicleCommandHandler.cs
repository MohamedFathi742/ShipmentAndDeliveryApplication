
using MediatR;
using Newtonsoft.Json;
using Rebus.Bus;
using SharedApplication;
using ShipmentAndDeliveryApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class AddClientStandardShipmentVehicleCommandHandler : ICommandHandler<AddClientStandardShipmentVehicleCommand, ClientStandardShipmentVehicle>
    {

        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        private readonly IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository;
        private readonly IBus bus;
        private readonly ClientConnectionString clientConnectionString;
      
        private readonly RequestTools requestTools;
        private readonly ShipmentAndDeliveryTools shipmentAndDeliveryTools;

        public AddClientStandardShipmentVehicleCommandHandler(ShipmentAndDeliveryTools shipmentAndDeliveryTools, RequestTools requestTools,  IBus bus, IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork
            , IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository, ClientConnectionString clientConnectionString)
        {
            this.shipmentAndDeliveryTools = shipmentAndDeliveryTools;
            this.unitOfWork = unitOfWork;
            this.repository = repository;
            this.bus = bus;
            this.clientConnectionString = clientConnectionString;

            this.requestTools = requestTools;
            //var connectionString = NodeTools.GetNodeConnectionString(mediator, httpContextAccessor);
            // repository.ConnectionString = connectionString;
            //unitOfWork.ConnectionString = connectionString;

        }


        public async Task<ClientStandardShipmentVehicle> Handle(AddClientStandardShipmentVehicleCommand request, CancellationToken cancellationToken)
        {
            var entity = new ClientStandardShipmentVehicle()
            {
                ClientStandardShipmentVehicleID = Guid.NewGuid(),
                ClientID = request.ClientStandardShipmentVehicle.ClientID,
                VehicleTypeID = request.ClientStandardShipmentVehicle.VehicleTypeID,

            };
            //TransactionMessage transactionMessage = new TransactionMessage()
            //{ TransactionMessageID = Guid.NewGuid(), CollectionName = "Ftr/StoreTransactions", TransactionState = 0 };
            //repository.Message= transactionMessage;
            await repository.Add(entity);
            if (await unitOfWork.Save())
            {
                
                var standardVehicleDimensions = JsonConvert.SerializeObject(shipmentAndDeliveryTools.VehicleType);
                requestTools.IHS_CLient = entity.ClientID;
                var result = await requestTools.AddOrEditStandardVehicleDimensions(standardVehicleDimensions);
                return entity;
            }

            return null;
        }
    }
}
