using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public class ObjSondaHGIpay
	{
		public string client { get; set; }		
		public string payment_identifier { get; set; }
		public int status { get; set; }
		public string checksum { get; set; }
	}
}
