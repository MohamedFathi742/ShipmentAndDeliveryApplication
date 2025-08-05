using Rebus.Sagas;
using SharedApplication;
using ShipmentAndDeliveryApplication.Models;
using ShipmentAndDeliveryApplication.Services;

namespace ShipmentAndDeliveryApplication.Sagas;

/// <summary>
/// Saga to handle the lifecycle of online delivery stage.
/// </summary>
public class NewOnlineDeliveryStageSaga : Saga<NewOnlineDeliveryStage>, IAmInitiatedBy<DropShippingDTO>
{
    protected override void CorrelateMessages(ICorrelationConfig<NewOnlineDeliveryStage> config)
    {
        config.Correlate<DropShippingDTO>(msg => msg.InvoiceID, saga => saga.InvoiceID);
    }

    public async Task Handle(DropShippingDTO message)
    {
        if (Data.IsCompleted) return;

        // Set initial Saga data
        Data.InvoiceID = message.InvoiceID;
        Data.ClientID = message.ClientID;
        Data.InvoiceType = message.InvoiceType;

        // Group drops
        var drops = new List<DropShipping>
        {
            new DropShipping(message.InvoiceID, message.InvoiceType, message.ClientID)
        };

        var group = new DropShippingGroup(drops);

        // Assign delivery
        var arranged = TrackArranger.ArrangeDropsForVehicle(group);

        if (arranged is not null)
        {
            // TODO: Send arranged drops to next stage (e.g., Rebus bus or external service)
            Data.IsCompleted = true;
        }

        await Task.CompletedTask;
    }
}
