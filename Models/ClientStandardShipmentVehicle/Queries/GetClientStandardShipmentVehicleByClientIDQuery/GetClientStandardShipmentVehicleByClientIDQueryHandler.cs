
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetClientStandardShipmentVehicleByClientIDQueryHandler : IQueryHandler<GetClientStandardShipmentVehicleByClientIDQuery, ClientStandardShipmentVehicleDTOView>
    {
        private readonly IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository;
        private readonly IMediator mediator;

        public GetClientStandardShipmentVehicleByClientIDQueryHandler(IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            , IMediator mediator)
        {
            this.repository = repository;
            this.mediator = mediator;
 
        }
        public async Task<ClientStandardShipmentVehicleDTOView> Handle(GetClientStandardShipmentVehicleByClientIDQuery request, CancellationToken cancellationToken)
        {
             var entity= await repository.GetByExpression(e=>e.ClientID == request.ClientID);
            return await mediator.Send(new GetClientStandardShipmentVehicleQuery(entity.ClientStandardShipmentVehicleID));
        }
    }
}
