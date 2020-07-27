using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public class ObjListaCampos
	{
		public int ID { get; set; }
		public string Campo { get; set; }
		public string Texto { get; set; }
		public string ruta_servicio { get; set; }
		public bool Muestra { get; set; }
		public bool TieneMaestro { get; set; }
		public bool Sp { get; set; }
		public bool Repite { get; set; }
		public bool OrdenAsc { get; set; }
		public string OrdenC { get; set; }
		public string Alto { get; set; }
		public int Borde { get; set; }
		public bool CargaDefecto { get; set; }
	}
}
