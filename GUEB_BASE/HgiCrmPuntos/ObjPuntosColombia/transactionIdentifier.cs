using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class transactionIdentifier
	{
        public string terminalId { get; set; }
        public string transactionId { get; set; }        
		public string cashierId { get; set; }
        public string locationCode { get; set; }
        public DateTime transactionDate { get; set; }
		public string nut { get; set; }//Este no Esta en objeto de envio del SOAP de Redemption
	}
}
