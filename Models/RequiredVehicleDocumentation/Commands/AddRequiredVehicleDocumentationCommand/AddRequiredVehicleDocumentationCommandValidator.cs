using FluentValidation;
using SharedApplication;


using MediatR;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class AddRequiredVehicleDocumentationCommandValidator : AbstractValidator<AddRequiredVehicleDocumentationCommand>
    {
        public AddRequiredVehicleDocumentationCommandValidator(
            IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository,
            IMediator mediator,RequestTools requestTools)
        {


            
            
            //  input Validtion




            //  business Validtion
            RuleFor(entity => entity.RequiredVehicleDocumentation.VehicleTypeID)
                .MustAsync(async (ID, _) =>
                {
                    return await mediator.Send(new CheckVehicleTypeIDQuery(ID));
                }).WithName("vehicleTypeID")
            .WithMessage("Wrong vehicle type ID.");
            
            RuleFor(entity => entity.RequiredVehicleDocumentation.DocumentationTypeID)
                .MustAsync(async (ID, _) =>
                {
                    return await requestTools.CheckDocumentationTypeID(ID);
                }).WithName("documentationTypeID")
            .WithMessage("Wrong documentation type ID.");
            

        }
    }
}
