using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HGICtrlGeneral
{
    public class Ctrl_Promocion : BaseObject<TblPromocion>
    {

        #region Constructores 

        public Ctrl_Promocion(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblPromocion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPromocion Insertar(TblPromocion objeto)
        {
            TblPromocion objeto_retorno = null;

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

        public void Insertar(List<TblPromocion> objeto)
        {
            try
            {
                var promocion = objeto[0];

                List<string> lineas = JsonConvert.DeserializeObject<List<string>>(promocion.StrLinea);
                List<string> grupos = JsonConvert.DeserializeObject<List<string>>(promocion.StrGrupo);
                List<string> productos = JsonConvert.DeserializeObject<List<string>>(promocion.StrProducto);
                List<string> terceros = JsonConvert.DeserializeObject<List<string>>(promocion.StrTercero);
                List<string> tipostercero = JsonConvert.DeserializeObject<List<string>>(promocion.IntTipoTercero);
                List<string> clases = JsonConvert.DeserializeObject<List<string>>(promocion.StrClase);
                List<string> tipos = JsonConvert.DeserializeObject<List<string>>(promocion.StrTipo);
                List<string> parametro1 = JsonConvert.DeserializeObject<List<string>>(promocion.StrPParametro1);
                List<string> bodegas = JsonConvert.DeserializeObject<List<string>>(promocion.StrBodega);

                var combinaciones = GenerarCombinaciones(lineas, grupos, productos, terceros, tipostercero, clases, tipos, parametro1, bodegas);

                foreach (var combo in combinaciones)
                {
                    var nuevaPromo = new TblPromocion
                    {
                        DatFechaI = promocion.DatFechaI,
                        DatFechaF = promocion.DatFechaF,
                        StrLinea = combo["StrLinea"],
                        StrGrupo = combo["StrGrupo"],
                        StrProducto = combo["StrProducto"],
                        IntPrecio = promocion.IntPrecio,
                        IntLista = promocion.IntLista,
                        IntDescuento = promocion.IntDescuento,
                        StrDescuento = promocion.StrDescuento,
                        StrTercero = combo["StrTercero"],
                        IntTipoTercero = combo["IntTipoTercero"],
                        StrClase = combo["StrClase"],
                        StrTipo = combo["StrTipo"],
                        StrPParametro1 = combo["StrPParametro1"],
                        StrBodega = combo["StrBodega"],
                        IntCantidad = promocion.IntCantidad,
                        IntValor = promocion.IntValor,
                        IntIdOferta = promocion.IntIdOferta,
                    };

                    this.Insertar(nuevaPromo);
                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        public static List<Dictionary<string, string>> GenerarCombinaciones(List<string> lineas, List<string> grupos, List<string> productos, List<string> terceros, List<string> tipostercero, List<string> clases, List<string> tipos, List<string> parametro1, List<string> bodegas)
        {
            var resultado = new List<Dictionary<string, string>>();

            var lineasFinal = lineas.Count > 0 ? lineas : new List<string> { "*" };
            var gruposFinal = grupos.Count > 0 ? grupos : new List<string> { "*" };
            var productosFinal = productos.Count > 0 ? productos : new List<string> { "*" };
            var tercerosFinal = terceros.Count > 0 ? terceros : new List<string> { "*" };
            var tiposterceroFinal = tipostercero.Count > 0 ? tipostercero : new List<string> { "*" };
            var clasesFinal = clases.Count > 0 ? clases : new List<string> { "*" };
            var tiposFinal = tipos.Count > 0 ? tipos : new List<string> { "*" };
            var parametro1Final = parametro1.Count > 0 ? parametro1 : new List<string> { "*" };
            var bodegasFinal = bodegas.Count > 0 ? bodegas : new List<string> { "*" };

            foreach (var linea in lineasFinal)
            {
                foreach (var grupo in gruposFinal)
                {
                    foreach (var producto in productosFinal)
                    {
                        foreach (var tercero in tercerosFinal)
                        {
                            foreach (var tipotercero in tiposterceroFinal)
                            {
                                foreach (var clase in clasesFinal)
                                {
                                    foreach (var tipo in tiposFinal)
                                    {
                                        foreach (var param1 in parametro1Final)
                                        {
                                            foreach (var bodega in bodegasFinal)
                                            {
                                                resultado.Add(new Dictionary<string, string>
                                        {
                                            { "StrLinea", linea },
                                            { "StrGrupo", grupo },
                                            { "StrProducto", producto },
                                            { "StrTercero", tercero },
                                            { "IntTipoTercero", tipotercero },
                                            { "StrClase", clase },
                                            { "StrTipo", tipo },
                                            { "StrPParametro1", param1 },
                                            { "StrBodega", bodega }
                                        });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return resultado;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblPromocion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPromocion Actualizar(TblPromocion objeto)
        {
            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            TblPromocion objeto_retorno;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.DatFechaI = objeto.DatFechaI;
                objeto_retorno.DatFechaF = objeto.DatFechaF;
                objeto_retorno.StrLinea = objeto.StrLinea;
                objeto_retorno.StrGrupo = objeto.StrGrupo;
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.IntPrecio = objeto.IntPrecio;
                objeto_retorno.IntLista = objeto.IntLista;
                objeto_retorno.IntDescuento = objeto.IntDescuento;
                objeto_retorno.StrDescuento = objeto.StrDescuento;
                objeto_retorno.StrTercero = objeto.StrTercero;
                objeto_retorno.IntTipoTercero = objeto.IntTipoTercero;
                objeto_retorno.StrClase = objeto.StrClase;
                objeto_retorno.StrTipo = objeto.StrTipo;
                objeto_retorno.StrPParametro1 = objeto.StrPParametro1;
                objeto_retorno.StrBodega = objeto.StrBodega;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                string sql_script = $@"
                UPDATE TblPromocion SET
                    DatFechaI = '{objeto_retorno.DatFechaI.ToString("yyyy-MM-dd HH:mm:ss")}',
                    DatFechaF = '{objeto_retorno.DatFechaF.ToString("yyyy-MM-dd HH:mm:ss")}',
                    StrLinea = '{objeto_retorno.StrLinea}',
                    StrGrupo = '{objeto_retorno.StrGrupo}',
                    StrProducto = '{objeto_retorno.StrProducto}',
                    IntPrecio = {(objeto_retorno.IntPrecio ?? 0)},
                    IntLista = {(objeto_retorno.IntLista ?? 0)},
                    IntDescuento = {(objeto_retorno.IntDescuento.HasValue ? objeto_retorno.IntDescuento.Value.ToString(CultureInfo.InvariantCulture) : "null")},
                    StrDescuento = '{objeto_retorno.StrDescuento}',
                    StrTercero = '{objeto_retorno.StrTercero}',
                    IntTipoTercero = '{objeto_retorno.IntTipoTercero}',
                    StrClase = '{objeto_retorno.StrClase}',
                    StrTipo = '{objeto_retorno.StrTipo}',
                    StrPParametro1 = '{objeto_retorno.StrPParametro1}',
                    StrBodega = '{objeto_retorno.StrBodega}',
                    IntCantidad = {objeto_retorno.IntCantidad.ToString(CultureInfo.InvariantCulture)},
                    IntValor = {objeto_retorno.IntValor.ToString(CultureInfo.InvariantCulture)}
                WHERE IdSeguridad = '{objeto_retorno.IdSeguridad}'";

                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(sql_script, 1, conexion_sql);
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
        /// Elimina un registro en TblPromocion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPromocion Eliminar(TblPromocion objeto)
        {
            TblPromocion objeto_retorno = null;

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

        public void EliminarAll(int id_oferta)
        {
            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                string Strsql = "ALTER TABLE TblPromocion DISABLE TRIGGER ALL;";
                Strsql += "DELETE FROM TblPromocion WHERE IntIdOferta = " + id_oferta;
                Strsql += "ALTER TABLE TblPromocion ENABLE TRIGGER ALL;";

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblPromocion> Consultar()
        {
            var datos = (from item in context.TblPromocion
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Retorna la lista de Ofertas en listas para la nueva vista del erp web
        /// </summary>
        /// <param name="id_oferta"></param>
        /// <returns></returns>
        public object ConsultarDetalle(int id_oferta)
        {

            var promociones = context.TblPromocion
            .Where(p => p.IntIdOferta == id_oferta)
            .GroupBy(p => p.IntIdOferta)
            .Select(g => new
            {
                IntIdOferta = g.Key,
                StrBodega = g.Select(x => x.StrBodega.ToString()).Distinct(),
                StrTercero = g.Select(x => x.StrTercero).Distinct(),
                StrLinea = g.Select(x => x.StrLinea.ToString()).Distinct(),
                StrGrupo = g.Select(x => x.StrGrupo.ToString()).Distinct(),

                StrProducto = g.Select(x => x.StrProducto.ToString()).Distinct(),
                StrClase = g.Select(x => x.StrClase.ToString()).Distinct(),
                StrTipo = g.Select(x => x.StrTipo.ToString()).Distinct(),
                StrPParametro1 = g.Select(x => x.StrPParametro1.ToString()).Distinct(),
                IntTipoTercero = g.Select(x => x.IntTipoTercero.ToString()).Distinct()
            })
            .FirstOrDefault();

            var resultado = new
            {
                StrTercero = promociones.StrTercero.All(x => x == "*") ? new List<string>() : promociones.StrTercero.Where(x => x != "*").ToList(),
                StrBodega = promociones.StrBodega.All(x => x == "*") ? new List<string>() : promociones.StrBodega.Where(x => x != "*").ToList(),
                StrLinea = promociones.StrLinea.All(x => x == "*") ? new List<string>() : promociones.StrLinea.Where(x => x != "*").ToList(),
                StrGrupo = promociones.StrGrupo.All(x => x == "*") ? new List<string>() : promociones.StrGrupo.Where(x => x != "*").ToList(),
                StrProducto = promociones.StrProducto.All(x => x == "*") ? new List<string>() : promociones.StrProducto.Where(x => x != "*").ToList(),
                StrClase = promociones.StrClase.All(x => x == "*") ? new List<string>() : promociones.StrClase.Where(x => x != "*").ToList(),
                StrTipo = promociones.StrTipo.All(x => x == "*") ? new List<string>() : promociones.StrTipo.Where(x => x != "*").ToList(),
                StrPParametro1 = promociones.StrPParametro1.All(x => x == "*") ? new List<string>() : promociones.StrPParametro1.Where(x => x != "*").ToList(),
                IntTipoTercero = promociones.IntTipoTercero.All(x => x == "*") ? new List<string>() : promociones.IntTipoTercero.Where(x => x != "*").ToList()
            };

            return resultado;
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
                    resultado = DataSourceLoader.Load(context.TblPromocion, loadOptions);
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
        public TblPromocion Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontro el codigo.");

            var datos = (from item in context.TblPromocion
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

