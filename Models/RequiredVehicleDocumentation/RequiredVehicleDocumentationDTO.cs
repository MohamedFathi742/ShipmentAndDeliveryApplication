namespace ShipmentAndDeliveryApplication
{
    public record RequiredVehicleDocumentationDTO()
    {

        public Guid DocumentationTypeID { get; set; }

        public Guid VehicleTypeID { get; set; }              // Optional

        public bool IsMandatory { get; set; } = false;


    }

}
