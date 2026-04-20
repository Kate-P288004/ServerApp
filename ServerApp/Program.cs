// Server Application Startup - Astronomical Processing Project
//
// Configures and starts the gRPC server.
// Registers services and endpoints.
// Handles incoming client requests.
//

using ServerApp.Services;

// Create web application builder
var builder = WebApplication.CreateBuilder(args);

// Register gRPC services
// Allows server to handle gRPC requests from client
builder.Services.AddGrpc();

// Build the application
var app = builder.Build();

// Map gRPC service implementation
// Connects AstroServiceImpl to client requests
app.MapGrpcService<AstroServiceImpl>();

// Root endpoint for testing server status
// Displays message when accessed in browser
app.MapGet("/", () => "Astronomical Processing Server is running. gRPC services are ready to receive client requests.");

// Start the server and listen for requests
app.Run();