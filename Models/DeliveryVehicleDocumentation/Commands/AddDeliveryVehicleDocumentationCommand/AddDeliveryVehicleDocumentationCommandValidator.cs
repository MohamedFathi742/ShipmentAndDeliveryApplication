// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
using FluentValidation;
using MediatR;
using SharedApplication;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    // ValidateDeliveryDocumentCommandHandler.cs
    // AddDeliveryDocumentationCommandValidator.cs
    public sealed class AddDeliveryVehicleDocumentationCommandValidator
        : AbstractValidator<AddDeliveryVehicleDocumentationCommand>
    {
        public AddDeliveryVehicleDocumentationCommandValidator(
            IShipmentAndDeliveryRepository<DeliveryVehicleDocumentation, LanguageDTO> repository,
            IMediator mediator,RequestTools requestTools)
        {

            RuleFor(x => x.Documentation.DocumentationFile)
                .MustBeValidPdfOrNull();
            
            RuleFor(x => x.Documentation.DeliveryVehicleID)
                .MustAsync(async (id, _) => await mediator.Send(new CheckDeliveryVehicleIDQuery(id)))
                .WithMessage("Invalid Vehicle ID");

            RuleFor(x => x.Documentation.DocumentationTypeID)
                .MustAsync(async (id, _) =>
                    await requestTools.CheckDocumentationTypeID(id))
                .WithMessage("Invalid Documentation Type");
        }
    }
}
