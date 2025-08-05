
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetDeliveryVehicleQueryHandler : IQueryHandler<GetDeliveryVehicleQuery, DeliveryVehicleDTOView>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository;
        private readonly IMediator mediator;
        private readonly HeaderTools headerTools;

        public GetDeliveryVehicleQueryHandler(IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository
            ,IMediator mediator, HeaderTools headerTools)
        {
            this.repository = repository;
            this.mediator = mediator;
            this.headerTools = headerTools;
        }
        public async Task<DeliveryVehicleDTOView> Handle(GetDeliveryVehicleQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.DeliveryVehicleID);
            var vehicleType = await mediator.Send(new GetVehicleTypeQuery(entity.VehicleTypeID));
            return new DeliveryVehicleDTOView()
            {
                VehicleTypeID = entity.VehicleTypeID,
                DeliveryVehicleID = entity.DeliveryVehicleID,
                IsActive = entity.IsActive,
                MaxDistance = vehicleType.MaxDistance,
                VehicleTypeName = vehicleType.VehicleTypeName,
                MaxWeightKg = vehicleType.MaxWeightKg,
                MaxLengthCm = vehicleType.MaxLengthCm,
                MaxWidthCm = vehicleType.MaxWidthCm,
                MaxHeightCm = vehicleType.MaxHeightCm,
                VehicleLicensePlate = entity.VehicleLicensePlate,
            };

        }
    }
}
