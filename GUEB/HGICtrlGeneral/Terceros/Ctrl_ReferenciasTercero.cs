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
    public class Ctrl_ReferenciasTercero : BaseObject<TblReferenciasTercero>
    {

        #region Constructores 

        public Ctrl_ReferenciasTercero(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblReferenciasTercero
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciasTercero Insertar(TblReferenciasTercero objeto)
        {
            TblReferenciasTercero objeto_retorno = null;

            DateTime fechaInicial = objeto.DatFechaI;
            DateTime fechaFinal = objeto.DatFechaF.Value;

            objeto.DatFechaF = fechaFinal.Date;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                if (objeto.DatFechaI ==  DateTime.MinValue)
                {
                    objeto.DatFechaI = DateTime.Now.Date;
                }
                else
                {
                    objeto.DatFechaI = fechaInicial.Date;
                }

                if (objeto.IntRenovacion == null)
                {
                    objeto.IntRenovacion = false;
                }

                if (objeto.IntVinculado == null)
                {
                    objeto.IntVinculado = "0";
                }

                if (string.IsNullOrEmpty(objeto.StrCodLic))
                {
                    objeto.StrCodLic = "1";
                }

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
        /// Actualiza un registro existente en TblReferenciasTercero
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciasTercero Actualizar(TblReferenciasTercero objeto)
        {
            TblReferenciasTercero objeto_retorno = null;

            TblReferenciasTercero objeto_copia = null;


            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                objeto_copia = objeto_retorno;

                Eliminar(objeto_copia);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.StrReferencia = objeto.StrReferencia;
                objeto_retorno.StrTercero = objeto.StrTercero;
                if (objeto.DatFechaI == null)
                {
                    objeto_retorno.DatFechaI = DateTime.MinValue;
                }
                else
                {
                    objeto_retorno.DatFechaI = objeto.DatFechaI;
                }
                objeto_retorno.StrCodLic = objeto.StrCodLic;
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.DatFechaF = objeto.DatFechaF;
                objeto_retorno.IntDocumento = objeto.IntDocumento;
                objeto_retorno.StrComentario = objeto.StrComentario;
                objeto_retorno.StrEspecificaciones = objeto.StrEspecificaciones;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.IntMes = objeto.IntMes;
                objeto_retorno.IntPorcentaje = objeto.IntPorcentaje;
                if (objeto.IntRenovacion ==  null)
                {
                    objeto_retorno.IntRenovacion = false;
                }
                else
                {
                    objeto_retorno.IntRenovacion = objeto.IntRenovacion;
                }
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;
                objeto_retorno.StrVendedor = objeto.StrVendedor;

                if (objeto.IntVinculado == null)
                {
                    objeto_retorno.IntVinculado = "0";
                }
                else
                {
                    objeto_retorno.IntVinculado = objeto.IntVinculado;
                }

                if (objeto.IntValorContrato != 0)
                {
                    objeto_retorno.IntValorContrato = objeto.IntValorContrato;
                }
                else
                {
                    objeto_retorno.IntValorContrato = 0;
                }

                objeto_retorno.StrVendedorExterno = objeto.StrVendedorExterno;
                objeto_retorno.IntListaPrecio = objeto.IntListaPrecio;

                objeto_retorno = this.Add(objeto_retorno);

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
        /// Elimina un registro en TblReferenciasTercero
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciasTercero Eliminar(TblReferenciasTercero objeto)
        {
            TblReferenciasTercero objeto_retorno = null;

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
        public List<TblReferenciasTercero> Consultar()
        {
            var datos = (from item in context.TblReferenciasTercero
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos por tercero y empresa
        /// </summary>
        /// <returns>datos</returns>
        public List<TblReferenciasTercero> ConsultarPorTercero(string tercero, bool vigentes)
        {
            List<TblReferenciasTercero> datos;
            var fecha_actual = DateTime.Now.Date;
            var fecha_final = fecha_actual;

            if (vigentes)
            {
                datos = (from item in context.TblReferenciasTercero
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.StrTercero.Equals(tercero)
                         && item.DatFechaF >= fecha_final
                         select item).ToList();
            }
            else
            {
                datos = (from item in context.TblReferenciasTercero
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.StrTercero.Equals(tercero)
                         select item).ToList();
            }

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
                    resultado = DataSourceLoader.Load(context.TblReferenciasTercero, loadOptions);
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
        /// Obtiene lista de referencias.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="nit_empresa">Número de identificación de la empresa</param>
        /// <returns>Lista de referencias</returns>
        public LoadResult ObtenerHGI(DataSourceLoadOptions loadOptions, string nit_empresa)
        {
            LoadResult resultado = new LoadResult();
            context.Configuration.LazyLoadingEnabled = false;

            nit_empresa = "811021438";

            try
            {
                // Si el NIT de la Empresa es 811021438, carga referencias desde la tabla TblReferenciasTercero
                if (nit_empresa == "811021438")
                {
                    resultado = DataSourceLoader.Load(context.TblReferenciasTercero, loadOptions);
                }
                else
                {
                    throw new ApplicationException("NIT no corresponde a su empresa");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblReferenciasTercero Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblReferenciasTercero
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

