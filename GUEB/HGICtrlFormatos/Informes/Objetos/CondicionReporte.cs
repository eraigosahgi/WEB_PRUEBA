using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGICtrlFormatos.Informes.GruposReporte;

namespace HGICtrlFormatos.Informes
{
	public class CondicionReporte
	{
		public string InformePadre { get; set; }
		public string Informe { get; set; }
		public string ExpresadoEn { get; set; }
		public string OptIntervalo { get; set; }
		public bool Filtro1 { get; set; }
		public bool Filtro2 { get; set; }
		public bool Filtro3 { get; set; }
		public bool Filtro4 { get; set; }
		public string Combo1 { get; set; }
		public string Combo2 { get; set; }
		public int OperacionBoton { get; set; }
		public bool Observaciones { get; set; }
		public DateTime Fecha_Desde { get; set; }
		public DateTime Fecha_Hasta { get; set; }
		public GruposReporte GruposReporte { get; set; }
		public List<GrupoRep> AGrupoRep { get; set; }
	}

}
