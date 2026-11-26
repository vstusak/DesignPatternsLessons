using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductStore.Contracts.SignalRAuction
{
    public class BidNotification
    {
        public int ProductId { get; set; }
        public int Bid { get; set; }
    }

}
