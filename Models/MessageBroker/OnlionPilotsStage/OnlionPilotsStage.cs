using Rebus.Bus;
using Rebus.Handlers;
using Rebus.Sagas;

namespace ShipmentAndDeliveryApplication;

public class OnlinePilotsStage : Saga<NewOnlinePilotsStage>,
    IAmInitiatedBy<StartNewOnlinePilotsStage>,
    IHandleMessages<StartDeliveryStage>,
    IHandleMessages<UpdateDeliveryLocation>,
    IHandleMessages<TrackingDeliveryLocation>
{
    private readonly IBus _bus;

    public OnlinePilotsStage(IBus bus)
    {
        _bus = bus;
    }

    protected override void CorrelateMessages(ICorrelationConfig<NewOnlinePilotsStage> config)
    {
        config.Correlate<StartNewOnlinePilotsStage>(m => m.ClientID, s => s.ClientID);
        config.Correlate<StartDeliveryStage>(m => m.ClientID, s => s.ClientID);
        config.Correlate<UpdateDeliveryLocation>(m => m.ClientID, s => s.ClientID);
        config.Correlate<TrackingDeliveryLocation>(m => m.ClientID, s => s.ClientID);
    }

    // Start tracking pilots for a specific client
    public async Task Handle(StartNewOnlinePilotsStage message)
    {
        if (message.ClientID == Guid.Empty)
        {
            Console.WriteLine("[Saga] ❌ Invalid ClientID.");
            return;
        }

        Data.ClientID = message.ClientID;
        Data.Pilots.Clear();
        Console.WriteLine($"[Saga] 🚀 Started Online Pilots Saga for Client: {Data.ClientID}");
    }

    // Start delivery for a specific pilot
    public async Task Handle(StartDeliveryStage message)
    {
        if (!Data.Pilots.Any(p => p.DeliveryPilotVehicleOnWorkID == message.DeliveryPilotVehicleOnWorkID))
        {
            Data.Pilots.Add(new DeliveryOnWork
            {
                DeliveryPilotVehicleOnWorkID = message.DeliveryPilotVehicleOnWorkID,
                Color = GenerateColorForPilot(message.DeliveryPilotVehicleOnWorkID)
            });

            Data.Revision++;
            Console.WriteLine($"[Saga] 🧍 Pilot {message.DeliveryPilotVehicleOnWorkID} started delivery for Client {Data.ClientID} - Revision: {Data.Revision}");
        }
        else
        {
            Console.WriteLine($"[Saga] 🧍 Pilot {message.DeliveryPilotVehicleOnWorkID} already started delivery.");
        }
    }

    // Update current location for pilot
    public async Task Handle(UpdateDeliveryLocation message)
    {
        var pilot = Data.Pilots.FirstOrDefault(p => p.DeliveryPilotVehicleOnWorkID == message.DeliveryPilotVehicleOnWorkID);
        if (pilot == null)
        {
            Console.WriteLine($"[Saga] ❌ Pilot {message.DeliveryPilotVehicleOnWorkID} not found. Ignoring location update.");
            return;
        }

        var now = DateTime.UtcNow;
        var lastDetect = pilot.DetectLocations.LastOrDefault();
        var elapsed = lastDetect == null ? TimeSpan.MaxValue : now - lastDetect.DetectTime;

        pilot.DetectLocations.Add(new DetectLocation
        {
            LocationLet = message.VehicleLet,
            LocationLong = message.VehicleLong,
            DetectTime = now
        });

        Console.WriteLine($"[Saga] 📍 Pilot {pilot.DeliveryPilotVehicleOnWorkID} moved to (Lat: {message.VehicleLet}, Long: {message.VehicleLong})");

        if (elapsed.TotalSeconds >= 30)
        {
            await _bus.Send(new GetDropShippingGroups
            {
                ClientID = Data.ClientID,
                DeliveryPilotVehicleID = message.DeliveryPilotVehicleOnWorkID,
                VehicleLat = message.VehicleLet,
                VehicleLong = message.VehicleLong
            });

            Console.WriteLine($"[Saga] 📨 Requesting drop groups for pilot {message.DeliveryPilotVehicleOnWorkID}...");
        }
    }

    // Tracking all delivery locations from given time
    public async Task Handle(TrackingDeliveryLocation message)
    {
        var pilots = Data.Pilots.Select(p => new
        {
            p.DeliveryPilotVehicleOnWorkID,
            p.Color,
            DetectLocations = p.DetectLocations
                .Where(d => d.DetectTime >= message.BeginTime)
                .ToList()
        }).ToList();

        Console.WriteLine($"[Saga] 📡 Tracking request received for Client {Data.ClientID}, returning {pilots.Count} pilots.");
        // You can forward this result to a WebSocket or client layer
    }

    // Helper method to generate a unique readable color for each pilot
    private string GenerateColorForPilot(Guid pilotId)
    {
        var hash = pilotId.GetHashCode();
        var r = (byte)((hash >> 16) & 0xFF);
        var g = (byte)((hash >> 8) & 0xFF);
        var b = (byte)(hash & 0xFF);

        // Avoid too dark or too bright colors
        r = (byte)(100 + r % 100);
        g = (byte)(100 + g % 100);
        b = (byte)(100 + b % 100);

        return $"#{r:X2}{g:X2}{b:X2}";
    }
}
