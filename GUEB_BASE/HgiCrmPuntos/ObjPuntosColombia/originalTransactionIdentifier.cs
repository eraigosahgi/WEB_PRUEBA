using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class originalTransactionIdentifier
	{
		public string locationCode { get; set; }
		public string cashierId { get; set; }
		public string terminalId { get; set; }
		public string transactionId { get; set; }
		public DateTime transactionDate { get; set; }
	}
}
