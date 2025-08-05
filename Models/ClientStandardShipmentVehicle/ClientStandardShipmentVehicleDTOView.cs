namespace ShipmentAndDeliveryApplication
{
    public record ClientStandardShipmentVehicleDTOView: ClientStandardShipmentVehicleDTO, IVehicleTypeDTO
    {
        public Guid ClientStandardShipmentVehicleID { get; set; }
        public string VehicleTypeName { get; set; }


        public decimal MaxDistance { get; set; }
        public decimal MaxWeightKg { get; set; }
        public decimal MaxHeightCm { get; set; }
        public decimal MaxWidthCm { get; set; }
        public decimal MaxLengthCm { get; set; }

      
    }


}
