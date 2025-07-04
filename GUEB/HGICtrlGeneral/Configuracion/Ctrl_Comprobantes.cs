using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;
using Newtonsoft.Json.Linq;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_Comprobantes : BaseObject<TblComprobantes>
	{

		#region Constructores 

		public Ctrl_Comprobantes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Actualizar
		public TblComprobantes Actualizar(TblComprobantes objeto)
		{

			TblComprobantes objeto_bd = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd = Consultar(objeto.StrIdComprobante);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd.StrDescripcion = objeto.StrDescripcion;
				objeto_bd.IntManConsecutivo = objeto.IntManConsecutivo;

				this.Edit(objeto_bd);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				/*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Parametro Comprobante '{0}'", objeto.StrDescripcion);

					Cl_RegistroLog.Guardar(string.Format("{0}", objeto.StrIdComprobante), "Parametro Comprobante", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/
				if (objeto != null)
					mensaje_adicional = string.Format("Parametro Comprobante '{0}'", objeto.StrDescripcion);

				Cl_RegistroLog.Guardar(string.Format("{0}", objeto.StrIdComprobante), "Parametro Comprobante", e.Message, e.InnerException.Message);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			//TblComprobantes objeto_bd2 = ConsultarPorCodigo(objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

			//List<TblDetalleDocumentos> detalle = new List<TblDetalleDocumentos>();
			//Ctrl_DocumentosDetalle ctrl_detalle = new Ctrl_DocumentosDetalle(autenticacion);
			//detalle = ctrl_detalle.Consultar(objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

			//objeto_bd2.TblDetalleDocumentos = detalle;
			return objeto_bd;
		}




		#endregion

		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblComprobantes Insertar(TblComprobantes objeto)
		{
			TblComprobantes objeto_retorno = null;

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
						mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdComprobante);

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
		public TblComprobantes Eliminar(Guid IdSeguridad)
		{
			TblComprobantes objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno.StrIdComprobante);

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
		public List<TblComprobantes> Consultar()
		{
			var datos = (from item in context.TblComprobantes
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}

        /// <summary>
		/// Obtiene la lista de Comprobantes para el control de DevExpress dxLookup.
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                // Agregar filtro empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }
                combinedFilter.Add(customFilter);
                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    // Consultar datos
                    resultado = DataSourceLoader.Load(context.TblComprobantes, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblComprobantes Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblComprobantes
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
					  && item.StrIdComprobante.Equals(codigo)
						 select item).FirstOrDefault();

			if (datos.IntManConsecutivo == null)
				datos.IntManConsecutivo = 0;

			return datos;
		}


		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblComprobantes Consultar(Guid codigo)
		{
			if (string.IsNullOrEmpty(codigo.ToString()))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblComprobantes
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
					  && item.IdSeguridad == codigo
						 select item).FirstOrDefault();

			if (datos.IntManConsecutivo == null)
				datos.IntManConsecutivo = 0;

			return datos;
		}




        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos de un comprobante
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_comprobante">codigo_comprobante</param>
        /// <returns>Datos del comprobante</returns>
        public TblComprobantes Consultar(int codigo_empresa, string codigo_comprobante)
        {
            try
            {
                var _comprobante = from comprobante in context.TblComprobantes
                                   where comprobante.IntEmpresa == codigo_empresa
                                   && comprobante.StrIdComprobante.Equals(codigo_comprobante)
                                   select comprobante;

                return _comprobante.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Convertir


        public TblComprobantes Convertir(TblComprobantes objeto)
		{
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//General
				objeto.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.IntConsecutivo = 0;
				objeto.IntInicial = 0;
				objeto.IntFinal = 0;
				objeto.IntDiferencia = 0;
				objeto.IntContFecha = 0;
				objeto.IdSeguridad = Guid.NewGuid();


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}'", objeto.StrIdComprobante);

				Cl_RegistroLog.Guardar(objeto.StrIdComprobante, "Comprobantes", e.Message, e.InnerException.Message);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto;
		}

		#endregion

	}
}
