
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class GetVehicleTypeQueryHandler : IQueryHandler<GetVehicleTypeQuery, VehicleTypeDTOView>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository;
        private readonly IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> translationRepository;



        public GetVehicleTypeQueryHandler(IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository
            , IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> translationRepository)
        {
            this.repository = repository;
            this.translationRepository = translationRepository;
 
        }
        public async Task<VehicleTypeDTOView> Handle(GetVehicleTypeQuery request, CancellationToken cancellationToken)
        {
             var entity= await repository.GetById(request.VehicleTypeID);
             var translationEntity= await translationRepository.GetById(request.VehicleTypeID);
            return new VehicleTypeDTOView()
            {
                MaxDistance = entity.MaxDistance,
                MaxHeightCm = entity.MaxHeightCm,
                MaxWidthCm = entity.MaxWidthCm,
                MaxLengthCm = entity.MaxLengthCm,
                MaxWeightKg = entity.MaxWeightKg,
                VehicleTypeID = entity.VehicleTypeID,
                VehicleTypeName = translationEntity.VehicleTypeName,
            };
        }
    }
}
