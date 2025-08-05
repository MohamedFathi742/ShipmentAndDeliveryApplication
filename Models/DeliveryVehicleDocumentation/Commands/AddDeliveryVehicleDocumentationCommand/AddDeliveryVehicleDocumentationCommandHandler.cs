// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    // Get Documentation Query
    // AddDeliveryDocumentationCommandHandler.cs
    public sealed class AddDeliveryVehicleDocumentationCommandHandler
        : ICommandHandler<AddDeliveryVehicleDocumentationCommand, DeliveryVehicleDocumentation>
    {
        private readonly IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository;
        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        public AddDeliveryVehicleDocumentationCommandHandler(IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository,
           IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<DeliveryVehicleDocumentation> Handle(
            AddDeliveryVehicleDocumentationCommand request,
            CancellationToken cancellationToken)
        {
            var pathFile = await SharedTools.UploadFile(request.Documentation.DocumentationFile, SystemConstants.DeliveryVehicleDocumentationsPath);
            var doc = new DeliveryVehicleDocumentation
            {
                DeliveryVehicleDocumentationID = Guid.NewGuid(),
                DeliveryVehicleID = request.Documentation.DeliveryVehicleID,
                DocumentationTypeID = request.Documentation.DocumentationTypeID,
                FileTypeID = request.Documentation.FileTypeID,
                DocumentationFile = pathFile,
                PeriodTime = request.Documentation.PeriodTime
            };

            await repository.Add(doc);
            if (await unitOfWork.Save())
                return doc;
            return null;
        }
    }
}
