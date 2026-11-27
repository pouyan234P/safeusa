using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum MatchConfidence
    {
        Exact=1,      // Matched via VIN, UPC, NDC, or Serial Number
        High=2,       // Matched via Brand + Model + Year/Date range
        Possible=3    // Partial match (e.g., Brand + Model without year/lot confirmation)
    }
}
