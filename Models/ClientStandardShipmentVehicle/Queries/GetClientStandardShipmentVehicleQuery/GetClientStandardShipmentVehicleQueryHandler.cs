
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetClientStandardShipmentVehicleQueryHandler : IQueryHandler<GetClientStandardShipmentVehicleQuery, ClientStandardShipmentVehicleDTOView>
    {
        private readonly IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository;
        private readonly IMediator mediator;

        public GetClientStandardShipmentVehicleQueryHandler(IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            , IMediator mediator)
        {
            this.repository = repository;
            this.mediator = mediator;
 
        }
        public async Task<ClientStandardShipmentVehicleDTOView> Handle(GetClientStandardShipmentVehicleQuery request, CancellationToken cancellationToken)
        {
             var entity= await repository.GetById(request.ClientStandardShipmentVehicleID);
            var vehicleType = await mediator.Send(new GetVehicleTypeQuery(entity.VehicleTypeID));
            return new ClientStandardShipmentVehicleDTOView()
            {
                MaxDistance = vehicleType.MaxDistance,
                MaxHeightCm = vehicleType.MaxHeightCm,
                MaxWidthCm = vehicleType.MaxWidthCm,
                MaxLengthCm = vehicleType.MaxLengthCm,
                MaxWeightKg = vehicleType.MaxWeightKg,
                VehicleTypeID = vehicleType.VehicleTypeID,
                VehicleTypeName = vehicleType.VehicleTypeName,
                ClientStandardShipmentVehicleID = request.ClientStandardShipmentVehicleID,
                ClientID = entity.ClientID,
            };
        }
    }
}
