
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class Outprocessredemptionwithcode
	{
		public int mainBalance { get; set; }
		public List<balances> balances { get; set; }
		public string approbationNumber { get; set; }
		public int mainPointsBurned { get; set; }
		public List<pointsBurned> pointsBurned { get; set; }
		public List<issuedCoupon> issuedCoupons { get; set; }
	}
}
