
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class CheckRequiredDocumentationIDQueryHandler : IQueryHandler<CheckRequiredVehicleDocumentationIDQuery, bool>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository;
        private readonly IMediator mediator;
        private readonly RequestTools requestTools;

        public CheckRequiredDocumentationIDQueryHandler(IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository
            ,IMediator mediator,RequestTools requestTools )
        {
            this.repository = repository;
            this.mediator = mediator;
            this.requestTools = requestTools;
        }
        public async Task<bool> Handle(CheckRequiredVehicleDocumentationIDQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetById(request.RequiredVehicleDocumentationID) != null;
           
        }
    }
}
