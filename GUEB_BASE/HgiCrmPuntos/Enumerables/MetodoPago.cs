using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.Enumerables
{
    public enum MetodoPago
    {

        [Description("Ninguno")]
        Ninguno = 0,
       
        [Description("PP")]
        Prepago = 1,

        [Description("IV")]
        Factura = 2,

        [Description("PD")]
        Efectivo_Anticipado = 3,

        [Description("PC")]
        Efectivo = 4,

        [Description("CC")]
        Tarjeta_de_credito = 5,

        [Description("DD")]
        Debito_Directo = 6,

        [Description("UN")]
        No_Indentificado = 7,

        [Description("DC")]
        Tarjeta_Debito = 8,        

        [Description("Puntos")]
        Puntos = 9
        
    }
}


 
