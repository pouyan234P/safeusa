using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.Persistence
{
    public class VinConverter: ValueConverter<Vin,string>
    {
        public VinConverter() : base(v => v.Value, s => new Vin(s)) { }
    }
}
