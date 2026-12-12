using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum ItemCategory
    {
        Vehicle = 1,
        CarSeat = 2,
        Tire = 3,
        KidsAndBaby = 4,
        Home = 5,
        Appliance = 6,
        Electronics = 7,
        Other = 8,
        Food = 9,           // matched with FDA food recalls by UPC
        Medicine = 10,      // matched with FDA drug recalls by UPC or NDC (in ModelNumber)
        MedicalDevice = 11, // matched with FDA device recalls by model/catalog number or UDI barcode
        VehicleEquipment = 12   // lights, hitches, jacks, helmets...: NHTSA equipment recalls by part number or brand + model
    }
}
