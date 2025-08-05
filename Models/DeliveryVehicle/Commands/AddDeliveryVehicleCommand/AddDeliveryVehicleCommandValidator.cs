using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{

    public sealed class AddDeliveryVehicleCommandValidator : AbstractValidator<AddDeliveryVehicleCommand>
    {
        public AddDeliveryVehicleCommandValidator(IMediator mediator, IShipmentAndDeliveryRepository<DeliveryVehicle, LanguageDTO> repository)
        {




            //  Input Validation
            RuleFor(entity => entity.DeliveryVehicle.VehicleLicensePlate)
               .Length(3, 60)
               .WithMessage("Vehicle license plate must be between 3 and 60 characters and cannot be empty");
            //RuleFor(entity => entity.MenuItem.NumberOfIndividuals).MustAsync( async(Value,_)=>
            //{
            //    return Value > 0 && Value <= 12;
            //}).WithMessage("Number of individuals must be between 1 and 12 person.");


            //  Business Validation


            RuleFor(entity => entity.DeliveryVehicle.VehicleLicensePlate)
               .MustAsync(async (name, _) =>
               {
                   var value = name;
                   return await repository.ExistsAsync(e=>e.VehicleLicensePlate != name);
               })
               .WithMessage("Vehicle license plate must be unique");
            RuleFor(entity => entity.DeliveryVehicle.VehicleTypeID)
               .MustAsync(async (ID, _) =>
               {
                   return await mediator.Send(new CheckVehicleTypeIDQuery(ID));
               })
               .WithMessage("Vehicle type ID.");


            //  Business Validation


            
            
    
          //  RuleFor(entity => entity.NodeMenuItem.TaxTypeID)
          //.MustAsync(async (ID, _) =>
          //{

          //    return await SharedTools.CheckTaxTypeID(configuration, ID); ;
          //}).WithName("taxTypeID")
          //  .WithMessage("Wrong tax type ID.");
          
            
          //  RuleFor(entity => entity.NodeMenuItem.NodeID)
          //.MustAsync(async (ID, _) =>
          //{

          //    return await SharedTools.CheckNodeID(configuration, ID); ;
          //}).WithName("nodeID")
          //  .WithMessage("Wrong node.");


        }
    }


}
