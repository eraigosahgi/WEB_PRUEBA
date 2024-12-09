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
    public class Ctrl_Extracto : BaseObject<TblExtracto>
    {

        #region Constructores 

        public Ctrl_Extracto(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtracto Insertar(TblExtracto objeto)
        {
            TblExtracto objeto_retorno = null;

            objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            objeto.IntAno = autenticacion.App_Parametros.UsuarioAnyo;
            objeto.IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;

            if (objeto.StrConcepto == null)
            {
                objeto.StrConcepto = "0";
            }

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
        /// Actualiza un registro existente en TblExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtracto Actualizar(TblExtracto objeto)
        {
            TblExtracto objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrDocumento = objeto.StrDocumento;
                objeto_retorno.StrConcepto = objeto.StrConcepto;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.DatFecha = objeto.DatFecha;
                objeto_retorno.StrDetalle = objeto.StrDetalle;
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
        /// Elimina un registro en TblExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtracto Eliminar(TblExtracto objeto)
        {
            TblExtracto objeto_retorno = null;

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
        public List<TblExtracto> Consultar()
        {
            var datos = (from item in context.TblExtracto
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene todos los datos por banco, empresa y periodo
        /// </summary>
        /// <returns>datos</returns>
        public List<TblExtracto> ConsultarPorBanco(string banco)
        {
            var datos = (from item in context.TblExtracto
                         where item.IntEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                         && item.StrBanco.Equals(banco)
                         && item.IntAno == autenticacion.App_Parametros.UsuarioAnyo
                         && item.IntPeriodo == autenticacion.App_Parametros.UsuarioPeriodo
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
                    resultado = DataSourceLoader.Load(context.TblExtracto, loadOptions);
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
        public TblExtracto Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblExtracto
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

