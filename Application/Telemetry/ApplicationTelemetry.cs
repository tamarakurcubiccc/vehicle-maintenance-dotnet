using System.Diagnostics;

namespace Application.Telemetry
{
    public static class ApplicationTelemetry
    {
        public const string SourceName = "VehicleMaintenance.Application";

        public static readonly ActivitySource Source = new(SourceName);
    }
}