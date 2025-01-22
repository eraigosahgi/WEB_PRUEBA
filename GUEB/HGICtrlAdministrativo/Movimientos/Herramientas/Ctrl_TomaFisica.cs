using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HGICtrlAdministrativo.Movimientos.Herramientas
{
    public class Ctrl_TomaFisica : BaseObject<TblFisico>
    {

        #region Constructores
        private ModeloAutenticacion auth;

        public Ctrl_TomaFisica(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFisico> Consultar()
        {
            var datos = (from item in context.TblFisico
                         select item).ToList();

            return datos;
        }

        #region ConsultarBodega

        public List<TblFisico> ConsultarBodega(string codigo_bodega, short anyo, short periodo)
        {
            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");

            var datos = (from item in context.TblFisico.Include("TblProductos")
                         where item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         where item.IntBodega.Equals(codigo_bodega)
                         select item).ToList();

            return datos;
        }

        #endregion

        #region Consultar_Codigo_Producto
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFisico Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblFisico
                         where item.StrProducto.Equals(codigo)
                         select item).FirstOrDefault();


            return datos;
        }
        #endregion

        #region Consulta_IdSeguridad
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFisico ConsultarIdSeguridad(Guid IdSeguridad)
        {

            var datos = (from item in context.TblFisico.Include("TblProductos")
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();


            return datos;
        }
        #endregion

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFisico Insertar(TblFisico objeto)
        {
            TblFisico objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno.IntBodega = objeto.IntBodega;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.IntFisico = objeto.IntFisico;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;
                objeto_retorno.IntImprimir = objeto.IntImprimir;

                objeto_retorno = this.Add(objeto);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblFisico Actualizar(TblFisico objeto)
        {
            TblFisico objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = ConsultarIdSeguridad(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.IntFisico = objeto.IntFisico;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;
                objeto_retorno.IntImprimir = objeto.IntImprimir;

                objeto_retorno = this.Edit(objeto_retorno);


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Eliminación_Individual
        /// <summary>
        /// Elimina un registro de TblFisico
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblFisico Eliminacion_Individual(Guid IdSeguridad)
        {
            TblFisico objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = ConsultarIdSeguridad(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");


                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (IdSeguridad != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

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
        public TblFisico Eliminar(TblFisico objeto)
        {
            TblFisico objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntBodega);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Convertir
        public TblFisico Convertir(TblFisico objeto)
        {
            TblFisico objeto_retorno = new TblFisico();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.StrLote = "0";
                objeto_retorno.StrTalla = "0";
                objeto_retorno.StrColor = "0";
                objeto_retorno.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.StrUbicacion = "0";
                objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntBodega);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;

        }
        #endregion

        #region Diferencia Fisico
        public void CalcularDiferenciasFisico(byte PDiferencias, bool PSoloFisico1)
        {
            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                string Strsql;

                Strsql = "ALTER TABLE TblFisicoinf DISABLE TRIGGER ALL; DELETE  From TblFisicoinf;";
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);


                short costoxlote = context.TblEmpresas.Where(x => x.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).Select(x => x.IntCostoLote).FirstOrDefault();

                Strsql = "ALTER TABLE TblFisico DISABLE TRIGGER ALL" + Environment.NewLine;
                Strsql += "UPDATE TblFisico" + Environment.NewLine;
                Strsql += "Set IntCantidad = IntFisico - IntEntradas + IntSalidas" + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "And IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                Strsql += "ALTER TABLE TblDocumentosCuotas ENABLE TRIGGER ALL" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote,StrTalla,StrColor, StrUbicacion)" + Environment.NewLine;
                Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor, StrUbicacion " + Environment.NewLine;
                Strsql += "From QrySaldosInv as TblSaldosInv" + Environment.NewLine;
                Strsql += "WHERE TblSaldosInv.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And TblSaldosInv.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "And TblSaldosInv.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                Strsql += "Union " + Environment.NewLine;
                Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor, StrUbicacion " + Environment.NewLine;
                Strsql += "From TblFisico" + Environment.NewLine;
                Strsql += "WHERE IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "And IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (PSoloFisico1)
                {
                    Strsql = "Delete From TblFisicoInf " + Environment.NewLine;
                    Strsql += "Where IntExistencia = 0" + Environment.NewLine;

                    Strsql += "And cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote + '-' +  StrTalla + '-' +  StrColor + '-' + StrUbicacion not in(" + Environment.NewLine;
                    Strsql += "Select cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote  + '-' +  StrTalla + '-' +  StrColor + '-' + StrUbicacion " + Environment.NewLine;
                    Strsql += "From TblFisico" + Environment.NewLine;
                    Strsql += "Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                    Strsql += "And IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                    Strsql += "And IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                    Strsql += ")" + Environment.NewLine;

                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }

                Strsql = "UPDATE TblFisicoInf " + Environment.NewLine;
                Strsql += "SET TblFisicoInf.InTExistencia = Tblfisico.intcantidad" + Environment.NewLine;
                Strsql += ", TblFisicoInf.IntImprimir = Tblfisico.IntImprimir" + Environment.NewLine;
                Strsql += ", TblFisicoInf.StrObservaciones = Tblfisico.StrObservaciones" + Environment.NewLine;
                Strsql += "From TblFisicoInf INNER JOIN TblFisico ON TblFisicoInf.IntEmpresa = TblFisico.IntEmpresa ";
                Strsql += "AND TblFisicoInf.StrProducto = TblFisico.StrProducto" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.IntBodega = TblFisico.IntBodega" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrLote = TblFisico.StrLote" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrTalla = TblFisico.StrTalla" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrColor = TblFisico.StrColor" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrUbicacion = TblFisico.StrUbicacion" + Environment.NewLine;
                Strsql += "WHERE TblFisico.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And TblFisico.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "AND TblFisico.IntPeriodo= " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "UPDATE TblFisicoInf" + Environment.NewLine;
                Strsql += "SET TblFisicoInf.IntKardex = tblsaldosInv.intcantidadfinal" + Environment.NewLine;
                Strsql += ",TblFisicoInf.IntCosto = case when tblsaldosInv.intValorFinal is null then 0 else TblSaldosInv.IntValorFinal end" + Environment.NewLine;
                Strsql += "From TblFisicoInf " + Environment.NewLine;
                Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" + Environment.NewLine;
                Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrProducto = TblSaldosInv.StrProducto" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrLote = TblSaldosInv.StrLote" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrTalla = TblSaldosInv.StrTalla" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrColor = TblSaldosInv.StrColor" + Environment.NewLine;
                Strsql += "AND TblFisicoInf.StrUbicacion = TblSaldosInv.StrUbicacion" + Environment.NewLine;
                Strsql += "WHERE TblSaldosInv.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And TblSaldosInv.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "And TblSaldosInv.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (costoxlote == 0)
                {
                    Strsql = "UPDATE TblFisicoinf set intcosto = case when tblsaldosInv.intValorFinal is null then 0 else TblFisicoInf.IntCosto end" + Environment.NewLine;
                    Strsql += "From TblFisicoInf " + Environment.NewLine;
                    Strsql += "INNER Join QrySaldosInv As TblSaldosInv On TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" + Environment.NewLine;
                    Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega " + Environment.NewLine;
                    Strsql += " And TblFisicoInf.StrProducto = TblSaldosInv.StrProducto " + Environment.NewLine;
                    Strsql += "WHERE TblSaldosInv.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                    Strsql += "And TblSaldosInv.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                    Strsql += "And TblSaldosInv.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }

                Strsql = "UPDATE TblFisicoInf SET TblFisicoInf.IntDiferencia = [tblfisicoinf].[IntExistencia]-[tblfisicoinf].[IntKardex]" + Environment.NewLine;
                Strsql += "ALTER TABLE TblFisicoInf ENABLE TRIGGER ALL" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException); ;
            }
        }

        #endregion



    }
}
