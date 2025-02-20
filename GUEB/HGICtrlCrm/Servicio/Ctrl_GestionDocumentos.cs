using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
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


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_GestionDocumentos : BaseObject<TblGestionDocumentos>
    {

        #region Constructores 

        public Ctrl_GestionDocumentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblGestionDocumentos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblGestionDocumentos Insertar(TblGestionDocumentos objeto)
        {
            TblGestionDocumentos objeto_retorno = null;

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
        /// Actualiza un registro existente en TblGestionDocumentos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblGestionDocumentos Actualizar(TblGestionDocumentos objeto)
        {
            TblGestionDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntId);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntId = objeto.IntId;
                objeto_retorno.IntEmpresa = objeto.IntEmpresa;
                objeto_retorno.StrDocumento = objeto.StrDocumento;
                objeto_retorno.DatFecha = objeto.DatFecha;
                objeto_retorno.StrClaseDoc = objeto.StrClaseDoc;
                objeto_retorno.StrTipoDoc = objeto.StrTipoDoc;
                objeto_retorno.StrTercero = objeto.StrTercero;
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.StrEmpleado = objeto.StrEmpleado;
                objeto_retorno.StrArchivo = objeto.StrArchivo;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;
                objeto_retorno.IntEvento = objeto.IntEvento;
                objeto_retorno.IntTransaccion = objeto.IntTransaccion;
                objeto_retorno.IntDocumento = objeto.IntDocumento;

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
        /// Elimina un registro en TblGestionDocumentos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblGestionDocumentos Eliminar(TblGestionDocumentos objeto)
        {
            TblGestionDocumentos objeto_retorno = null;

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
        public List<TblGestionDocumentos> Consultar()
        {
            var datos = (from item in context.TblGestionDocumentos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public TblGestionDocumentos ConsultarSeguridad( Guid IdSeguridad)
        {
            var datos = (from item in context.TblGestionDocumentos
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene ruta archivo
        /// </summary>
        /// <returns>datos</returns>
        public string ConsultarRutaArchivo(string transaccion, int documento)
        {
            var datos = (from item in context.TblGestionDocumentos
                         where item.IntTransaccion == transaccion
                         && item.IntDocumento == documento
                         && item.IntEmpresa ==  autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item.StrArchivo).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, int evento, string tercero)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblGestionDocumentos.Where(item => item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                    && item.StrTercero.Equals(tercero) && item.IntEvento == evento), loadOptions);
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
        /// Obtiene datos por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>datos</returns>
        public TblGestionDocumentos Consultar(int codigo)
        {

            var datos = (from item in context.TblGestionDocumentos
                         where item.IntId == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>datos</returns>
        public TblGestionDocumentos ConsultarPorIdSeguridad(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblGestionDocumentos
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

