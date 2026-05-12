using gRPC_Server;
using Grpc.Core;
using AstroMath;

namespace gRPC_Server.Services
{
    public class CalculateService : Calculate.CalculateBase
    {
        private readonly ILogger<CalculateService> _logger;
        public CalculateService(ILogger<CalculateService> logger)
        {
            _logger = logger;
        }

        public override Task<CalculationResult> StarVelocity(CalculationRequest2 request, ServerCallContext context)
        {
            _logger.LogInformation($"Request -> Star Velocity: {request.Value1}, {request.Value2}");
            var result = AstroMath.AstroMath.StarVelocity(request.Value1, request.Value2);
            _logger.LogInformation($"Result: {result}");
            return Task.FromResult(new CalculationResult
            {
                Result = result
            });
            
        }
        public override Task<CalculationResult> StarDistance(CalculationRequest request, ServerCallContext context)
        {
            _logger.LogInformation($"Request -> Star Distance: {request.Value}");
            var result = AstroMath.AstroMath.StarDistance(request.Value);
            _logger.LogInformation($"Result: {result}");
            return Task.FromResult(new CalculationResult
            {
                Result = result
            });
        }
        public override Task<CalculationResult> CelsiusToKelvin(CalculationRequest request, ServerCallContext context)
        {
            _logger.LogInformation($"Request -> Celsius to Kelvin: {request.Value}");
            var result = AstroMath.AstroMath.CelsiusToKelvin(request.Value);
            _logger.LogInformation($"Result: {result}");
            return Task.FromResult(new CalculationResult
            {
                Result = result
            });
        }
        public override Task<CalculationResult> EventHorizon(CalculationRequest request, ServerCallContext context)
        {
            _logger.LogInformation($"Request -> Event Horizon: {request.Value}");
            var result = AstroMath.AstroMath.EventHorizon(request.Value);
            _logger.LogInformation($"Result: {result}");
            return Task.FromResult(new CalculationResult
            {
                Result = result
            });
        }
    }
}
