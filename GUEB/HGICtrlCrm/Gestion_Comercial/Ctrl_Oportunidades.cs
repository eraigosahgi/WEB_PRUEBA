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


namespace HGICtrlCrm
{
    public class Ctrl_Oportunidades : BaseObject<TblOportunidades>
    {

        #region Constructores 

        public Ctrl_Oportunidades(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblOportunidades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOportunidades Insertar(TblOportunidades objeto)
        {
            TblOportunidades objeto_retorno = null;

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
        /// Actualiza un registro existente en TblOportunidades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOportunidades Actualizar(TblOportunidades objeto)
        {
            TblOportunidades objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdOportunidad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IdOportunidad = objeto.IdOportunidad;
                objeto_retorno.Empresa = objeto_retorno.Empresa != null ? objeto_retorno.Empresa : autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.Nombre = objeto.Nombre;
                objeto_retorno.Direccion = objeto.Direccion;
                objeto_retorno.Telefono = objeto.Telefono;
                objeto_retorno.StrCelular = objeto.StrCelular;
                objeto_retorno.Email = objeto.Email;
                objeto_retorno.Contacto = objeto.Contacto;
                objeto_retorno.Cargo = objeto.Cargo;
                objeto_retorno.Emailcontacto = objeto.Emailcontacto;
                objeto_retorno.StrTercero = objeto.StrTercero;
                objeto_retorno.Usuario = objeto.Usuario;
                objeto_retorno.Interes = objeto.Interes;
                objeto_retorno.Fecha = objeto.Fecha;
                objeto_retorno.CierreEst = objeto.CierreEst;
                objeto_retorno.PrActual = objeto.PrActual;
                objeto_retorno.Satisfaccion = objeto.Satisfaccion;
                objeto_retorno.Fuente = objeto.Fuente;
                objeto_retorno.Vendedor = objeto.Vendedor;
                objeto_retorno.Parametro1 = objeto.Parametro1;
                objeto_retorno.Parametro2 = objeto.Parametro2;
                objeto_retorno.PrCompetidor = objeto.PrCompetidor;
                objeto_retorno.Presupuesto = objeto.Presupuesto;
                objeto_retorno.Estado = objeto.Estado;
                objeto_retorno.FechaCierre = objeto.FechaCierre;
                objeto_retorno.Resultado = objeto.Resultado;
                objeto_retorno.Causa = objeto.Causa;
                objeto_retorno.Observaciones = objeto.Observaciones;
                objeto_retorno.Contacto2 = objeto.Contacto2;
                objeto_retorno.TelContacto2 = objeto.TelContacto2;
                objeto_retorno.StrCrmParametro1 = objeto.StrCrmParametro1;
                objeto_retorno.StrCrmParametro2 = objeto.StrCrmParametro2;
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
        /// Elimina un registro en TblOportunidades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOportunidades Eliminar(TblOportunidades objeto)
        {
            TblOportunidades objeto_retorno = null;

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
        public List<TblOportunidades> Consultar()
        {
            var datos = (from item in context.TblOportunidades
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene todos los datos por usuario
        /// </summary>
        /// <returns>datos</returns>
        public List<TblOportunidades> ConsultarPorUsuario(string usuario)
        {
            var datos = (from item in context.TblOportunidades
                         where item.Usuario == usuario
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
                    resultado = DataSourceLoader.Load(context.TblOportunidades, loadOptions);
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
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult ObtenerGrid(DataSourceLoadOptions loadOptions, bool otros_usuarios)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (otros_usuarios)
                    {
                        resultado = DataSourceLoader.Load(context.TblOportunidades, loadOptions);
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblOportunidades.Where(item => item.Usuario.Equals(autenticacion.App_Usuario)), loadOptions);
                    }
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
        public TblOportunidades Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblOportunidades
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdOportunidad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

