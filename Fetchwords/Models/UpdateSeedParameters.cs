using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Fetchwords.Models
{
    public class UpdateSeedParameters
    {
        public string sessionId { get; set; }
        public string newSeed { get; set; }
    }
}