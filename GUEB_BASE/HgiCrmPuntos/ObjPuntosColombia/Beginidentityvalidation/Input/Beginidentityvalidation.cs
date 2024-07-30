using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class Beginidentityvalidation
	{
		public string documentNumber { get; set; }
		public string documentType { get; set; }
		public string method { get; set; }
		public otpActions otpActions { get; set; }
	}
}
