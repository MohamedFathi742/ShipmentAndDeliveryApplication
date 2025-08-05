
using SharedDomain;
using SharedApplication;
using Microsoft.AspNetCore.Http;
using MediatR;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckDeliveryVehicleIDQueryHandler : IQueryHandler<CheckDeliveryVehicleIDQuery, bool>
    {
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository;
     

        public CheckDeliveryVehicleIDQueryHandler(IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository)
        {
            this.repository = repository;
 
        }
        public async Task<bool> Handle(CheckDeliveryVehicleIDQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.DeliveryVehicleID);
         
            return entity != null ;
        }
    }
}
