using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.DTO
{
    public class loginResultDTO
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? Error { get; set; }

        public static loginResultDTO Ok(string token) => new() { Success = true, Token = token };
        public static loginResultDTO Fail(string error) => new() { Success = false, Error = error };
    }
}
