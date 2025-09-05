using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_MovimientoBancario : BaseObject<TblForPagos>
	{
		#region Controlador
		public Ctrl_MovimientoBancario(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}
		#endregion

		#region Consultar
		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblForPagos> Consultar()
		{
			var datos = (from item in context.TblForPagos
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblForPagos Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblForPagos
						 where item.IntTipoRecibo == codigo
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Consulta un pago por id de seguridad
		/// </summary>
		/// <param name="id_seguridad">IdSeguridad</param>
		/// <returns></returns>
		public TblForPagos ConsultarPorIdSeguridad(Guid id_seguridad)
		{

			var datos = (from item in context.TblForPagos
						 where item.IdSeguridad == id_seguridad
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Consulta el consecutivo actual para el campo IntRegistro
		/// </summary>
		/// <param name="tipo">IntTipoRecibo</param>
		/// <param name="recibo">IntRecibo</param>
		/// <returns>int</returns>
		public int ConsultarConsecutivo(string tipo, int recibo)
		{
			if (string.IsNullOrEmpty(tipo))
				throw new ApplicationException("No se encontró el tipo.");
			int datos = 0;
			try
			{
				datos = (from item in context.TblForPagos
						 where item.IntTipoRecibo == tipo
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IntRecibo == recibo
						 select item).Max(x => x.IntRegistro);
			}
			catch (Exception)
			{
				return 0;
			}

			return datos;
		}

		#endregion

		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblForPagos Insertar(TblForPagos objeto)
		{
			TblForPagos objeto_retorno = null;
            Cl_FuncionesBDErp obj_bdErp = new Cl_FuncionesBDErp(autenticacion);

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.StrCaja = (string.IsNullOrEmpty(objeto.StrCaja)) ? "0" : objeto.StrCaja;
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;				
				objeto.StrDocumento = (string.IsNullOrEmpty(objeto.StrDocumento)) ? "0" : objeto.StrDocumento;
                objeto.IntTurno = obj_bdErp.GetCajaTurno(objeto.StrCaja);
				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}
		#endregion

		#region Eliminar
		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblForPagos Eliminar(TblForPagos objeto)
		{
			TblForPagos objeto_retorno = null;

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

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}
        #endregion

        #region Servicios Web
        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Actualiza los documentos de movimientos bancarios en la base de datos
        /// </summary>
        /// <param name="detalles_movimiento_bancario">detalles_movimiento_bancario</param>
        /// <returns>Lista de datos de los documentos de movimientos bancarios creados</returns>
        public List<PagoForma> Actualizar(List<PagoForma> detalles_movimiento_bancario)
        {
            try
            {
                foreach (var item in detalles_movimiento_bancario)
                {
                    try
                    {
                        TblForPagos tmp_detalle_pago = Actualizar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return detalles_movimiento_bancario;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Actualiza un documento de movimiento bancario en la base de datos
        /// </summary>
        /// <param name="movimiento_bancario">movimiento_bancario</param>
        /// <returns>documento de movimiento bancario actualizados</returns>
        public TblForPagos Actualizar(PagoForma movimiento_bancario)
        {
            try
            {
                // valida que el objeto no contenga error
                PagoForma pago_forma = new PagoForma();
                Ctrl_FormasPago ctrl_FormasPago = new Ctrl_FormasPago(autenticacion);
                if (movimiento_bancario.Error != null)
                    return pago_forma.Convertir(movimiento_bancario);

                // valida los datos del movimiento bancario
                movimiento_bancario = ctrl_FormasPago.Validar(movimiento_bancario, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblForPagos doc_pago_movimiento_bancario = pago_forma.Convertir(movimiento_bancario);

                // actualiza el movimiento bancario en la base de datos         
                this.Edit(doc_pago_movimiento_bancario);

                return doc_pago_movimiento_bancario;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
