using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EComPay.Domain.Enums
{
    public enum EnumOrderStatus
    {
        Created,
        Reserved,
        Completed,
        Failed,
        Cancelled
    }
}
