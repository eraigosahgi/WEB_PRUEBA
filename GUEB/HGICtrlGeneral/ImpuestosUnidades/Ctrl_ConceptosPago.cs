using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Perfiles;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
    public class Ctrl_ConceptosPago : BaseObject<TblConceptosPago>
    {
        #region Constructores 

        public Ctrl_ConceptosPago(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConceptosPago> Consultar()
        {
			Ctrl_OpcionesExtrasPorPerfil _objeto = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);
			var ConceptosPagoPermisos = _objeto.consultarPermisos("6", autenticacion.App_Usuario);

			var conceptosPagoPermitidos = ConceptosPagoPermisos.Select(e => e.Opcion).ToList();

			var datos = (from item in context.TblConceptosPago
						 where (conceptosPagoPermitidos.Any() ? conceptosPagoPermitidos.Contains(item.StrIdConceptoPago) : true)
						 select item).ToList();

			return datos;
        }

        /// <summary>
		/// Consulta Generica por devexpress de filtros y paginacion
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool extras = true)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
					if (extras)
					{
						// Consultar permisos extras
						Ctrl_OpcionesExtrasPorPerfil _objeto = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);
						var ConceptosPagoPermisos = _objeto.consultarPermisos("6", autenticacion.App_Usuario);

						var conceptosPagoPermitidos = ConceptosPagoPermisos.Select(e => e.Opcion).ToList();

						resultado = DataSourceLoader.Load(context.TblConceptosPago.Where(x => conceptosPagoPermitidos.Any() ? conceptosPagoPermitidos.Contains(x.StrIdConceptoPago) : true), loadOptions);
					}
					else
					{
						resultado = DataSourceLoader.Load(context.TblConceptosPago, loadOptions);
					}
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
        public TblConceptosPago Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");



            var datos = (from item in context.TblConceptosPago
                         where (item.StrIdConceptoPago.Equals(codigo) || codigo.Equals("*"))
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de conceptos de pago o uno especifico por código
        /// </summary>
        /// <param name="codigo">código del concepto de pago</param>
        /// <returns>codigo</returns>
        public List<TblConceptosPago> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");



            var datos = (from item in context.TblConceptosPago
                         where item.StrIdConceptoPago.Equals(codigo) || codigo.Equals("*")
                         select item).ToList();

            return datos;
        }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConceptosPago Insertar(TblConceptosPago objeto)
        {
            TblConceptosPago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConceptosPago Actualizar(TblConceptosPago objeto, string codigo)
        {
            TblConceptosPago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdConceptoPago;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdConceptoPago", objeto.StrIdConceptoPago),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
                    new SqlParameter("@IntTipoConcepto", objeto.IntTipoConcepto),
                    new SqlParameter("@IntValor", objeto.IntValor),
                    new SqlParameter("@StrCuentaNIIF", objeto.StrCuentaNIIF),
                    new SqlParameter("@StrCuentaPCGA", objeto.StrCuentaPCGA),
                    new SqlParameter("@IntCartera", objeto.IntCartera),
                    new SqlParameter("@IntActualizaValor", objeto.IntActualizaValor),
                    new SqlParameter("@IntComision", objeto.IntComision),
                    new SqlParameter("@IntOperacion", objeto.IntOperacion),
                    new SqlParameter("@IntValidasaldocartera", objeto.IntValidasaldocartera),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };

                string cambio_codigo = (codigo != objeto.StrIdConceptoPago) ? "StrIdConceptoPago = @StrIdConceptoPago," : string.Empty;

                string sql_script = string.Format("UPDATE TblConceptosPago set {0} StrDescripcion = @StrDescripcion, IntTipoConcepto = @IntTipoConcepto, IntValor = @IntValor, StrCuentaNIIF = @StrCuentaNIIF, StrCuentaPCGA = @StrCuentaPCGA, IntCartera = @IntCartera, IntActualizaValor = @IntActualizaValor, IntValidasaldocartera = @IntValidasaldocartera, IntOperacion = @IntOperacion, IntComision = @IntComision WHERE StrIdConceptoPago = @codigo", cambio_codigo);

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.StrIdConceptoPago);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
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
        public TblConceptosPago Eliminar(TblConceptosPago objeto)
        {
            TblConceptosPago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion
    }
}