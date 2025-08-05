
using SharedApplication;
using ShipmentAndDeliveryDomain;


namespace ShipmentAndDeliveryApplication
{
    public sealed class AddRequiredVehicleDocumentationCommandHandler : ICommandHandler<AddRequiredVehicleDocumentationCommand, RequiredVehicleDocumentation>
    {

        private readonly IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork;
        private readonly IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository;
        public AddRequiredVehicleDocumentationCommandHandler(IUnitOfWorkForShipmentAndDeliveryDbContext unitOfWork
            , IShipmentAndDeliveryRepository<RequiredVehicleDocumentation, LanguageDTO> repository)
        {

            this.unitOfWork = unitOfWork;
            this.repository = repository;

        }

        public async Task<RequiredVehicleDocumentation> Handle(AddRequiredVehicleDocumentationCommand request, CancellationToken cancellationToken)
        {
            
            var entity = new RequiredVehicleDocumentation()
            {
                RequiredVehicleDocumentationID = Guid.NewGuid(),
                DocumentationTypeID=request.RequiredVehicleDocumentation.DocumentationTypeID,
                IsMandatory=request.RequiredVehicleDocumentation.IsMandatory,
                VehicleTypeID = request.RequiredVehicleDocumentation.VehicleTypeID,
            };
            
            await repository.Add(entity);
            if (await unitOfWork.Save())
            {
                


                return entity;

                //await countriesTranslationRepository.AddWithLanguage(new CountriesTranslation()
                //{
                //    CountryTranslationId = Guid.NewGuid()
                // ,
                //    CountryId = avalibleCountry.CountryId
                // ,
                //    CountryName = request.newCountry.countryName
                //}
                // , languages);

            }

            return null;


        }
    }

}
