using FluentValidation;
using MediatR;
using SharedApplication;

namespace ShipmentAndDeliveryApplication
{

    public sealed class AddDropShippingCommandValidator : AbstractValidator<AddDropShippingCommand>
    {
        public AddDropShippingCommandValidator(IMediator mediator, RequestTools requestTools) 
        {

            //  input Validtion




            //  business Validtion
            // invoice


            RuleFor(entity => new
            {
                entity.DropShipping.ClientID,
                entity.DropShipping.InvoiceID,
                entity.DropShipping.InvoiceType
            }).RunOnceAsync(async (Entity) =>
            {
                requestTools.IHS_CLient = Entity.ClientID;
                switch (Entity.InvoiceType)
                {
                    case 0:
                        return await requestTools.CheckDeliverySaleInvoiceID(Entity.InvoiceID);
                    default:
                        break;
                       
                }
                return false;
            });
          
            // invoice item
            

            
        }

    }
}
