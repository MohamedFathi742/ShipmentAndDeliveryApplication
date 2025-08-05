
using SharedDomain;
using SharedApplication;
using MediatR;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetRequiredVehicleDocumentationsQueryHandler : IQueryHandler<GetRequiredVehicleDocumentationsQuery, PaginationData<RequiredVehicleDocumentationDTOView>>
    {
        private readonly IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository;
        private IMediator mediator;

        public GetRequiredVehicleDocumentationsQueryHandler(IMediator mediator, IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository)
        {
            this.mediator = mediator;
            this.repository = repository;
        }
        public async Task<PaginationData<RequiredVehicleDocumentationDTOView>> Handle(GetRequiredVehicleDocumentationsQuery request, CancellationToken cancellationToken)
        {
            var listOfEntities = new List<RequiredVehicleDocumentationDTOView>();
            var entities= await repository.Find(e=>
            e.VehicleTypeID==(request.RequiredVehicleDocumentationsQuery.VehicleTypeID ?? e.VehicleTypeID)
            && e.IsMandatory == (request.RequiredVehicleDocumentationsQuery.IsMandatory ?? e.IsMandatory)
            , request.RequiredVehicleDocumentationsQuery);
            foreach (var entity in entities.DataSource) 
                listOfEntities.Add(await mediator.Send(new GetRequiredVehicleDocumentationQuery(entity.RequiredVehicleDocumentationID)));
            return new PaginationData<RequiredVehicleDocumentationDTOView>() { DataSource = listOfEntities,Count=entities.Count };
        }
    }
}
