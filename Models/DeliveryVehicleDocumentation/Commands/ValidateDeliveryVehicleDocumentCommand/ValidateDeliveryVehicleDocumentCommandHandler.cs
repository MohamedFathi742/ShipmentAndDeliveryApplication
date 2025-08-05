// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class ValidateDeliveryVehicleDocumentCommandHandler
        : ICommandHandler<ValidateDeliveryVehicleDocumentCommand, bool>
    {
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository;
        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        private readonly DeliveryDocumentTools deliveryDocumentTools;
        public ValidateDeliveryVehicleDocumentCommandHandler(IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository,
           IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork,DeliveryDocumentTools deliveryDocumentTools)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
            this.deliveryDocumentTools = deliveryDocumentTools;
        }
        public async Task<bool> Handle(
            ValidateDeliveryVehicleDocumentCommand request,
            CancellationToken cancellationToken)
        {
            deliveryDocumentTools.DeliveryVehicleDocumentation.IsValid = request.IsValid;
            await repository.Update(deliveryDocumentTools.DeliveryVehicleDocumentation);
            return await unitOfWork.Save();
        }
    }
}
