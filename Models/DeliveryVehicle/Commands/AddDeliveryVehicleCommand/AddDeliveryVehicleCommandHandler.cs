
using MediatR;
using Rebus.Bus;
using SharedApplication;
using ShipmentAndDeliveryApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class AddDeliveryVehicleCommandHandler : ICommandHandler<AddDeliveryVehicleCommand, DeliveryVehicle>
    {

        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository;


        public AddDeliveryVehicleCommandHandler(  IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork
            , IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO>repository)
        {

            this.unitOfWork = unitOfWork;
            this.repository = repository;

            //var connectionString = NodeTools.GetNodeConnectionString(mediator, httpContextAccessor);
            // repository.ConnectionString = connectionString;
            //unitOfWork.ConnectionString = connectionString;

        }


        public async Task<DeliveryVehicle> Handle(AddDeliveryVehicleCommand request, CancellationToken cancellationToken)
        {
            var entity = new DeliveryVehicle()
            {
                DeliveryVehicleID = Guid.NewGuid(),
                VehicleLicensePlate = request.DeliveryVehicle.VehicleLicensePlate,
                VehicleTypeID=request.DeliveryVehicle.VehicleTypeID,    
                
            };
            //TransactionMessage transactionMessage = new TransactionMessage()
            //{ TransactionMessageID = Guid.NewGuid(), CollectionName = "Ftr/StoreTransactions", TransactionState = 0 };
            //repository.Message= transactionMessage;
            await repository.Add(entity);
            if (await unitOfWork.Save())
            {
                
                return entity;
            }

            return null;
        }
    }
}
