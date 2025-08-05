// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using FluentValidation;
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public sealed class ValidateDeliveryVehicleDocumentCommandValidator
        : AbstractValidator<ValidateDeliveryVehicleDocumentCommand>
    {
        public ValidateDeliveryVehicleDocumentCommandValidator(
            IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository,
            DeliveryDocumentTools deliveryDocumentTools)
        {
            RuleFor(x => x.DeliveryVehicleDocumentationID)
                .MustAsync(async (id, _) =>
                {
                    deliveryDocumentTools.DeliveryVehicleDocumentation = await repository.GetById(id);
                    return deliveryDocumentTools.DeliveryVehicleDocumentation != null;
                })
                .WithMessage("Documentation record not found");
        }
    }
}
