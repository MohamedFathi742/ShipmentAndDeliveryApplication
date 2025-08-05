using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{

    public sealed class AddVehicleTypeCommandValidator : AbstractValidator<AddVehicleTypeCommand>
    {
        public AddVehicleTypeCommandValidator(HeaderTools headerTools,IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> translationRepository)
        {




            //  Input Validation
            RuleFor(entity => entity.VehicleType.MaxDistance)
               .GreaterThanOrEqualTo(0)
               .WithMessage("Max distance must greater than or equal zero.");
            RuleFor(entity => entity.VehicleType.MaxWeightKg)
               .GreaterThanOrEqualTo(0)
               .WithMessage("Max weight must greater than or equal zero.");
            RuleFor(entity => entity.VehicleType.MaxWidthCm)
               .GreaterThanOrEqualTo(0)
               .WithMessage("Max width must greater than or equal zero.");
            RuleFor(entity => entity.VehicleType.MaxHeightCm)
               .GreaterThanOrEqualTo(0)
               .WithMessage("Max height must greater than or equal zero.");
            RuleFor(entity => entity.VehicleType.MaxLengthCm)
               .GreaterThanOrEqualTo(0)
               .WithMessage("Max length must greater than or equal zero.");
               RuleFor(entity => entity.VehicleType.VehicleTypeName)
               .Length(3,50)
               .WithMessage("Wrong name length must greater than 3.");
            //RuleFor(entity => entity.MenuItem.NumberOfIndividuals).MustAsync( async(Value,_)=>
            //{
            //    return Value > 0 && Value <= 12;
            //}).WithMessage("Number of individuals must be between 1 and 12 person.");
        

            //  Business Validation


            RuleFor(entity => entity.VehicleType.VehicleTypeName)
               .MustAsync(async (value, _) =>
               {
                   return !await translationRepository.ExistsAsync(e=>e.VehicleTypeName== value, headerTools.SchemaName);
               })
               .WithMessage("Vehicle type name must be unique");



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
