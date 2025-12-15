using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class Cancel
	{
		public transactionIdentifier transactionIdentifier { get; set; }
		public originalTransactionIdentifier originalTransactionIdentifier { get; set; }
		public string partnerCode { get; set; }
	}
}
