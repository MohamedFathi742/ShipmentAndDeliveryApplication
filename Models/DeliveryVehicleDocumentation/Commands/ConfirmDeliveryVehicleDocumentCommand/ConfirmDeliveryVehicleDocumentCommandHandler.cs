// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    // ConfirmDeliveryDocumentCommandHandler.cs
    public sealed class ConfirmDeliveryVehicleDocumentCommandHandler
        : ICommandHandler<ConfirmDeliveryVehicleDocumentCommand, bool>
    {
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation,LanguageDTO> repository;
        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        private readonly DeliveryDocumentTools deliveryDocumentTools;

        public ConfirmDeliveryVehicleDocumentCommandHandler(IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository,
           IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork,DeliveryDocumentTools deliveryDocumentTools)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
            this.deliveryDocumentTools = deliveryDocumentTools;
        }
        public async Task<bool> Handle(
            ConfirmDeliveryVehicleDocumentCommand request,
            CancellationToken cancellationToken)
        {
            deliveryDocumentTools.DeliveryVehicleDocumentation.IsConfirmed = request.IsConfirmed;
            await repository.Update(deliveryDocumentTools.DeliveryVehicleDocumentation);
            return await unitOfWork.Save();
        }
    }
}
