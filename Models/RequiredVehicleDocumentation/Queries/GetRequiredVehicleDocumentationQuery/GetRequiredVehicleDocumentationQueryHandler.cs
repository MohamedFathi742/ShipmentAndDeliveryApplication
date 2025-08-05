
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetRequiredVehicleDocumentationQueryHandler : IQueryHandler<GetRequiredVehicleDocumentationQuery, RequiredVehicleDocumentationDTOView>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository;
        private readonly IMediator mediator;
        private readonly RequestTools requestTools;

        public GetRequiredVehicleDocumentationQueryHandler(IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository
            ,IMediator mediator,RequestTools requestTools )
        {
            this.repository = repository;
            this.mediator = mediator;
            this.requestTools = requestTools;
        }
        public async Task<RequiredVehicleDocumentationDTOView> Handle(GetRequiredVehicleDocumentationQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.RequiredVehicleDocumentationID);
            var documentation = await requestTools.GetDocumentation(entity.DocumentationTypeID);
            var vehicleType = await mediator.Send(new GetVehicleTypeQuery(entity.VehicleTypeID));
            return new RequiredVehicleDocumentationDTOView()
            {
                VehicleTypeID = entity.VehicleTypeID,
                DocumentationTypeID = entity.DocumentationTypeID,
                DocumentationTypeName = SharedTools.GetJsonValue(documentation.ToString(), "documentationTypeName").ToString(),
                IsMandatory = entity.IsMandatory,
                VehicleTypeName = vehicleType.VehicleTypeName,
                RequiredVehicleDocumentationID = entity.RequiredVehicleDocumentationID,
                
            };
        }
    }
}
