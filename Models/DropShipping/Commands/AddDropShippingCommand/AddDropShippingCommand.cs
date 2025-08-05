
using SharedApplication;
namespace ShipmentAndDeliveryApplication
{

    public record AddDropShippingCommand(DropShippingDTO DropShipping) : ICommand<bool>;
}
