
using Rebus.Sagas;

using SharedApplication;
using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{
    public record AddingVehicleTypeRoot : ISagaData
    {
        public Guid Id { get; set; }
        public Guid AddingID { get; set; }
        public int Revision { get; set; }
        public ICollection<LanguageDTO> Languages { get; set; }
        public VehicleTypeTranslation Entity { get; set; }
        public Guid ClientID { get; set; }

    }
    public class StartAddingVehicleType
    //<TEntity> 
    // where TEntity : class
    {
        public Guid AddingID { get; set; }
        public VehicleTypeTranslation Entity { get; set; }
        public ICollection<LanguageDTO> Languages { get; set; }
        public Guid ClientID { get; set; }
    }
    public class AddingVehicleType
    //<TEntity> 
    // where TEntity : class
    {

        public Guid AddingID { get; set; }
        public LanguageDTO Language { get; set; }
    }
}