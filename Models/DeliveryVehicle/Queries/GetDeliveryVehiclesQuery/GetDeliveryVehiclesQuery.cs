using SharedApplication;
using SharedDomain;


namespace ShipmentAndDeliveryApplication
{
    public record DeliveryVehiclesQuery(Guid? VehicleTypeID) : Pagination;
    public record GetDeliveryVehiclesQuery(DeliveryVehiclesQuery DeliveryVehiclesQuery) : IQuery<PaginationData<DeliveryVehicleDTOView>>;
}
