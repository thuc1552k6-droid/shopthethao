using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace shopthethao.Models
{
    public enum OrderStatus
    {
        New = 0,
        Confirmed = 1,
        Processing = 2,
        Packed = 3,
        Shipped = 4,
        Delivered = 5,
        Cancelled = 6
    }
}