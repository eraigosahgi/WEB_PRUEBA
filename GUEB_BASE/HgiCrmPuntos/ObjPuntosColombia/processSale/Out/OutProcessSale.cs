using HgiCrmPuntos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class OutProcessSale
	{
		public HgiCrmPuntos.PuntosColombia.Respuesta.MainBalance mainBalance { get; set; }		
		public string approbationNumber { get; set; }
		public List<issuedCoupon> issuedCoupons { get; set; }
	}
}
