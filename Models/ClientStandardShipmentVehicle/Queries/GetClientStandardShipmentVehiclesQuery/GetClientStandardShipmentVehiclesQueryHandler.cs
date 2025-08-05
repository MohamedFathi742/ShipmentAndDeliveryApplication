
using MediatR;
using SharedApplication;
using SharedDomain;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetClientStandardShipmentVehiclesQueryHandler : IQueryHandler<GetClientStandardShipmentVehiclesQuery, PaginationData<ClientStandardShipmentVehicleDTOView>>
    {
        private readonly IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository;
        private readonly IMediator mediator;

        public GetClientStandardShipmentVehiclesQueryHandler(IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            ,IMediator mediator)
        {
            this.repository = repository;
            this.mediator = mediator;
        }
        public async Task<PaginationData<ClientStandardShipmentVehicleDTOView>> Handle(GetClientStandardShipmentVehiclesQuery request, CancellationToken cancellationToken)
        {
            var listOfEntities = new List<ClientStandardShipmentVehicleDTOView>();
            var entities = await repository.GetAll(request.Pagination);
            foreach (var entity in entities.DataSource)
            {
                listOfEntities.Add(await mediator.Send(new GetClientStandardShipmentVehicleQuery(entity.ClientStandardShipmentVehicleID)));
            }
            return new PaginationData<ClientStandardShipmentVehicleDTOView>()
            {
                Count = entities.Count,
                DataSource = listOfEntities
            };

        }
    }
}
