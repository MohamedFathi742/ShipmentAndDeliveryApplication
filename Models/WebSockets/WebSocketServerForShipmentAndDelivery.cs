
using SharedApplication;
using SharedApplication.WebSocket;
using SharedDomain;
using System.Collections.Specialized;
using System.Security.Claims;
using System.Web;

using static SharedApplication.SharedTools;
namespace ShipmentAndDeliveryApplication;
public class WebSocketServerForShipmentAndDelivery : BaseWebSocketHandler
{
    //private IGetClientConnectionString getClientConnectionString;
    private NameValueCollection headers;
    private Guid clientID;
    private Guid nodeID;
    private Guid personID;
    private Guid? languageID;
    private Guid? customerAddressID;
    protected string token;
    protected ClaimsPrincipal user;
    protected List<string> itemIds = new List<string>();
    ///private static readonly object _lock = new object();
    //private static readonly HashSet<WebSocketServerPushNotification> _clients = new HashSet<WebSocketServerPushNotification>();

    //public WebSocketServerPushNotification(IGetClientConnectionString getClientConnectionString,IConfiguration configuration) : base(getClientConnectionString, configuration)
    //{
    //    //this.getClientConnectionString = getClientConnectionString;
    //    WebSocketTools.mongoRepository.Database = "NotificationsDB";
    //}
    //public WebSocketServerPushNotification(IConfiguration configuration) : base( configuration)
    //{
    //    //this.getClientConnectionString = getClientConnectionString;
    //    WebSocketTools.mongoRepository.Database = "NotificationsDB";
    //}
    //protected override async Task PreparingAuthentication(HttpContext context)
    //{
    //    await SharedTools.PreparingAuthentication(Context, Extensions.Configuration);
    //}

    public override bool SendMessage(IMessageType message)
    {
        Console.WriteLine($"IMessageType: {message}");
        return true;
        //switch (message)
        //{
        //    case PointOfSaleWebSocketCustomerMessage posMessage:
        //        {
        //            Console.WriteLine("this.personID:" + this.personID);
        //            Console.WriteLine("message:"+ posMessage.Content);
        //            if (posMessage.CustomerID == this.personID)
        //            Send(posMessage.Content);
        //        }
        //        break;
        //    case PointOfSaleWebSocketMessage posMessage:
        //        Console.WriteLine($"POS ShopNodeID match: {posMessage.ShopNodeID == this.nodeID}");
        //        if (posMessage.ShopNodeID == this.nodeID)
        //            Send(posMessage.Content);
        //        break;
        //    case LanguagePointOfSaleWebSocketMessage posMessage:
        //        Console.WriteLine($"POS ShopNodeID match: {posMessage.ShopNodeID == this.nodeID}");
        //        if (posMessage.ShopNodeID == this.nodeID && posMessage.LanguageID == this.languageID)
        //            Send(posMessage.Content);
        //        break;

        //    case CustomerCartWebSocketMessage cartMessage:
        //        if (cartMessage.CustomerID == personID)
        //            Send(cartMessage.Content);
        //        break;

        //    default:
        //        Console.WriteLine("Unhandled message type.");
                
        //        break;

        //}
        //return true;
    }

    protected override async Task<string> RetrieveInitialData()
    {

        WebSocketTools.mongoRepository.Database = "NotificationsDB";

        // Extract query parameters from the WebSocket URI
        NameValueCollection headers = HttpUtility.ParseQueryString(Context.RequestUri.Query);
        Console.WriteLine("headers: " + headers.ToString());
        // Extract token, nodeID, and languageID from query string
        string token = headers["token"];
        Console.WriteLine("this.token:" + token);
        if (Guid.TryParse(headers["languageID"], out var parsedLanguageID))
        {
            languageID = parsedLanguageID;
        }
        if (Guid.TryParse(headers["customerAddressID"], out var parsedCustomerAddressID))
        {
            customerAddressID = parsedCustomerAddressID;
        }
        Guid nodeID = Guid.Parse(headers["nodeID"]);

        // Setup configuration and authentication
        var config = Extensions.Configuration;
        var routeAuthenticationAndAuthorization = new RouteAuthenticationAndAuthorization();
        user = await PreparingAuthentication(routeAuthenticationAndAuthorization, token, "ws", config);
        var personIdClaim = this.user?.FindFirst("PersonID")?.Value;
        this.personID= routeAuthenticationAndAuthorization.PersonID;
        Console.WriteLine("this.personID:"+ this.personID);
        // Set class-level properties if needed
        this.token = token;
        this.nodeID = nodeID;
        //this.languageID = SharedApplication. Extensions.HeaderTools.GetLanguageID(headers); // Use your helper if needed
        this.clientID = routeAuthenticationAndAuthorization.ClientID;

        string cleanedData = "";
        // Implement the data retrieval logic specific to push notifications
        if (!routeAuthenticationAndAuthorization.Authenticated)
            return cleanedData;
        try
        {


            Console.WriteLine($"Cleaned Data: {this.customerAddressID + "," + this.nodeID+","+ this.clientID}");
            //await Extensions.PublicBus.Send(new SetCustomerInfoShopStage()
            //{
            //    ClientID = this.clientID,
            //    CustomerAddressLocationID = this.customerAddressID,
            //    NodeID = this.nodeID,NodeMaxDistanceID
            //});
            //Console.WriteLine($"Cleaned Data: {string.Join(", ", cleanedData)}");


        }
        catch (Exception ex)
        {
            Console.WriteLine("error" + ex);
        }


        //Console.WriteLine("cleanedData" + cleanedData);
        return WebSocketMessageHelper.CreateWebSocketMessage("Context",
            SharedTools.GetRootDataSourceDataSourceName(Extensions.Configuration), cleanedData);
    }

