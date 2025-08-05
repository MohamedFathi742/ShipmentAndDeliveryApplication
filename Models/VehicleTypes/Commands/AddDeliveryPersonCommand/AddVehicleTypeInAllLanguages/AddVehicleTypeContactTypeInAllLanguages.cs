
using Rebus.Bus;
using Rebus.Handlers;
using Rebus.Sagas;

using SharedApplication;
using SharedDomain;
using ShipmentAndDeliveryDomain;

namespace ShipmentAndDeliveryApplication
{


    public class AddVehicleTypeInLanguageOrchestration : Saga<AddingVehicleTypeRoot>, IAmInitiatedBy<StartAddingVehicleType>
        , IHandleMessages<AddingVehicleType>
    {
        private readonly IGetClientConnectionString getClientConnectionString;
        readonly IBus bus;
        readonly IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> repositoryBaseAdd;
        public AddVehicleTypeInLanguageOrchestration(IBus bus
            , IShipmentAndDeliveryRepository<VehicleTypeTranslation, LanguageDTO> repositoryBaseAdd
            ,IGetClientConnectionString getClientConnectionString) : base()
        {
            this.getClientConnectionString = getClientConnectionString;
            this.bus = bus;
            this.repositoryBaseAdd = repositoryBaseAdd;
        }

        public async Task Handle(AddingVehicleType message)
        {
            try
            {
                getClientConnectionString.ClientID = Data.ClientID;
                repositoryBaseAdd.ConnectionString = await getClientConnectionString.GetConnectionString();
                //repositoryBaseAdd.con
                await repositoryBaseAdd.AddWithLanguage(Data.Entity
             , message.Language);
                if (!await SendToAddNew())
                    MarkAsComplete();
            }
            catch (Exception ex)
            {
                Console.WriteLine("message :" + ex.ToString());
                throw ex;
            }


        }

        public async Task Handle(StartAddingVehicleType message)
        {
            if (!IsNew) return;
            Data.AddingID = message.AddingID;
            Data.Languages = message.Languages;
            Data.Entity = message.Entity;
            Data.ClientID = message.ClientID;
            if (!await SendToAddNew())
                MarkAsComplete();

        }
        private async Task<bool> SendToAddNew()
        {
            var language = await Task.FromResult(Data.Languages.FirstOrDefault());
            if (language != null)
            {
                await bus.Send(new AddingVehicleType() { AddingID = Data.AddingID, Language = language });
                await Task.FromResult(Data.Languages.Remove(language));
                return true;
            }
            return false;
        }
        protected override void CorrelateMessages(ICorrelationConfig<AddingVehicleTypeRoot> config)
        {
            config.Correlate<StartAddingVehicleType>(x => x.AddingID, nameof(AddingVehicleTypeRoot.AddingID));
            config.Correlate<AddingVehicleType>(x => x.AddingID, nameof(AddingVehicleTypeRoot.AddingID));

        }
    }

}
