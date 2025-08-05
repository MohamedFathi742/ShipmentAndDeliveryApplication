
using SharedDomain;
using SharedApplication;
using Microsoft.AspNetCore.Http;
using MediatR;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckVehicleTypeIDQueryHandler : IQueryHandler<CheckVehicleTypeIDQuery, bool>
    {
        private readonly IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository;
     

        public CheckVehicleTypeIDQueryHandler(IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> repository)
        {
            this.repository = repository;
 
        }
        public async Task<bool> Handle(CheckVehicleTypeIDQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.VehicleTypeID);
         
            return entity != null ;
        }
    }
}
