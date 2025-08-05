using SharedApplication;
using SharedDomain.Models;

namespace ShipmentAndDeliveryApplication
{
    
    public interface IVehicleTypeDTO: IBaseVehicleTypeDTO
    {
        public string VehicleTypeName { get; set; }

        public decimal MaxDistance { get; set; }
        public decimal MaxWeightKg { get; set; }
        public decimal MaxHeightCm { get; set; }
        public decimal MaxWidthCm { get; set; }
        public decimal MaxLengthCm { get; set; }

    }


}
