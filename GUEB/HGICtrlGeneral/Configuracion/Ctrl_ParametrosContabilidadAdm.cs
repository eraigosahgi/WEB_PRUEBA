

using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_ParametrosContabilidadAdm : BaseObject<TblParametrosContabilidadAdm>
	{
		#region Constructores 

		public Ctrl_ParametrosContabilidadAdm(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParametrosContabilidadAdm Insertar(TblParametrosContabilidadAdm objeto)
		{
			TblParametrosContabilidadAdm objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Convertir(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{


				if (e.InnerException.InnerException.Message.Contains("PK_TblRetRegimen"))
				{
					throw new ApplicationException("Impuesto duplicado");
				}
				else
				{
					string mensaje_adicional = string.Empty;

					if (objeto != null)
						mensaje_adicional = string.Format("Código '{0}'", objeto.IntId);

					throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
				}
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
		public TblParametrosContabilidadAdm Eliminar(Guid IdSeguridad)
		{
			TblParametrosContabilidadAdm objeto_retorno = null;

			try
			{

				objeto_retorno = Consultar(IdSeguridad);


				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto_retorno != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno.IntId);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

        /// <summary>
        /// Eliminar por IntId
        /// </summary>
        /// <param name="Codigo"></param>
        /// <returns></returns>
        public TblParametrosContabilidadAdm Eliminar(int Codigo)
        {
            TblParametrosContabilidadAdm objeto_retorno = null;

            try
            {

                objeto_retorno = Consultar(Codigo);


                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto_retorno != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno.IntId);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblParametrosContabilidadAdm> Consultar(string codigo_transaccion, int tipo)
		{
			var datos = (from item in context.TblParametrosContabilidadAdm
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IntTransaccion.Equals(codigo_transaccion)
						 && item.IntCabeza == tipo
						 select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblParametrosContabilidadAdm Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblParametrosContabilidadAdm
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();

			return datos;
		}



		public TblParametrosContabilidadAdm ConsultarPorCodigo(Guid codigo)
		{
			var datos = (from item in context.TblParametrosContabilidadAdm
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IdSeguridad == codigo
						 select item).FirstOrDefault();

			return datos;
		}


		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblParametrosContabilidadAdm Consultar(int codigo)
		{

			var datos = (from item in context.TblParametrosContabilidadAdm
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						  && item.IntId == codigo
						 select item).FirstOrDefault();

			return datos;
		}


		#endregion

		#region Actualizar
		public TblParametrosContabilidadAdm Actualizar(TblParametrosContabilidadAdm objeto)
		{

			TblParametrosContabilidadAdm objeto_bd = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd = Consultar(objeto.IntId);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_bd.IntBase = objeto.IntBase;
				objeto_bd.IntPorcentaje = objeto.IntPorcentaje;
				objeto_bd.IntRegimenTercero = objeto.IntRegimenTercero;
				objeto_bd.StrIva = objeto.StrIva;
				objeto_bd.StrImpuesto1 = objeto.StrImpuesto1;
                objeto_bd.StrImpuesto2 = objeto.StrImpuesto2;
                objeto_bd.StrIRetFte = objeto.StrIRetFte;
				objeto_bd.IntResp05 = objeto.IntResp05;
				objeto_bd.IntValor = objeto.IntValor;
				objeto_bd.StrAgrupar = objeto.StrAgrupar;
				objeto_bd.StrCuentaNIIF = objeto.StrCuentaNIIF;
				objeto_bd.StrCuentaPCGA = objeto.StrCuentaPCGA;
				objeto_bd.StrDetalle = objeto.StrDetalle;
				objeto_bd.StrDocRef = objeto.StrDocRef;
				objeto_bd.StrDocumento = objeto.StrDocumento;
				objeto_bd.StrNaturaleza = objeto.StrNaturaleza;
				objeto_bd.StrLinea = objeto.StrLinea;
				objeto_bd.StrNit = objeto.StrNit;

				this.Edit(objeto_bd);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				/*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Parametro Comprobante '{0}'", objeto.IntTransaccion);

					Cl_RegistroLog.Guardar(string.Format("{0}", objeto.IntTransaccion), "Parametro Comprobante", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/
				if (objeto != null)
					mensaje_adicional = string.Format("Parametro Comprobante '{0}'", objeto.IntTransaccion);

				Cl_RegistroLog.Guardar(string.Format("{0}", objeto.IntTransaccion), "Parametro Comprobante", e.Message, e.InnerException.Message);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			//TblParametrosContabilidadAdm objeto_bd2 = ConsultarPorCodigo(objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

			//List<TblDetalleDocumentos> detalle = new List<TblDetalleDocumentos>();
			//Ctrl_DocumentosDetalle ctrl_detalle = new Ctrl_DocumentosDetalle(autenticacion);
			//detalle = ctrl_detalle.Consultar(objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

			//objeto_bd2.TblDetalleDocumentos = detalle;
			return objeto_bd;
		}




		#endregion

		#region Convertir


		public TblParametrosContabilidadAdm Convertir(TblParametrosContabilidadAdm objeto)
		{
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//General
				objeto.IdSeguridad = Guid.NewGuid();
				objeto.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.StrSucursal = "0";
				objeto.IntOriCCosto = 0;
				objeto.StrCCosto = "0";
				objeto.StrSubCCosto = "0";
				objeto.StrTercero2 = "0";
				objeto.IntBase2 = string.Empty;
				objeto.IntVigente = 1;
				objeto.StrFPago = "*";

				objeto.StrParametro1Tercero = "*";
				objeto.StrTarActividad = "*";

				objeto.StrCCostoF = (string.IsNullOrEmpty(objeto.StrCCostoF)) ? "*" : objeto.StrCCostoF;
				objeto.StrSucursalF = (string.IsNullOrEmpty(objeto.StrSucursalF)) ? "*" : objeto.StrSucursalF;
				objeto.StrIRetFte = (string.IsNullOrEmpty(objeto.StrIRetFte)) ? "*" : objeto.StrIRetFte;
				objeto.StrImpuesto1 = (string.IsNullOrEmpty(objeto.StrImpuesto1)) ? "*" : objeto.StrImpuesto1;
                objeto.StrImpuesto2 = (string.IsNullOrEmpty(objeto.StrImpuesto2)) ? "*" : objeto.StrImpuesto2;
                objeto.StrIva = (string.IsNullOrEmpty(objeto.StrIva)) ? "*" : objeto.StrIva;
				objeto.StrLinea = (string.IsNullOrEmpty(objeto.StrLinea)) ? "*" : objeto.StrLinea;
				objeto.StrVendedor = (string.IsNullOrEmpty(objeto.StrVendedor)) ? "*" : objeto.StrVendedor;
				objeto.StrCartera = (string.IsNullOrEmpty(objeto.StrCartera)) ? "*" : objeto.StrCartera;
				objeto.StrTarActividad = (string.IsNullOrEmpty(objeto.StrTarActividad)) ? "*" : objeto.StrTarActividad;
				objeto.IntTipoTercero = (string.IsNullOrEmpty(objeto.IntTipoTercero)) ? "*" : objeto.IntTipoTercero;

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}'", objeto.IntTransaccion);

				Cl_RegistroLog.Guardar(objeto.IntTransaccion, "Comprobantes", e.Message, e.InnerException.Message);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto;
		}


		#endregion
	}
}
