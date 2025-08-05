using Rebus.Sagas;

namespace ShipmentAndDeliveryApplication.Sagas;

/// <summary>
/// Represents a location detected for a delivery pilot.
/// </summary>
public record DetectLocation
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime DetectTime { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Represents a delivery pilot currently on a delivery task.
/// </summary>
public record DeliveryOnWork
{
    public Guid DeliveryPilotVehicleOnWorkID { get; set; }
    public string Color { get; set; } = string.Empty;
    public List<DetectLocation> DetectLocations { get; set; } = new();
}

/// <summary>
/// Saga data model to track online pilots for a client.
/// </summary>
public record NewOnlinePilotsStage : ISagaData
{
    public Guid Id { get; set; }
    public int Revision { get; set; }
    public Guid ClientID { get; set; }
    public List<DeliveryOnWork> Pilots { get; set; } = new();
}

/// <summary>
/// Command to initiate a new online pilots tracking stage.
/// </summary>
public class StartNewOnlinePilotsStage
{
    public Guid ClientID { get; set; }
}

/// <summary>
/// Command to begin a delivery task for a pilot.
/// </summary>
public class StartDeliveryStage
{
    public Guid ClientID { get; set; }
    public Guid DeliveryPilotVehicleOnWorkID { get; set; }
}

/// <summary>
/// Command to update the current location of a delivery pilot.
/// </summary>
public class UpdateDeliveryLocation
{
    public Guid ClientID { get; set; }
    public Guid DeliveryPilotVehicleOnWorkID { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

/// <summary>
/// Query to retrieve delivery tracking for a client.
/// </summary>
public class TrackingDeliveryLocation
{
    public Guid ClientID { get; set; }
    public DateTime BeginTime { get; set; }
}
