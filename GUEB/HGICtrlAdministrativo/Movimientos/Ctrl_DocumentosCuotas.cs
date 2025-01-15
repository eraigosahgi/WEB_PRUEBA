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
    public class Ctrl_DocumentosCuotas : BaseObject<TblDocumentosCuotas>
    {

        #region Constructores 

        public Ctrl_DocumentosCuotas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblDocumentosCuotas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDocumentosCuotas Insertar(TblDocumentosCuotas objeto)
        {
            TblDocumentosCuotas objeto_retorno = null;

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
        /// Actualiza un registro existente en TblDocumentosCuotas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDocumentosCuotas Actualizar(TblDocumentosCuotas objeto)
        {
            TblDocumentosCuotas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntEmpresa = objeto.IntEmpresa;
                objeto_retorno.IntTransaccion = objeto.IntTransaccion;
                objeto_retorno.IntDocumento = objeto.IntDocumento;
                objeto_retorno.IntCuota = objeto.IntCuota;
                objeto_retorno.DatVencimiento = objeto.DatVencimiento;
                objeto_retorno.IntPorcentaje = objeto.IntPorcentaje;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.IntInteres = objeto.IntInteres;
                objeto_retorno.IntCapital = objeto.IntCapital;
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
        /// Elimina un registro en TblDocumentosCuotas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDocumentosCuotas Eliminar(TblDocumentosCuotas objeto)
        {
            TblDocumentosCuotas objeto_retorno = null;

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

        public TblDocumentosCuotas Eliminar(Guid StrIdSeguridad)
        {
            TblDocumentosCuotas objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(StrIdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        public bool EliminarAll(string transaccion, int documento)
        {
            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                string Strsql = string.Format("ALTER TABLE TblDocumentosCuotas DISABLE TRIGGER ALL; DELETE FROM TblDocumentosCuotas WHERE IntEmpresa = {0} and IntTransaccion = '{1}' and IntDocumento = {2}; ALTER TABLE TblDocumentosCuotas ENABLE TRIGGER ALL;", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa, transaccion, documento);

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                return true;
            }
            catch (Exception e)
            {
                Utilitario.Almacenar("Ctrl_DocumentosCuotas/EliminarAll: " + e.Message + " - " + e.StackTrace, "8902", "TRAZABILIDAD");
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblDocumentosCuotas> Consultar()
        {
            var datos = (from item in context.TblDocumentosCuotas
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
                    resultado = DataSourceLoader.Load(context.TblDocumentosCuotas.Where(x => x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa), loadOptions);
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
        public TblDocumentosCuotas Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblDocumentosCuotas
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }


        public List<TblDocumentosCuotas> Consultar(string transaccion, int documento)
        {

            var datos = (from item in context.TblDocumentosCuotas
                         where item.IntTransaccion == transaccion
                         && item.IntDocumento == documento
                         && item.IntTransaccion == transaccion
                         select item).ToList();

            return datos;
        }


        public decimal GetDocumentoValorCuotas(string transaccion, int documento, Byte tipo)
        {

            switch (tipo)
            {
                case 0:
                    // Caso 0: Sumar los valores
                    return (from cuotas in context.TblDocumentosCuotas
                            where cuotas.IntTransaccion == transaccion
                               && cuotas.IntDocumento == documento
                               && cuotas.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            select (decimal?)cuotas.IntValor).Sum() ?? 0;


                case 1:
                    // Caso 1: Contar las cuotas
                    return (from cuotas in context.TblDocumentosCuotas
                            where cuotas.IntTransaccion == transaccion
                               && cuotas.IntDocumento == documento
                               && cuotas.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            select cuotas.IntCuota).Count();
                default:
                    return 0;
            }
        }

        public DateTime GetDocumentoCuotasCampoDate(string transaccion, int documento)
        {
            try
            {

                var resultado = (from cuotas in context.TblDocumentosCuotas
                        where cuotas.IntTransaccion == transaccion
                           && cuotas.IntDocumento == documento
                           && cuotas.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                        select cuotas.DatVencimiento).FirstOrDefault();

                return resultado ?? DateTime.Parse("1900-01-01");
            }
            catch (Exception)
            {
                return DateTime.Parse("1900-01-01");
            }
        }

        #endregion

    }
}

