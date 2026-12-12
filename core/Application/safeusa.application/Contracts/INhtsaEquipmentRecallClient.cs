namespace safeusa.application.Contracts
{
    /// <summary>
    /// One line of NHTSA's recall file (FLAT_RCL): one recall campaign for one brand / model / year.
    /// A campaign that covers 10 car seat models has 10 lines with the same CampaignNumber.
    /// </summary>
    public class nhtsaEquipmentRowDTO
    {
        public string CampaignNumber { get; set; } = "";     // "24C001000" (C = child seat, T = tire, E = equipment)
        public char Type { get; set; }                        // 'C' car seat, 'T' tire, 'E' vehicle equipment
        public string Make { get; set; } = "";               // brand: "GRACO", "GOODYEAR"
        public string Model { get; set; } = "";              // "SNUGRIDE 35", "WRANGLER DURATRAC"
        public int? Year { get; set; }                        // usually unknown for equipment (9999 in the file)
        public string Component { get; set; } = "";          // "CHILD SEAT:BUCKLE", "TIRES:TREAD/BELT"
        public string Manufacturer { get; set; } = "";
        public DateOnly? ManufacturedFrom { get; set; }       // affected production window
        public DateOnly? ManufacturedTo { get; set; }
        public int? PotentiallyAffected { get; set; }
        public DateOnly? ReportDate { get; set; }             // when NHTSA got the report
        public DateOnly? RecordDate { get; set; }             // when this line was added to the file
        public string Defect { get; set; } = "";
        public string Consequence { get; set; } = "";
        public string CorrectiveAction { get; set; } = "";
        public string Notes { get; set; } = "";
        public string PartNumber { get; set; } = "";         // manufacturer's model / part number, if given
        public string ComponentDescription { get; set; } = "";
    }

    /// <summary>
    /// NHTSA tire, car seat and vehicle equipment recalls. The NHTSA API only looks up vehicles, so these come from NHTSA's
    /// official recall file (static.nhtsa.gov/odi/ffdd/rcl/FLAT_RCL.zip), which has every recall since 1966.
    /// </summary>
    public interface INhtsaEquipmentRecallClient
    {
        /// <summary>
        /// All lines of every tire, car seat and equipment campaign that was reported, or got a new line, from this date until today.
        /// Each line keeps its dates, so the caller can use a different window per type.
        /// </summary>
        Task<List<nhtsaEquipmentRowDTO>> GetEquipmentRecallsSince(DateOnly since, CancellationToken ct = default);
    }
}
