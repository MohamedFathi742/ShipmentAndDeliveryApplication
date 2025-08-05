using Rebus.Sagas;
using SharedApplication;

namespace ShipmentAndDeliveryApplication
{
    public record DropShippingDTO
    {
        public Guid InvoiceID { get; set; }
        public int InvoiceType { get; set; } = 0; // sale 1, return -1, purchase 0
        public Guid ClientID { get; set; }
    }

    public record DropShipping : BaseDropShipping
    {
        public Guid DropShippingID { get; set; } = Guid.NewGuid();
        public Guid InvoiceID { get; set; }
        public int InvoiceType { get; set; } = 0;
        public Guid ClientID { get; set; }
        public int Statues { get; set; } = 0;
    }

    public record DropShippingGroup
    {
        public Guid? DeliveryPilotVehicleID { get; set; } = Guid.Empty;
        public string Color { get; set; }
        public List<DropShipping> DropShippingList { get; set; } = new();
    }

    public static class TrackArranger
    {
        public static List<DropShipping> ArrangeDropsForVehicle(
            DeliveryPilotVehicleDTOView vehicle,
            List<DropShipping> drops,
            List<DropShipping> pickedDrops,
            double vehicleLat,
            double vehicleLong,
            DateTime maxDeliveryTime)
        {
            var now = DateTime.UtcNow;

            var eligibleDrops = drops
                .Where(d => !d.IsFastWay)
                .Where(d =>
                    d.WeightKg <= vehicle.MaxWeightKg &&
                    d.HeightCm <= vehicle.MaxHeightCm &&
                    d.WidthCm <= vehicle.MaxWidthCm &&
                    d.LengthCm <= vehicle.MaxLengthCm)
                .Select(d =>
                {
                    var timeToPickup = TimeSpan.FromMinutes(LocationHelper.EstimateTravelTime(vehicleLat, vehicleLong, d.DropLocationLatitude, d.DropLocationLongitude));
                    var timeToDelivery = TimeSpan.FromMinutes(LocationHelper.EstimateTravelTime(d.DropLocationLatitude, d.DropLocationLongitude, d.DestinationLocationLatitude, d.DestinationLocationLongitude));

                    var estimatedPickupTime = now + timeToPickup;
                    var estimatedDeliveryTime = estimatedPickupTime + timeToDelivery;

                    return new
                    {
                        Drop = d,
                        EstimatedPickupTime = estimatedPickupTime,
                        EstimatedDeliveryTime = estimatedDeliveryTime
                    };
                })
                .Where(x =>
                    x.EstimatedPickupTime >= x.Drop.ReadyTime &&
                    x.EstimatedDeliveryTime <= maxDeliveryTime)
                .OrderBy(x => x.EstimatedPickupTime)
                .Select(x => x.Drop)
                .ToList();

            return eligibleDrops;
        }

        public static async Task<List<DropShipping>> ArrangeDropsForVehicleAsync(
            DeliveryPilotVehicleDTOView vehicle,
            List<DropShipping> drops,
            List<DropShipping> pickedDrops,
            double vehicleLat,
            double vehicleLong,
            DateTime maxDeliveryTime,
            int maxCandidates = 50,
            int maxConcurrency = 10,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var pickedIds = pickedDrops.Select(d => d.DropShippingID).ToHashSet();

            var filteredDrops = drops
                .Where(d => !d.IsFastWay &&
                            !pickedIds.Contains(d.DropShippingID) &&
                            d.Drops.All(dim =>
                                dim.WeightKg <= vehicle.MaxWeightKg &&
                                dim.HeightCm <= vehicle.MaxHeightCm &&
                                dim.WidthCm <= vehicle.MaxWidthCm &&
                                dim.LengthCm <= vehicle.MaxLengthCm))
                .OrderBy(d => LocationHelper.CalculateDistance(vehicleLat, vehicleLong, d.DropLocationLatitude, d.DropLocationLongitude))
                .Take(maxCandidates)
                .ToList();

            var semaphore = new SemaphoreSlim(maxConcurrency);
            var resultList = new List<(DropShipping Drop, DateTime Pickup, DateTime Delivery)>();

            var tasks = filteredDrops.Select(async d =>
            {
                await semaphore.WaitAsync(cancellationToken);
                try
                {
                    var pickupTime = await LocationHelper.EstimateTravelTimeAsync(vehicleLat, vehicleLong, d.DropLocationLatitude, d.DropLocationLongitude);
                    var deliveryTime = await LocationHelper.EstimateTravelTimeAsync(d.DropLocationLatitude, d.DropLocationLongitude, d.DestinationLocationLatitude, d.DestinationLocationLongitude);

                    var estimatedPickup = now + pickupTime;
                    var estimatedDelivery = estimatedPickup + deliveryTime;

                    if (estimatedPickup >= d.ReadyTime && estimatedDelivery <= maxDeliveryTime)
                    {
                        lock (resultList)
                            resultList.Add((d, estimatedPickup, estimatedDelivery));
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);

            var finalDrops = pickedDrops
                .Concat(resultList.OrderBy(r => r.Pickup).Select(r => r.Drop))
                .ToList();

            return finalDrops;
        }
    }

    public record NewOnlineDeliveryStage : ISagaData
    {
        public Guid Id { get; set; }
        public Guid ClientID { get; set; }
        public int Revision { get; set; }
        public List<DropShippingGroup> DropShippingGroups { get; set; } = new();
        public List<DropShipping> FastWayDropShippingList { get; set; } = new();
        public List<DropShipping> DropShippingList { get; set; } = new();
        public List<DeliveryPilotVehicleDTOView> AvailableVehicles { get; set; } = new();
    }

    public class StartNewOnlineDeliveryStage { public Guid ClientID { get; set; } }
    public class AddNewDropShipping { public Guid ClientID { get; set; } public DropShipping DropShipping { get; set; } }
    public class GetDropShippingGroups { public Guid ClientID { get; set; } public Guid DeliveryPilotVehicleID { get; set; } public double VehicleLat { get; set; } public double VehicleLong { get; set; } }
    public class GetFastwayDropShippingList { public Guid ClientID { get; set; } public Guid DeliveryPilotVehicleID { get; set; } public double VehicleLat { get; set; } public double VehicleLong { get; set; } }
    public class ChangeDropShippingList { public DropShippingGroup DropShippingGroup { get; set; } }
    public class AcceptDropShippingGroup { public Guid ClientID { get; set; } public DropShippingGroup DropShippingGroup { get; set; } }
    public class AcceptDropShipping { public Guid ClientID { get; set; } public DropShipping DropShipping { get; set; } }
    public class PickupDrop { public Guid ClientID { get; set; } public Guid DropShippingID { get; set; } }
    public class LateDrop { public Guid ClientID { get; set; } public Guid DropShippingID { get; set; } }
    public class DelivedDrop { public Guid ClientID { get; set; } public Guid DropShippingID { get; set; } }
}
