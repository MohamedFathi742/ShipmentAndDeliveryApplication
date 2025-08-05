using SharedApplication;
using SharedDomain;


namespace ShipmentAndDeliveryApplication
{
    public record GetClientStandardShipmentVehiclesQuery(Pagination Pagination) : IQuery<PaginationData<ClientStandardShipmentVehicleDTOView>>;
}
