using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
	public class FormaPago
	{
		public short Codigo { get; set; }
		public string Descripcion { get; set; }
		public System.Nullable<short> FormaPagoGrupo { get; set; }

		/// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto" type="TblFormasdePago">objeto de base de datos</param>
		/// <returns type="FormaPago">objeto de servicios</returns>
		public static FormaPago Convertir(TblFormasdePago objeto_bd)
		{
			try
			{
				FormaPago retorno = new FormaPago();

				if (objeto_bd == null)
					throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblFormasdePago", "FormaPago"));

				retorno.Codigo = objeto_bd.IntIdFormaPago;
				retorno.Descripcion = objeto_bd.StrDescripcion;
				retorno.FormaPagoGrupo = objeto_bd.IntFpGrupo;

				return retorno;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Convierte un objeto de servicios a objeto de base de datos
		/// </summary>
		/// <param name="_objeto_serv" type="FormaPago">objeto de servicios</param>
		/// <returns type="TblFormasdePago">objeto de base de datos</returns>
		public TblFormasdePago Convertir(FormaPago objeto_ws)
		{
			try
			{
				if (objeto_ws == null)
					throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "FormaPago", "FormaPago"));

				//objeto_ws.Validar();

				TblFormasdePago retorno = new TblFormasdePago();
				retorno.IntIdFormaPago = objeto_ws.Codigo;
				retorno.StrDescripcion = objeto_ws.Descripcion;
				retorno.IntFpGrupo = objeto_ws.FormaPagoGrupo;

				return retorno;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}
	}
}
