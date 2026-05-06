using System.Collections.Generic;

namespace Bale.Bot
{
        public class BaleUpdateResponse
        {
            public bool ok { get; set; }
            public List<BaleUpdate> result { get; set; }
        }
}
