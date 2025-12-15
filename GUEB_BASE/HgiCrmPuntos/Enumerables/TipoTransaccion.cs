using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.Enumerables
{
    public enum TipoTransaccion
    {
        [Description("Balance")]
        Balance = 0,

        [Description("EnvioIdCliente")]
        EnvioIdCliente = 1,

        [Description("Redencion")]
        Redencion = 2,

        [Description("Acumulacion")]
        Acumulacion = 3,

        [Description("Anulacion")]
        Anulacion = 4
    }
}
