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
    public class Ctrl_Bancos : BaseObject<TblBancos>
    {
        #region Constructores 

        public Ctrl_Bancos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblBancos> Consultar()
        {
            var datos = (from item in context.TblBancos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblBancos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");



            var datos = (from item in context.TblBancos
                         where item.StrIdBanco.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBancos Insertar(TblBancos objeto)
        {
            TblBancos objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdBanco);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
        public TblBancos Actualizar(TblBancos objeto, string codigo)
        {
            TblBancos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdBanco;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdBanco", objeto.StrIdBanco),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
                    new SqlParameter("@StrCuentaNIIF", objeto.StrCuentaNIIF),
                    new SqlParameter("@StrCuentaPCGA", objeto.StrCuentaPCGA),
                    new SqlParameter("@StrSucursal", objeto.StrSucursal),
                    new SqlParameter("@StrCCosto", objeto.StrCCosto),
                    new SqlParameter("@StrSubCCosto", objeto.StrSubCCosto),
                    new SqlParameter("@IntConsecutivo", objeto.IntConsecutivo),
                    new SqlParameter("@IntIncrementa", objeto.IntIncrementa),
                    new SqlParameter("@IntFormatoEgreso", objeto.IntFormatoEgreso),
                    new SqlParameter("@StrNumCuenta", objeto.StrNumCuenta),
                    new SqlParameter("@IntConsElectronica", objeto.IntConsElectronica),
                    new SqlParameter("@StrEntidad", objeto.StrEntidad),
                    new SqlParameter("@IntAch", objeto.IntAch),
                    new SqlParameter("@StrId1", objeto.StrId1),
                    new SqlParameter("@StrOficina", objeto.StrOficina),
                    new SqlParameter("@StrComercioConfigId", objeto.StrComercioConfigId),
                    new SqlParameter("@StrComercioConfigDescrip", objeto.StrComercioConfigDescrip),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };

                string cambio_codigo = (codigo != objeto.StrIdBanco) ? "StrIdBanco = @StrIdBanco," : string.Empty;

                string sql_script = string.Format("UPDATE TblBancos set {0} ", cambio_codigo)
                + "StrDescripcion = @StrDescripcion, "
                + "StrConcepto = @StrConcepto, "
                + "StrCuentaNIIF = @StrCuentaNIIF, "
                + "StrCuentaPCGA = @StrCuentaPCGA, "
                + "StrSucursal = @StrSucursal, "
                + "StrCCosto = @StrCCosto, "
                + "IntConsecutivo = @IntConsecutivo, "
                + "IntIncrementa = @IntIncrementa, "
                + "IntFormatoEgreso = @IntFormatoEgreso, "
                + "IntTipoCuenta = @IntTipoCuenta, "
                + "StrNumCuenta = @StrNumCuenta, "
                + "IntConsElectronica = @IntConsElectronica, "
                + "StrEntidad = @StrEntidad, "
                + "IntAch = @IntAch, "
                + "StrTercero = @StrTercero, "
                + "StrId1 = @StrId1, "
                + "StrOficina = @StrOficina, "
                + "StrComercioConfigId = @StrComercioConfigId, "
                + "StrComercioConfigDescrip = @StrComercioConfigDescrip, "
                + "IdSeguridad = @IdSeguridad "
                + "WHERE StrIdClase = @codigo";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.StrIdBanco);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdBanco);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
        public TblBancos Eliminar(TblBancos objeto)
        {
            TblBancos objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdBanco);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion
    }
}