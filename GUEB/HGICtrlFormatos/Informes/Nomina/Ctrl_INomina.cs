using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public class Ctrl_INomina
	{
		public Ctrl_INomina(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
		{
			autenticacion = modelo_auth;
			tblempresa = empresa;
		}

		public DevExpress.XtraReports.UI.XtraReport Inf;
		public GruposReporte GrupoReporte;
		public string nombre_informe;
		public ModeloAutenticacion autenticacion;
		public TblEmpresas tblempresa;



		#region ListaCamposPorPermiso

		public static object ListaCampos(string Informe)
		{
			object result = null;
			switch (Informe)
			{
				/*//Relacion de Pagos
				case "25304211":
					break;
				//Novedades
				case "25304212":
					break;*/
				//Prenómina
				case "25304213":
					break;
					/*//Saldos
					case "25304214":
						break;
					//Liquidacion
					case "25304215":
						break;
					//Ausentismo
					case "25304216":
						break;
					//Novedades Turno
					case "25304217":
						break;
					//Empleados Turno
					case "25304218":
						break;*/
			}
			return result;
		}

		#endregion

	}
}
