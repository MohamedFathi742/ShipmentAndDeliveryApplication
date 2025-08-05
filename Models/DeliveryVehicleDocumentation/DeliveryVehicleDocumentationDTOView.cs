// ShipmentAndDeliveryApplication/DTOs/DeliveryDocumentationDTO.cs
namespace ShipmentAndDeliveryApplication
{
    public record DeliveryVehicleDocumentationDTOView : BaseDeliveryDocumentationDTO
    {
        

        public Guid DeliveryVehicleDocumentationID { get; set; }
        public string DocumentationFile { get; set; }

        public string DocumentationTypeName { get; set; }
        public bool IsValid { get; set; }
        public bool IsConfirmed { get; set; }
    }
}
