
using SharedApplication;
using SharedDomain;
using ShipmentAndDeliveryApplication;

namespace ShipmentAndDeliveryApplication
{
    public record RequiredVehicleDocumentationsQuery(Guid? VehicleTypeID, bool? IsMandatory) :Pagination;
    public record GetRequiredVehicleDocumentationsQuery(RequiredVehicleDocumentationsQuery RequiredVehicleDocumentationsQuery) : IQuery<PaginationData<RequiredVehicleDocumentationDTOView>>;
}
