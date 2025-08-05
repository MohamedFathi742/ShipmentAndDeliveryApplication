
using MediatR;
using Rebus.Bus;
using SharedApplication;
using ShipmentAndDeliveryApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class AddVehicleTypeCommandHandler : ICommandHandler<AddVehicleTypeCommand, VehicleTypes>
    {

        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        private readonly IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository;
        private readonly IBus bus;
        private readonly ClientConnectionString clientConnectionString;
        private readonly IMediator mediator;

        public AddVehicleTypeCommandHandler( IMediator mediator,IBus bus, IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork
            , IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO>repository,ClientConnectionString clientConnectionString)
        {

            this.unitOfWork = unitOfWork;
            this.repository = repository;
            this.bus = bus;
            this.clientConnectionString = clientConnectionString;
            this.mediator = mediator;
            //var connectionString = NodeTools.GetNodeConnectionString(mediator, httpContextAccessor);
            // repository.ConnectionString = connectionString;
            //unitOfWork.ConnectionString = connectionString;

        }


        public async Task<VehicleTypes> Handle(AddVehicleTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = new VehicleTypes()
            {
                VehicleTypeID = Guid.NewGuid(),
                MaxDistance = request.VehicleType.MaxDistance,
                MaxHeightCm = request.VehicleType.MaxHeightCm,
                MaxLengthCm = request.VehicleType.MaxLengthCm,
                MaxWeightKg = request.VehicleType.MaxWeightKg,
                MaxWidthCm = request.VehicleType.MaxWidthCm 
                

            };
            //TransactionMessage transactionMessage = new TransactionMessage()
            //{ TransactionMessageID = Guid.NewGuid(), CollectionName = "Ftr/StoreTransactions", TransactionState = 0 };
            //repository.Message= transactionMessage;
            await repository.Add(entity);
            if (await unitOfWork.Save())
            {
                var languages = await mediator.Send(new GetLanguagesDTOQuery(new LanguagesQuery()
                { ActiveStatus = 2, PageSize = 1000, PageNumber = 1 }));
                await bus.Send(new StartAddingVehicleType()
                {
                    AddingID = Guid.NewGuid(),
                    Entity = new VehicleTypeTranslation() 
                    { 
                        VehicleTypeID = entity.VehicleTypeID,
                        VehicleTypeName = request.VehicleType.VehicleTypeName,
                    },
                    Languages = new List<LanguageDTO>(languages.DataSource),
                    ClientID = clientConnectionString.ClientID,
                });
                return entity;
            }

            return null;
        }
    }
}
