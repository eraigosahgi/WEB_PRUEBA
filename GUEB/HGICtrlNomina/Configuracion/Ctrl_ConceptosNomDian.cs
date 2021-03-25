using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Configuracion
{
	public class Ctrl_ConceptosNomDIAN : BaseObject<TblConceptosNomDIAN>
	{
		#region Constructores
		public Ctrl_ConceptosNomDIAN(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene la lista de conceptos
		/// </summary>
		/// <returns></returns>
		public List<TblConceptosNomDIAN> Consultar()
		{
			try
			{
				var datos = (from item in context.TblConceptosNomDIAN
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene la lista de conceptos por operación
		/// </summary>
		/// <param name="tipo"></param>
		/// <returns></returns>
		public List<TblConceptosNomDIAN> Consultar(int operacion)
		{
			try
			{
				var datos = (from item in context.TblConceptosNomDIAN
							 where item.IntOperacion == operacion
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNomDIAN Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblConceptosNomDIAN
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

	}
}
