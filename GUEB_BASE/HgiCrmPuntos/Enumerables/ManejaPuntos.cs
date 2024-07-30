using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.Enumerables
{
    public enum ManejaPuntos
    {
        [Description("No Maneja")]
        NoManeja = 0,
        [Description("Maneja Puntos")]
        Suma = 1,
        [Description("Resta Puntos")]
        Resta = 2,
        [Description("Manual")]
        Manual = 3,
    }
}
