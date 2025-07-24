using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace HGIData.HGIServiciosWeb
    {
       public class NotificacionEcommerce
        {
            public string CodigoTransaccion { get; set; }
            public string NumeroDocumento { get; set; }
            public string RutaWS { get; set; }
            public List<DestinatarioEmail> CorreosDestino { get; set; }
            public List<DestinatarioEmail> CorreosCopia { get; set; }
        }
    }
