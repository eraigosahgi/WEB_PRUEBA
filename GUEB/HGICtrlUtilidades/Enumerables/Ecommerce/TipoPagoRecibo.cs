using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Enumerables.Ecommerce
{

    public enum TipoPagoRecibo
    {
        [Description("ReciboCaja")]
        ReciboCaja = 0,

        [Description("PagoPuntoVenta")]
        PagoPtoVenta = 1,
    }
}
