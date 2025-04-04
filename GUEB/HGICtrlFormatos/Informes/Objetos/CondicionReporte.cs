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
		public string TblPlantilla_Plantilla { get; set; }
		public string Titulo_Informe { get; set; }
		public string InformePadre { get; set; }
		public string Informe { get; set; }
		public string ExpresadoEn { get; set; }
		public string PostFechado { get; set; }
		public string OptIntervalo { get; set; }
		public bool Filtro1 { get; set; }
		public bool Filtro2 { get; set; }
		public bool Filtro3 { get; set; }
		public bool Filtro4 { get; set; }

		//*************** Propiedadades CboColumnas ***************
		public string Combo1 { get; set; }
		public string Combo2 { get; set; }
		public string Combo3 { get; set; }
		public string Combo4 { get; set; }
		public string Combo5 { get; set; }
		public string Combo6 { get; set; }
		public string Combo7 { get; set; }
		public string Combo8 { get; set; }
		public string Combo9 { get; set; }

		public int AnchoCombo1 { get; set; }
		public int AnchoCombo2 { get; set; }
		public int AnchoCombo3 { get; set; }
		public int AnchoCombo4 { get; set; }
		public int AnchoCombo5 { get; set; }
		public int AnchoCombo6 { get; set; }
		public int AnchoCombo7 { get; set; }
		public int AnchoCombo8 { get; set; }
		public int AnchoCombo9 { get; set; }

		//*************** Propiedadades CboColumnas ***************

		public int Texto1 { get; set; }
		public int RgTipo1 { get; set; }
		public string RgTipoCartera { get; set; }
		public int DiasI { get; set; }
		public int DiasF { get; set; }
		public int OperacionBoton { get; set; }
		public bool Observaciones { get; set; }
		public DateTime Fecha_Desde { get; set; }
		public DateTime Fecha_Hasta { get; set; }
		public GruposReporte GruposReporte { get; set; }
		public List<GrupoRep> AGrupoRep { get; set; }

        //*************** Propiedadades POS ***************
         public decimal Subtotal { get; set; }

		//*************** Propiedadades Puntos Tercero ***************
		public string IdentificacionTercero { get; set; }

	}

}
