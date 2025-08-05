namespace ShipmentAndDeliveryApplication
{
    public class DeliveryVehicleDTOView : DeliveryVehicleDTO,IVehicleTypeDTO
    {
        public Guid DeliveryVehicleID { get; set; }
        public string VehicleTypeName { get; set; }

        public decimal MaxDistance { get; set; }
        public decimal MaxWeightKg { get; set; }
        public decimal MaxHeightCm { get; set; }
        public decimal MaxWidthCm { get; set; }
        public decimal MaxLengthCm { get; set; }
    }


}
