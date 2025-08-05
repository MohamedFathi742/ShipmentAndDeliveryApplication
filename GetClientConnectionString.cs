

using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using SharedApplication;

namespace ShipmentAndDeliveryApplication
{
    public class GetClientConnectionString : IGetClientConnectionString
    {
 public string ConnectionString { get; set; }
        public Guid ClientID { get ; set ; } = Guid.NewGuid();
        public GetClientConnectionString(IConfiguration configuration) 
        {
            ConnectionString = configuration.GetConnectionString("Database");
        }
        public async Task<string> GetConnectionString()
        {
            return ConnectionString;
        }
    }
    
}
