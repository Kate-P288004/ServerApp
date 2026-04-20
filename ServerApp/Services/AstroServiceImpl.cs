// Server Application - Astronomical Processing Project
//
// Implements gRPC service methods.
// Receives requests from client.
// Calls AstroMathDLL for calculations.
// Returns results back to client.
//
// Uses client-server architecture.
// gRPC handles communication using HTTP/2.

using AstroMathDLL;
using AstroProto;
using Grpc.Core;
using System.Threading.Tasks;

namespace ServerApp.Services
{
    // gRPC service implementation
    // Inherits service definition from proto file
    public class AstroServiceImpl : AstroService.AstroServiceBase
    {
        // Instance of AstroMath DLL for calculations
        private readonly AstroCalculations _astro = new AstroCalculations();

        // Calculates star velocity
        public override Task<VelocityReply> CalculateVelocity(VelocityRequest request, ServerCallContext context)
        {
            // Get values from client request
            double observed = request.ObservedWavelength;
            double rest = request.RestWavelength;

            // Call DLL method to calculate velocity
            double result = _astro.CalculateStarVelocity(observed, rest);

            // Return result to client
            return Task.FromResult(new VelocityReply
            {
                Velocity = result
            });
        }

        // Calculates star distance
        public override Task<DistanceReply> CalculateDistance(DistanceRequest request, ServerCallContext context)
        {
            // Get input value from client
            double parallax = request.Parallax;

            // Call DLL methods
            double parsecs = _astro.CalculateDistanceParsecs(parallax);
            double lightYears = _astro.CalculateDistanceLightYears(parallax);
            double km = _astro.CalculateDistanceKm(parallax);

            // Return all results
            return Task.FromResult(new DistanceReply
            {
                Parsecs = parsecs,
                LightYears = lightYears,
                Km = km
            });
        }

        // Converts Celsius to Kelvin
        public override Task<TemperatureReply> ConvertTemperature(TemperatureRequest request, ServerCallContext context)
        {
            // Get Celsius value
            double celsius = request.Celsius;

            // Call DLL conversion method
            double kelvin = _astro.ConvertCelsiusToKelvin(celsius);

            // Return result
            return Task.FromResult(new TemperatureReply
            {
                Kelvin = kelvin
            });
        }

        // Calculates black hole event horizon radius
        public override Task<RadiusReply> CalculateRadius(RadiusRequest request, ServerCallContext context)
        {
            // Get mass value
            double mass = request.Mass;

            // Call DLL method
            double radius = _astro.CalculateSchwarzschildRadius(mass);

            // Return result
            return Task.FromResult(new RadiusReply
            {
                Radius = radius
            });
        }
    }
}