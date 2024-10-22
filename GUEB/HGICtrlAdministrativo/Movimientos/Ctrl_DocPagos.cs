using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DocPagos : BaseObject<TblDocPagos>
	{

		#region Constructores 

		public Ctrl_DocPagos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public void ElimniarPago(string codigo_transaccion, int documento)
		{
			TblDocPagos datos = (from item in context.TblDocPagos
								 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
									   && item.IntTipoRecibo.Equals(codigo_transaccion)
									   && item.IntRecibo == documento
								 select item).FirstOrDefault();

			if (datos != null)
			{
				this.Delete(datos);
			}
		}

		/// <summary>
		/// Obtiene la lista de pagos para la consulta general
		/// </summary>
		/// <param name="codigo_transaccion"></param>
		/// <param name="fecha_inicial"></param>
		/// <param name="fecha_final"></param>
		/// <param name="numero_pago"></param>
		/// <param name="tercero"></param>
		/// <returns></returns>
		public List<TblDocPagos> ConsultarGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_pago, string tercero)
		{

			long num_doc = -1;
			long.TryParse(numero_pago, out num_doc);
			int tipo_pago = TipoTransaccion.Pagos.GetHashCode();

			if (num_doc > 0)
			{
				var datos_Documento = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblTransacciones")
									   where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
									   && Doc.TblTransacciones.IntCausacion == tipo_pago
										&& Doc.IntRecibo == num_doc
									   select Doc).ToList();

				return datos_Documento;
			}

			List<string> Lstcodigo_transaccion = null;
			if (string.IsNullOrEmpty(codigo_transaccion))
			{
				codigo_transaccion = "*";
				Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
			}
			else
			{
				Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
			}

			fecha_inicial = fecha_inicial.Date;

			fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

			if (string.IsNullOrEmpty(tercero))
			{
				tercero = "*";
			}

			var datos = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos").Include("TblTransacciones")
						 where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && Doc.TblTransacciones.IntCausacion == tipo_pago
						 && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
						 && (Lstcodigo_transaccion.Contains(Doc.IntTipoRecibo.ToString()) || codigo_transaccion.Equals("*"))
						 && ((Doc.StrTercero.Equals(tercero)) || tercero.Equals("*"))
						 select Doc).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblDocPagos ConsultarPorCodigo(string codigo_transaccion, int documento)
		{
			var datos = (from item in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos")
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntTipoRecibo.Equals(codigo_transaccion)
							   && item.IntRecibo == documento
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene un documento de pago por el id de seguridad
		/// </summary>
		/// <param name="id_seguridad">id_seguridad</param>
		/// <param name="LazyLoading">Indica si quiere consultar con LazyLoading</param>
		/// <returns>TblDocPagos</returns>
		public TblDocPagos ConsultarPorCodigo(Guid id_seguridad, bool LazyLoading = false)
		{
			context.Configuration.LazyLoadingEnabled = LazyLoading;

			var datos = (from item in context.TblDocPagos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// Obtiene un documento de pago por el id de seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <param name="LazyLoading">Indica si quiere consultar con LazyLoading</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos ConsultarPorClave(string tipo_recibo, int recibo, bool LazyLoading = false)
        {
            context.Configuration.LazyLoadingEnabled = LazyLoading;

            var datos = (from item in context.TblDocPagos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTipoRecibo == tipo_recibo
                               && item.IntRecibo == recibo
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Retorna el consecutivo del detalle documento en el cual esta en ese momento
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <returns>int</returns>
        public int ConsultarPagoConsecutivo(string codigo_transaccion)
		{

			var datos = (from item in context.TblDocPagos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntTipoRecibo.Equals(codigo_transaccion)
						 select item).OrderByDescending(x => x.IntRecibo).Take(1).FirstOrDefault();

			if (datos != null)
			{
				return datos.IntRecibo;
			}
			else
			{
				return 0;
			}

		}


		/// <summary>
		/// Elimina un detalle documento
		/// </summary>
		/// <param name="objeto">TblDocPagos</param>
		/// <returns>TblDocPagos</returns>
		public TblDocPagos Eliminar(TblDocPagos objeto)
		{
			TblDocPagos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

			}

			return objeto_retorno;
		}
		/// <summary>
		/// Actaliza los datos del documento Pago
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>

		public TblDocPagos Actualizar(TblDocPagos objeto)
		{
			TblDocPagos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Edit(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

			}

			return objeto_retorno;
		}


		/// <summary>
		/// Obtiene los documentos de pago para el proceso de contabilizacion
		/// </summary>
		/// <param name="codigo_transaccion">numero de la transaccion</param>
		/// <param name="fecha_inicial">rango de fecha incial</param>
		/// <param name="fecha_final">rango de fecha final</param>
		/// <param name="numero_documento">numero del documento</param>
		/// <param name="incluye_sincronizado">Indica si incluye los documentos que ya fueron sinconronizados a contabilidad</param>
		/// <returns></returns>
		public List<TblDocPagos> ConsultarContabilizar(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, bool incluye_sincronizado)
		{

			long num_doc = -1;
			long.TryParse(numero_documento, out num_doc);

			if (num_doc > 0)
			{
				var datos_Documento = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos")
									   where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
											 && Doc.IntRecibo == num_doc
											 && ((Doc.TblDetallePagos.Count > 0) || (Doc.TblForPagos.Count > 0))
									   select Doc).ToList();

				return datos_Documento;
			}

			List<string> Lstcodigo_transaccion = null;
			if (string.IsNullOrEmpty(codigo_transaccion))
			{
				codigo_transaccion = "*";
				Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
			}
			else
			{
				Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
			}

			fecha_inicial = fecha_inicial.Date;

			fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);


			int contabilizado = 0;

			if (incluye_sincronizado == true)
			{
				contabilizado = 2;
			}

			var datos = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos").Include("TblTransacciones")
						 where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
							   && (Lstcodigo_transaccion.Contains(Doc.IntTipoRecibo.ToString()) || codigo_transaccion.Equals("*"))
							   && ((Doc.TblDetallePagos.Count > 0) || (Doc.TblForPagos.Count > 0))
							   && Doc.TblTransacciones.IntCausacion == 2
						 select Doc).ToList();

			return datos;
		}


	}
}
