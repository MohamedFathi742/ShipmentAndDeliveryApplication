
using MediatR;
using SharedApplication;
using SharedDomain;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetDeliveryVehiclesQueryHandler : IQueryHandler<GetDeliveryVehiclesQuery, PaginationData<DeliveryVehicleDTOView>>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository;
        private readonly IMediator mediator;

        public GetDeliveryVehiclesQueryHandler(IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository
            ,IMediator mediator)
        {
            this.repository = repository;
            this.mediator = mediator;
        }
        public async Task<PaginationData<DeliveryVehicleDTOView>> Handle(GetDeliveryVehiclesQuery request, CancellationToken cancellationToken)
        {
            var listOfEntities = new List<DeliveryVehicleDTOView>();
            var entities = await repository.Find(e=> e.VehicleTypeID ==(request.DeliveryVehiclesQuery.VehicleTypeID?? e.VehicleTypeID)
            , request.DeliveryVehiclesQuery);
            foreach (var entity in entities.DataSource)
            {
                listOfEntities.Add(await mediator.Send(new GetDeliveryVehicleQuery(entity.DeliveryVehicleID)));
            }
            return new PaginationData<DeliveryVehicleDTOView>()
            {
                Count = entities.Count,
                DataSource = listOfEntities
            };

        }
    }
}
