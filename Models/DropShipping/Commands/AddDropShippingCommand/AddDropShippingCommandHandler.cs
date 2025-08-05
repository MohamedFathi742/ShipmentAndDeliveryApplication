
using MediatR;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Rebus.Bus;
using SharedApplication;
using SharedDomain;
using SharpCompress.Common;
namespace ShipmentAndDeliveryApplication
{

    public sealed class AddDropShippingCommandHandler : ICommandHandler<AddDropShippingCommand, bool>
    {


        private readonly IMediator mediator;
        private readonly IBus bus;
        private readonly RequestTools requestTools;

        public AddDropShippingCommandHandler(IBus bus, IMediator mediator, RequestTools requestTools)
        {

            this.mediator = mediator;
            this.bus = bus;
            this.requestTools = requestTools;

        }


        public async Task<bool> Handle(AddDropShippingCommand request, CancellationToken cancellationToken)
        {
            BaseDropShipping dropShipping = null;

            switch (request.DropShipping.InvoiceType)
            {
                case 0:
                    var json = await requestTools.GetSaleInvoiceShipment(request.DropShipping.InvoiceID);
                    dropShipping = JsonConvert.DeserializeObject<BaseDropShipping>(json);
                    break;

                // Add other InvoiceType cases if needed
                default:
                    dropShipping = new BaseDropShipping(); // fallback/default object
                    break;
            }

            await bus.Send(new AddNewDropShipping
            {
                ClientID = request.DropShipping.ClientID,
                DropShipping = new DropShipping
                {
                    InvoiceID = request.DropShipping.InvoiceID,
                    ClientID = request.DropShipping.ClientID,
                    DestinationLocationLatitude = dropShipping.DestinationLocationLatitude,
                    DestinationLocationLongitude = dropShipping.DestinationLocationLongitude,
                    Distance = dropShipping.Distance,
                    DropLocationLatitude = dropShipping.DropLocationLatitude,
                    DropLocationLongitude = dropShipping.DropLocationLongitude,
                    Drops = dropShipping.Drops,
                    HeightCm = dropShipping.HeightCm,
                    InvoiceType = request.DropShipping.InvoiceType,
                    IsFastWay = dropShipping.IsFastWay,
                    LengthCm = dropShipping.LengthCm,
                    ReadyTime = dropShipping.ReadyTime,
                    WeightKg = dropShipping.WeightKg,
                    WidthCm = dropShipping.WidthCm,
                    BrandAddress = dropShipping.BrandAddress,
                    BrandName = dropShipping.BrandName,
                    CustomerAddress = dropShipping.CustomerAddress,
                    OtherCustomerContact = dropShipping.OtherCustomerContact,
                    CustomerContact = dropShipping.CustomerContact,
                    
                }
            });


            return true;
        }
    }
}
