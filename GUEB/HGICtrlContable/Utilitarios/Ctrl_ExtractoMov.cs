using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_ExtractoMov : BaseObject<TblExtractoMov>
    {

        #region Constructores 

        public Ctrl_ExtractoMov(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblExtractoMov
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtractoMov Insertar(TblExtractoMov objeto)
        {
            TblExtractoMov objeto_retorno = null;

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

        /// <summary>
        /// Inserta en TblExtratoMov si el origen es 1 (Administrativo)
        /// </summary>
        /// <param name="banco"></param>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        public void InsertarOrigenAdmin(string banco, short anyo, short periodo)
        {
            List<TblForPagos> query = (from tblForPagos in context.TblForPagos
                                       join tblDocPagos in context.TblDocPagos
                                           on new { tblForPagos.IntEmpresa, tblForPagos.IntTipoRecibo, tblForPagos.IntRecibo }
                                           equals new { tblDocPagos.IntEmpresa, tblDocPagos.IntTipoRecibo, tblDocPagos.IntRecibo }
                                       join tblTransacciones in context.TblTransacciones
                                           on new { tblDocPagos.IntEmpresa, IntTransaccion = tblDocPagos.IntTipoRecibo }
                                           equals new { tblTransacciones.IntEmpresa, IntTransaccion = tblTransacciones.IntIdTransaccion }
                                       where tblDocPagos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                             && tblDocPagos.IntAno == anyo
                                             && tblDocPagos.IntPeriodo == periodo
                                             && tblTransacciones.IntCuadre != 0
                                             && tblForPagos.StrBanco == banco
                                       select tblForPagos).ToList();

            TblExtractoMov objeto_extractomov = new TblExtractoMov();

            foreach (var item in query)
            {                
                objeto_extractomov.StrBanco = banco;
                objeto_extractomov.IntTransaccion = item.TblDocPagos.IntTipoRecibo;
                objeto_extractomov.IntDocumento = item.TblDocPagos.IntRecibo;
                objeto_extractomov.DatFecha = item.TblDocPagos.DatFecha;
                objeto_extractomov.StrDocumento = item.StrDocumento;
                objeto_extractomov.IntNaturaleza = Convert.ToInt16(item.IntNaturaleza);
                objeto_extractomov.IntValor = item.IntValor;
                objeto_extractomov.IntConciliado = 0;
                this.Add(objeto_extractomov);
            }
        }


        /// <summary>
        /// Inserta en TblExtratoMov si el origen es 2 (Contable)
        /// </summary>
        /// <param name="banco"></param>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        public void InsertarValoresDebitos(string banco, short anyo, short periodo)
        {
            var queryDebito = from tblConDetalleDocumentos in context.TblConDetalleDocumentos
                              join tblConDocumentos in context.TblConDocumentos
                                  on new { tblConDetalleDocumentos.IntEmpresa, tblConDetalleDocumentos.StrComprobante, tblConDetalleDocumentos.IntDocumento }
                                  equals new { tblConDocumentos.IntEmpresa, tblConDocumentos.StrComprobante, tblConDocumentos.IntDocumento }
                              join tblBancos in context.TblBancos
                              on (autenticacion.App_Parametros.UsuarioModoContable == 1 ? tblConDetalleDocumentos.StrCuentaNIIF : tblConDetalleDocumentos.StrCuentaPCGA)
                              equals (autenticacion.App_Parametros.UsuarioModoContable == 1 ? tblBancos.StrCuentaNIIF : tblBancos.StrCuentaPCGA)
                              where tblConDocumentos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                    && tblConDocumentos.IntAno == anyo
                                    && tblConDocumentos.IntPeriodo == periodo
                                    && tblBancos.StrIdBanco == banco
                                    && tblConDetalleDocumentos.IntDebito != 0
                              select new
                              {
                                  tblBancos.StrIdBanco,
                                  tblConDetalleDocumentos.StrComprobante,
                                  tblConDetalleDocumentos.IntDocumento,
                                  tblConDocumentos.DatFecha,
                                  tblConDetalleDocumentos.StrReferencia,
                                  IntNaturaleza = 1,
                                  tblConDetalleDocumentos.IntDebito
                              };

            TblExtractoMov objeto_extractomov = new TblExtractoMov();

            foreach (var item in queryDebito)
            {
                objeto_extractomov.StrBanco = banco;
                objeto_extractomov.IntTransaccion = item.StrComprobante;
                objeto_extractomov.IntDocumento = item.IntDocumento;
                objeto_extractomov.DatFecha = item.DatFecha;
                objeto_extractomov.StrDocumento = item.StrReferencia;
                objeto_extractomov.IntNaturaleza = Convert.ToInt16(item.IntNaturaleza);
                objeto_extractomov.IntValor = item.IntDebito;

                this.Add(objeto_extractomov);
            }
        }

        /// <summary>
        /// Insertar valores relacionados con Créditos
        /// </summary>
        /// <param name="banco"></param>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        public void InsertarValoresCreditos(string banco, short anyo, short periodo)
        {
            var queryDebito = from tblConDetalleDocumentos in context.TblConDetalleDocumentos
                              join tblConDocumentos in context.TblConDocumentos
                                  on new { tblConDetalleDocumentos.IntEmpresa, tblConDetalleDocumentos.StrComprobante, tblConDetalleDocumentos.IntDocumento }
                                  equals new { tblConDocumentos.IntEmpresa, tblConDocumentos.StrComprobante, tblConDocumentos.IntDocumento }
                              join tblBancos in context.TblBancos
                              on (autenticacion.App_Parametros.UsuarioModoContable == 1 ? tblConDetalleDocumentos.StrCuentaNIIF : tblConDetalleDocumentos.StrCuentaPCGA)
                              equals (autenticacion.App_Parametros.UsuarioModoContable == 1 ? tblBancos.StrCuentaNIIF : tblBancos.StrCuentaPCGA)
                              where tblConDocumentos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                    && tblConDocumentos.IntAno == anyo
                                    && tblConDocumentos.IntPeriodo == periodo
                                    && tblBancos.StrIdBanco == banco
                                    && tblConDetalleDocumentos.IntCredito != 0
                              select new
                              {
                                  tblBancos.StrIdBanco,
                                  tblConDetalleDocumentos.StrComprobante,
                                  tblConDetalleDocumentos.IntDocumento,
                                  tblConDocumentos.DatFecha,
                                  tblConDetalleDocumentos.StrReferencia,
                                  IntNaturaleza = 2,
                                  tblConDetalleDocumentos.IntCredito
                              };

            TblExtractoMov objeto_extractomov = new TblExtractoMov();

            foreach (var item in queryDebito)
            {
                objeto_extractomov.StrBanco = banco;
                objeto_extractomov.IntTransaccion = item.StrComprobante;
                objeto_extractomov.IntDocumento = item.IntDocumento;
                objeto_extractomov.DatFecha = item.DatFecha;
                objeto_extractomov.StrDocumento = item.StrReferencia;
                objeto_extractomov.IntNaturaleza = Convert.ToInt16(item.IntNaturaleza);
                objeto_extractomov.IntValor = item.IntCredito;

                this.Add(objeto_extractomov);
            }
        }

        public void BuscaMovimiento(int origen, byte tipo, string banco, short anyo, short periodo)
        {
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            string StrTipo = "";
            string Strsql = "";

            Ctrl_Extracto _ext = new Ctrl_Extracto(autenticacion);

            try
            {
                switch (tipo)
                {
                    case 1:
                        StrTipo = "Por Fecha";
                        break;

                    case 2:
                        StrTipo = "Por Valor";
                        break;
                }

                List<TblExtractoMov> queryExtractoMov = (from tblExtractoMov in context.TblExtractoMov
                                       where tblExtractoMov.StrBanco == banco
                                             && tblExtractoMov.IntConciliado == 0
                                       select tblExtractoMov).ToList();

                foreach (var item in queryExtractoMov)
                {
                    try
                    {
                        item.IntValor = item.IntValor;

                    }
                    catch (Exception)
                    {
                        item.IntValor = 0;
                    }

                    if (origen == 1)
                    {
                        if (Cl_FuncionesBD.GetTransaccionCampoByte(item.IntTransaccion, "IntTipoPago", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 2)
                        {
                            item.IntValor = item.IntValor * -1;
                        }

                        if (Cl_FuncionesBD.GetTransaccionCampoByte(item.IntTransaccion, "IntTipoPago", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) != item.IntNaturaleza)
                        {
                            item.IntValor = item.IntValor * -1;
                        }
                    }
                    else if (item.IntNaturaleza == 2)
                    {
                        item.IntValor = item.IntValor * -1;
                    }

                    bool BolEncontro = false;
                    if (!BolEncontro)
                    {
                        string DocumentoMov = _ext.BuscaPagoExtractoExtracto(tipo, banco, anyo, periodo, item.StrDocumento, item.DatFecha.Value, item.IntValor.Value);
                        if (!string.IsNullOrEmpty(DocumentoMov))
                        {
                            BolEncontro = true;
                            item.IntConciliado = 1;

                            Strsql = "INSERT INTO TmpExtracto(IntTipoRecibo, IntRecibo, StrBanco, StrDocumentoM, StrDocumentoE, IntValor, IntExtracto, StrDetalle, DatFecha) ";
                            Strsql += "SELECT '" + item.IntTransaccion + "', " + item.IntDocumento + ", '" + banco + "', '" + item.StrDocumento + "', '" + DocumentoMov + "', " + item.IntValor + ", " + item.IntValor + ", '" + StrTipo + "', '" + item.DatFecha + "'";
                            Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                        }
                    }

                    if (tipo == 3)
                    {
                        if (!BolEncontro)
                        {
                            Strsql = "INSERT INTO TmpExtracto(IntTipoRecibo, IntRecibo, StrBanco, StrDocumentoM, IntValor, DatFecha) ";
                            Strsql += "SELECT '" + item.IntTransaccion + "', " + item.IntDocumento + ", '" + banco + "', '" + item.StrDocumento + "', " + item.IntValor + ", '" + item.DatFecha + "'";
                            Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                        }
                    }

                    this.Edit(item);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }




        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblExtractoMov
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtractoMov Actualizar(TblExtractoMov objeto)
        {
            TblExtractoMov objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntId);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntId = objeto.IntId;
                objeto_retorno.StrBanco = objeto.StrBanco;
                objeto_retorno.IntTransaccion = objeto.IntTransaccion;
                objeto_retorno.IntDocumento = objeto.IntDocumento;
                objeto_retorno.DatFecha = objeto.DatFecha;
                objeto_retorno.StrDocumento = objeto.StrDocumento;
                objeto_retorno.IntNaturaleza = objeto.IntNaturaleza;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.IntConciliado = objeto.IntConciliado;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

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
        /// Elimina un registro en TblExtractoMov
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtractoMov Eliminar(TblExtractoMov objeto)
        {
            TblExtractoMov objeto_retorno = null;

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

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblExtractoMov> Consultar()
        {
            var datos = (from item in context.TblExtractoMov
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblExtractoMov, loadOptions);
                    return resultado;
                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblExtractoMov Consultar(int codigo)
        {

            var datos = (from item in context.TblExtractoMov
                         where item.IntId == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Busca pago extracto mov
        /// </summary>
        /// <param name="tipo"></param>
        /// <param name="banco"></param>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        /// <param name="PStrDocumento"></param>
        /// <param name="PFecha"></param>
        /// <param name="Pvalor"></param>
        /// <returns></returns>
        public string BuscaPagoExtractoMov(int tipo, string banco, short anyo, short periodo, string StrDocumento, DateTime Fecha, decimal Valor)
        {
            string BuscaPagoExtractoMov = "";

            try
            {

                var query = from tblExtractoMov in context.TblExtractoMov
                            where tblExtractoMov.StrBanco == banco
                                  && tblExtractoMov.IntConciliado == 0
                                  && (tblExtractoMov.IntValor == Valor || tblExtractoMov.IntValor == -Valor)
                                  && tblExtractoMov.IntNaturaleza == (Valor < 0 ? 2 : 1)
                            select tblExtractoMov;

                if (tipo == 1)
                {
                    query = query.Where(item => item.DatFecha == Fecha);
                }

                var result = query.FirstOrDefault();

                if (result != null)
                {
                    result.IntConciliado = 1;

                    BuscaPagoExtractoMov = string.IsNullOrEmpty(result.StrDocumento) ? "0" : result.StrDocumento;

                    this.Edit(result);

                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }

            return BuscaPagoExtractoMov;
        }

        #endregion

    }
}

