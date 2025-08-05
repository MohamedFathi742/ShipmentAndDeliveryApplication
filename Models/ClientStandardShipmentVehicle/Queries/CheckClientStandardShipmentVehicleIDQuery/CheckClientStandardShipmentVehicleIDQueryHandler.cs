
using SharedDomain;
using SharedApplication;
using Microsoft.AspNetCore.Http;
using MediatR;
using ShipmentAndDeliveryDomain;



namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckClientStandardShipmentVehicleIDQueryHandler : IQueryHandler<CheckClientStandardShipmentVehicleIDQuery, bool>
    {
        private readonly IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository;
     

        public CheckClientStandardShipmentVehicleIDQueryHandler(IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository)
        {
            this.repository = repository;
 
        }
        public async Task<bool> Handle(CheckClientStandardShipmentVehicleIDQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.ClientStandardShipmentVehicleID);
         
            return entity != null ;
        }
    }
}
