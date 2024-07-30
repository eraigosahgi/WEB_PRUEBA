using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class pricePlan
	{
		public string code { get; set; }
		public string name { get; set; }		
		public DateTime startDate { get; set; }
		public DateTime endDate { get; set; }
		public string itemCode { get; set; }
		public string type { get; set; }
		public double money { get; set; }
		public int mainPoints  { get; set; }
		public List<point> points { get; set; }
		public List<string> includedLocations { get; set; }
		public List<string> excludedLocations { get; set; }
		public List<string> includedSegments { get; set; }
		public List<string> excludedSegments { get; set; }
		public int usageLimit { get; set; }
		public int remainingUsages { get; set; }
	}
}
