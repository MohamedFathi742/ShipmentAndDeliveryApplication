// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
namespace ShipmentAndDeliveryApplication
{
    public record BaseDeliveryDocumentationDTO()
    {
       public Guid DeliveryVehicleID { get; set; }
      public Guid DocumentationTypeID { get; set; }
       public Guid FileTypeID { get; set; }
        public string VehicleLicensePlate { get; set; }
        public DateTime PeriodTime { get; set; }
    }
    public record DeliveryVehicleDocumentationDTO(): BaseDeliveryDocumentationDTO
    {
     
       public byte[] DocumentationFile {  get; set; }
     
    }
        
    
}
