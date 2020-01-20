using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DocumentosDetalle : BaseObject<TblDetalleDocumentos>
	{
		#region Constructores 

		public Ctrl_DocumentosDetalle(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblDetalleDocumentos> Consultar(string codigo_transaccion, int codigo_documento)
		{
			var datos = (from item in context.TblDetalleDocumentos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntTransaccion.Equals(codigo_transaccion)
							&& item.IntDocumento == codigo_documento
				select item).ToList();

			return datos;
		}


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentos Insertar(TblDetalleDocumentos objeto)
		{
			TblDetalleDocumentos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

	}
}
