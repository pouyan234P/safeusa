namespace safeusa.application.Contracts
{
    /// <summary>One recall from NHTSA for one vehicle (make + model + year).</summary>
    public class nhtsaRecallDTO
    {
        public string CampaignNumber { get; set; } = "";   // "24V123000"
        public string Manufacturer { get; set; } = "";
        public string Make { get; set; } = "";
        public string Model { get; set; } = "";
        public int ModelYear { get; set; }
        public string Component { get; set; } = "";        // "AIR BAGS"
        public string Summary { get; set; } = "";          // the problem
        public string Consequence { get; set; } = "";      // the risk
        public string Remedy { get; set; } = "";
        public string? Notes { get; set; }
        public DateOnly? ReportReceivedDate { get; set; }
        public bool ParkIt { get; set; }                   // "don't drive this car"
        public bool ParkOutside { get; set; }              // "park outside: fire risk"
        public string RawJson { get; set; } = "";
    }

    /// <summary>NHTSA (api.nhtsa.gov): vehicle recalls. Free, no API key.</summary>
    public interface INhtsaRecallClient
    {
        Task<List<nhtsaRecallDTO>> GetRecallsForVehicle(string make, string model, int year, CancellationToken ct = default);

        /// <summary>One campaign by its number ("24C001000"): vehicles, tires, car seats and equipment.</summary>
        Task<List<nhtsaRecallDTO>> GetCampaign(string campaignNumber, CancellationToken ct = default);
    }
}
