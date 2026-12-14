using System;
using System.Collections.Generic;
using System.Linq;

namespace FetchWords.Models
{
    public class UpdateSeedParameters
    {
        public string sessionId { get; set; }
        public string newSeed { get; set; }
    }
}