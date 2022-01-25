using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Objetos.Envios
{
	public class getSendings
	{
		/*		 
		{
			"confirmationDate": {
				"init": "2022-01-04",
				"end": "2022-01-04"
			},
			"pageSize": 10
		}
		 */
		public confirmationDate confirmationDate { get; set; }
		public int pageSize { get; set; }
	}

	public class confirmationDate
	{
		public DateTime init { get; set; }
		public DateTime end { get; set; }
	}

	public class getSendingsResponse
	{
		public int totalItems { get; set; }
		public List<sendings> sendings { get; set; }
	}

	public class sendings
	{
		public string _id { get; set; }
		public string deliveryCompany { get; set; }
		public List<tracking> tracking { get; set; }
		public List<string> pdfGuide { get; set; }
	}

}
