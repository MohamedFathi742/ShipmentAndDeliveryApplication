
using SharedDomain;

namespace ShipmentAndDeliveryApplication
{
    public record DeliveryPilotVehicleDTO
    {
        public Guid DeliveryPilotID { get; set; }
        public Guid DeliveryVehicleID { get; set; }

        public bool IsActive { get; set; }
    }
    public record DeliveryPilotVehicleDTOView : DeliveryPilotVehicleDTO
    {
        public Guid DeliveryPilotVehicleID { get; set; }
        public decimal MaxDistance { get; set; }
        public decimal MaxWeightKg { get; set; }
        public decimal MaxHeightCm { get; set; }
        public decimal MaxWidthCm { get; set; }
        public decimal MaxLengthCm { get; set; }
    }
    public class PointOfSaleWebSocketMessage : IMessageType
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }
        public Guid ShopNodeID { get; set; }

    }
    public class LanguagePointOfSaleWebSocketMessage : IMessageType
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }
        public Guid ShopNodeID { get; set; }

    }
    public class CustomerCartWebSocketMessage : IMessageType
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }
        public Guid CustomerID { get; set; }
        //public IShopNodeRepository<NodeMenuItemsUserInteraction,LanguageDTO> ShopNodeRepository { get; set; }

    }
}
