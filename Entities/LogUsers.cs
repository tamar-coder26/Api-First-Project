using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class LogUsers
    {
        //In C#, properties are written in PascalCase: Logemail. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
        public string logemail { get; set; }
        public string logpassword { get; set; }
    }
}
