using SharedApplication;
using SharedDomain;


namespace ShipmentAndDeliveryApplication
{
    public record GetVehicleTypesQuery(Pagination Pagination) : IQuery<PaginationData<VehicleTypeDTOView>>;
}
