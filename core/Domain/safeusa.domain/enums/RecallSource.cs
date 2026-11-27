using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum RecallSource
    {
        NHTSA=1,      // Vehicles, tires, car seats
        CPSC=2,       // Consumer products, appliances, electronics, toys
        OpenFDA=3,    // Food, drugs, medical devices
        USDA_FSIS=4   // Meat, poultry, egg products
    }
}
