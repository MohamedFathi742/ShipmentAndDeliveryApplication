namespace ShipmentAndDeliveryApplication
{
    public record RequiredVehicleDocumentationDTOView() : RequiredVehicleDocumentationDTO
    {

        public Guid RequiredVehicleDocumentationID { get; set; }
        public string VehicleTypeName { get; set; }
        public string DocumentationTypeName { get; set; }
        //public int OrganizationDepartmentDegree { get; set; }


    }

}