    // Optionally override authentication, if necessary

    //public override void BroadcastMessage(string message)
    //{
    //    lock (_lock)
    //    {
    //        //Send(message);

    //        foreach (var client in _clients)
    //        {
    //            client.Send
    //            //break;
    //        }
    //    }
    //}

}



//public class WebSocketServerAddPurchaseInvoice : WebSocketBehavior
//{
//    //public  IMongoRepository mongoRepository;
//    //private readonly string collectionName ;
//    //private readonly PurchaseInvoiceDTOView invoice;



//    //public WebSocketServerAddPurchaseInvoice(IMongoRepository mongoRepository,string collectionName
//    //, PurchaseInvoiceDTOView? invoice)
//    //{
//    //    this.mongoRepository = mongoRepository;
//    //    this.collectionName = collectionName;   
//    //    this.invoice = invoice;
//    //}
//    private static readonly object _lock = new object();
//    private static readonly HashSet<WebSocketServerAddPurchaseInvoice> _clients = new HashSet<WebSocketServerAddPurchaseInvoice>();


//    protected override async void OnOpen()
//    {
//        try
//        {
//            var documents = await WebSocketTools.GetCollection(Context.RequestUri.AbsolutePath.Substring(1));
//            string cleanedData =  ReplaceSpecialFormatsAsync(UpdateKeysToLowercase(documents).ToJson());
//            lock (_lock)
//            {


//                var message = Encoding.UTF8.GetBytes(cleanedData);
//                // Send the byte array
//                Send(message);

//                _clients.Add(this);

//            }
//            Console.WriteLine("WebSocket client connected");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error: {ex}");
//        }


//    }


//    protected override void OnClose(CloseEventArgs e)
//    {
//        lock (_lock)
//        {
//            _clients.Remove(this);
//        }
//        Console.WriteLine("WebSocket client disconnected");
//    }
//    protected override void OnMessage(MessageEventArgs e)
//    {
//        base.OnMessage(e);

//        // Check if the client is authenticated
//        if (IsAuthenticated(e))
//        {
//            // Process the message
//            ProcessMessage(e);
//        }
//        else
//        {
//            // Client is not authenticated, send error message or disconnect
//            SendErrorMessage("Unauthorized");
//            // Or disconnect the client
//            // Context.WebSocket.Close();
//        }
//    }

//    private bool IsAuthenticated(MessageEventArgs e)
//    {
//        // Perform authentication logic here
//        // You can access the WebSocketContext for additional information if needed
//        // For example: Context.User.Identity.IsAuthenticated

//        // Return true if authenticated, false otherwise
//        return true; // Placeholder, replace with actual authentication logic
//    }

//    private void ProcessMessage(MessageEventArgs e)
//    {
//        // Process the message here
//        // You can access the message content using e.Data
//        BroadcastMessage(e.Data);
//    }

//    private void SendErrorMessage(string errorMessage)
//    {
//        // Send an error message back to the client
//        Send(errorMessage);
//    }

//    public void BroadcastMessage(string message)
//    {
//        lock (_lock)
//        {
//            //var clients = _clients.Where(c => c.Context.RequestUri.AbsoluteUri == Context.RequestUri.AbsolutePath).ToList();
//            foreach (var client in _clients)
//            {
//                client.Send(message);
//            }
//        }
//    }
//}
