using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{

    public sealed class AddClientStandardShipmentVehicleCommandValidator : AbstractValidator<AddClientStandardShipmentVehicleCommand>
    {
        public AddClientStandardShipmentVehicleCommandValidator(ShipmentAndDeliveryTools shipmentAndDeliveryTools,IMediator mediator,RequestTools requestTools
            ,IShipmentAndDeliveryRepository<ClientStandardShipmentVehicle, LanguageDTO> repository
            , IShipmentAndDeliveryRepository<VehicleTypes, LanguageDTO> vehicleTypeRepository)
        {




            //  Input Validation
          
            //RuleFor(entity => entity.MenuItem.NumberOfIndividuals).MustAsync( async(Value,_)=>
            //{
            //    return Value > 0 && Value <= 12;
            //}).WithMessage("Number of individuals must be between 1 and 12 person.");
        

            //  Business Validation


            RuleFor(entity => entity.ClientStandardShipmentVehicle.ClientID)
               .MustAsync(async (ID, _) =>
               {
                   return !await repository.ExistsAsync(e=>e.ClientID== ID);
               })
               .WithMessage("Have Client standard shipment vehicle.");
            
            RuleFor(entity => entity.ClientStandardShipmentVehicle.ClientID)
               .MustAsync(async (ID, _) =>
               {
                   
                   return await requestTools.CheckClientID(ID);
               })
               .WithMessage("Wrong client ID.");
            RuleFor(entity => entity.ClientStandardShipmentVehicle.VehicleTypeID)
               .MustAsync(async (ID, _) =>
               {
                   shipmentAndDeliveryTools.VehicleType= await vehicleTypeRepository.GetById(ID);
                   return shipmentAndDeliveryTools.VehicleType != null;
               })
               .WithMessage("Wrong vehicle type ID.");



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
