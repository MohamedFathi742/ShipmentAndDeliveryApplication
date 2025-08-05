
using MediatR;
using SharedApplication;
using SharedDomain;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetVehicleTypesQueryHandler : IQueryHandler<GetVehicleTypesQuery, PaginationData<VehicleTypeDTOView>>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository;
        private readonly IMediator mediator;

        public GetVehicleTypesQueryHandler(IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository
            ,IMediator mediator)
        {
            this.repository = repository;
            this.mediator = mediator;
        }
        public async Task<PaginationData<VehicleTypeDTOView>> Handle(GetVehicleTypesQuery request, CancellationToken cancellationToken)
        {
            var listOfEntities = new List<VehicleTypeDTOView>();
            var entities = await repository.GetAll(request.Pagination);
            foreach (var entity in entities.DataSource)
            {
                listOfEntities.Add(await mediator.Send(new GetVehicleTypeQuery(entity.VehicleTypeID)));
            }
            return new PaginationData<VehicleTypeDTOView>()
            {
                Count = entities.Count,
                DataSource = listOfEntities
            };

        }
    }
}
