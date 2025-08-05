using Acornima.Ast;
using FluentValidation;

using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rebus.Auditing.Messages;
using Rebus.Bus;
using Rebus.Config;
using Rebus.Retry.Simple;
using Rebus.Routing.TypeBased;
using SharedApplication;
using SharedApplication.WebSocket;

namespace ShipmentAndDeliveryApplication
{
    public static class Extensions
    {
        public static WebSocketService SocketService { get; set; }
        public static IConfiguration Configuration { get; set; }

        public static async Task<IServiceCollection> AddShipmentAndDeliveryApplicationAsync(this IServiceCollection services, IConfiguration config)
        {
            try
            {
                Configuration = config;
                SocketService = Main.NewWebSocketService(config);
                services.AddScoped<IGetClientConnectionString, GetClientConnectionString>();
                services.AddSharedApplication(config);
                //services.AddHostedService<POSWebSocketServerService>();
                //SocketService = Main.NewWebSocketService(config);
                //var path = "/NodeShope";
                //await SocketService.AddWebSocketServiceAsync<WebSocketServerForNodeShope>(path, true);

                //services.AddHostedService<ActiveNotificationsWebSocket>();
                services.AddScoped<ShipmentAndDeliveryTools>();
                services.AddScoped<DeliveryDocumentTools>();
                services.AddRebus(
        rebus => rebus
            .Routing(r =>
            r.TypeBased().MapAssemblyOf<AssemblyReference>("ShipmentAndDeliveryModuleBrokerQueue")
            // r.TypeBased().MapAssemblyOf<AssemblyReference>("UsersQueue")
            )
            .Transport(t => t.UseRabbitMq("amqp://guest:123321123@localhost:5672/ShipmentAndDeliveryModuleHost", "ShipmentAndDeliveryModuleBrokerQueue"))
            .Options(t => t.SimpleRetryStrategy(errorQueueAddress: "errorQueueAddress"))
            .Options(t => t.EnableMessageAuditing(auditQueue: "auditQueue"))
            .Sagas(s => s.StoreInSqlServer(config.GetConnectionString("Database"), "Sagas", "SagaIndexes")));



                services.AutoRegisterHandlersFromAssemblyOf<AssemblyReference>();
                // MediatR
                services.AddMediatR(typeof(AssemblyReference).Assembly);
                // fluent validtions
                services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
                services.AddValidatorsFromAssembly(typeof(AssemblyReference).Assembly);
                // redirect
                services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RedirectClientConnectionDirectionBehavior<,>));
                services.AddRedirectClientConnectionsFromAssembly(typeof(AssemblyReference).Assembly);


                //var serviceProvider = services.BuildServiceProvider();

                //// Create an instance of your service
                //publicBus = serviceProvider.GetService<IBus>();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            


            // Use the service


            return services;
        }


    }
}
