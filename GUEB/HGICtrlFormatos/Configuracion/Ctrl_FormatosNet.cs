using DevExpress.XtraReports.UI;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlContable.Movimientos;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIData.Objetos;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
    public class Ctrl_FormatosNet : BaseObject<TblFormatosNet>
    {
        #region Constructores 
        public Ctrl_FormatosNet(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion


        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFormatosNet Insertar(TblFormatosNet objeto)
        {
            TblFormatosNet objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (!string.IsNullOrWhiteSpace(objeto.StrMarcaAgua))
                {
                    try
                    {
                        byte[] data = Convert.FromBase64String(objeto.StrMarcaAgua);
                        objeto.ByteFormatoWeb = data;
                        objeto.StrMarcaAgua = string.Empty;
                    }
                    catch (Exception)
                    {
                    }
                }

                objeto = Completar(objeto);

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        public TblFormatosNet Completar(TblFormatosNet objeto)
        {
            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.ByteFormato = null;
                objeto.ByteFormato1 = null;
                objeto.ByteFormato2 = null;
                objeto.ByteFormatoWeb = null;
                objeto.IntDestino = 0;
                //objeto.BitImprimeCartera = false;
                objeto.BitSeparaDoc = false;
                objeto.BitDetalleGrupo = false;
                objeto.IntNroRegistros = 0;
                //objeto.IntTipoCartera = 0;
                objeto.IntActualizaValores = 0;
                objeto.IntStickers = 0;
                objeto.IntImprimeImagenes = 0;
                objeto.IntAnexoSoloTr = 1;
                objeto.IntAgrupa = 0;
                objeto.IntAgrupaDetalle = 0;
                //objeto.StrMarcaAgua = null;
                objeto.IdSeguridad = Guid.NewGuid();

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        #endregion


        #region Actualizar

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblFormatosNet Actualizar(TblFormatosNet objeto)
        {
            TblFormatosNet objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrNombre = objeto.StrNombre;
                objeto_retorno.IntTipo = objeto.IntTipo;
                objeto_retorno.BitImprimeCartera = objeto.BitImprimeCartera;
                objeto_retorno.IntTipoCartera = objeto.IntTipoCartera;

                if (!string.IsNullOrWhiteSpace(objeto.StrMarcaAgua))
                {
                    try
                    {
                        byte[] data = Convert.FromBase64String(objeto.StrMarcaAgua);
                        objeto_retorno.ByteFormatoWeb = data;
                    }
                    catch (Exception)
                    {
                    }
                }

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
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFormatosNet Eliminar(Guid IdSeguridad)
        {
            TblFormatosNet objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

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

        #endregion


        #region Consultar
        /// <summary>
        /// Obtiene la lista de formatos.
        /// </summary>
        /// <returns></returns>
        public List<TblFormatosNet> Consultar()
        {
            try
            {
                var datos = (from item in context.TblFormatosNet
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de los Formatos.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblFormatosNet, loadOptions);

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
        /// Obtiene la lista de los Formatos por un tipo en especifico.
        /// </summary>
        /// <returns></returns>
        public LoadResult ObtenerTipo(DataSourceLoadOptions loadOptions, int tipo)
        {
            try
            {
                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray customFilterTipo = new JArray(new object[] { "IntTipo", "=", tipo });
                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }

                combinedFilter.Add(customFilterTipo);
                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblFormatosNet, loadOptions);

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
        /// Obtiene los datos del formato por código.
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns></returns>
        public TblFormatosNet Consultar(int codigo)
        {
            try
            {
                if (codigo == null)
                    throw new ApplicationException("No se encontró el código.");

                var datos = (from item in context.TblFormatosNet
                             where item.IntIdFormato == codigo
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene el formato de base de datos por id de seguridad.
        /// </summary>
        /// <param name="idSeguridad"></param>
        /// <returns></returns>
        public TblFormatosNet Consultar(Guid IdSeguridad)
        {
            try
            {
                if (IdSeguridad == null || IdSeguridad == Guid.Empty)
                    throw new ApplicationException("No se encontró el id.");

                var datos = (from item in context.TblFormatosNet
                             where item.IdSeguridad == IdSeguridad
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// Obtiene los formatos por código y tipo
        /// </summary>
        /// <param name="codigo"></param>
        /// <param name="tipo"></param>
        /// <returns></returns>
        public List<TblFormatosNet> Consultar(string codigo, string tipo)
        {
            try
            {
                if (codigo == null)
                    throw new ApplicationException("No se encontró el código.");

                if (string.IsNullOrWhiteSpace(tipo))
                    tipo = "*";

                int codigo_formato = 0;
                int.TryParse(codigo, out codigo_formato);

                List<string> lista_tipos = Cl_Coleccion.ConvertirLista(tipo, ',');

                var datos = (from item in context.TblFormatosNet
                             where (item.IntIdFormato == codigo_formato || codigo.Equals("*"))
                              && (lista_tipos.Contains(item.IntTipo.ToString()) || tipo.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de los Formatos por código y tipo.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="codigo"></param>
        /// <param name="tipo"></param>
        /// <returns></returns>
        public LoadResult Consultar(DataSourceLoadOptions loadOptions, string codigo, string tipo)
        {
            try
            {
                // Agregar filtro
                var internalFilter = new JArray(loadOptions.Filter);
                //JArray customFilter = new JArray(new object[] { "IntIdFormato", "=", codigo });
                JArray customFilter = new JArray(new object[] { "IntTipo", "=", tipo });

                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }

                combinedFilter.Add(customFilter);
                //combinedFilter.Add(customFilterTipo);
                loadOptions.Filter = combinedFilter;

                //loadOptions.Select = new[] { "IntIdFormato" };

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblFormatosNet, loadOptions);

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
        #endregion

        #region FormatoCompleto

        /// <summary>
        /// Construye el reporte completo (Diseño y Datos)
        /// </summary>
        /// <param name="IdSeguridad"></param>
        /// <param name="TipoDocumento"></param>
        /// <returns></returns>
        public XtraReport ObtenerFormato(Guid IdSeguridad, int TipoDocumento, string codigo_transaccion, int numero_documento, DataTable lista_productos = null)
        {
            XtraReport report = new XtraReport();
            try
            {
                TipoFormato tipo_doc = TipoFormato.Comprobante;
                try
                {
                    tipo_doc = Cl_Enumeracion.GetEnumObjectByValue<TipoFormato>(Convert.ToInt32(TipoDocumento));

                }
                catch (Exception)
                {
                }

                dynamic data = null;

                switch (tipo_doc)
                {
                    case TipoFormato.Pagos:
                    case TipoFormato.Documentos:
                        Ctrl_Administrativo ctrl_administrativo = new Ctrl_Administrativo(autenticacion);
                        report = ctrl_administrativo.Formato(tipo_doc, codigo_transaccion, numero_documento);

                        //Se incrementa la cantidad de impresion para bloquear el documento si no tiene permiso de gestion
                        try
                        {
                            if (tipo_doc == TipoFormato.Documentos)
                            {
                                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _doc = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
                                TblDocumentos documento = _doc.ConsultarPorCodigo(IdSeguridad);
                                documento.Impresiones += 1;
                                _doc.Actualizar(documento);
                            }
                            else
                            {
                                HGICtrlAdministrativo.Movimientos.Ctrl_DocPagos _doc = new HGICtrlAdministrativo.Movimientos.Ctrl_DocPagos(autenticacion);
                                TblDocPagos docpago = _doc.ConsultarPorCodigo(IdSeguridad);
                                docpago.Impresiones += 1;
                                _doc.Actualizar(docpago);

                            }

                        }
                        catch (Exception)
                        {
                        }

                        return report;

                    case TipoFormato.Causaciones:
                        Ctrl_Administrativo ctrl_administrativo_causacion = new Ctrl_Administrativo(autenticacion);
                        report = ctrl_administrativo_causacion.Formato(tipo_doc, codigo_transaccion, numero_documento);

                        //Se incrementa la cantidad de impresion para bloquear el documento si no tiene permiso de gestion
                        try
                        {
                            HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _doc = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
                            TblDocumentos documento = _doc.ConsultarPorCodigo(IdSeguridad);
                            documento.Impresiones += 1;
                            //_doc.Actualizar(documento);
                        }
                        catch (Exception)
                        {
                        }

                        return report;
                    case TipoFormato.Comprobante:

                        Ctrl_Contable ctrl_contable = new Ctrl_Contable(autenticacion);
                        report = ctrl_contable.Formato(tipo_doc);

                        Ctrl_ConDocumentos ctrl = new Ctrl_ConDocumentos(autenticacion);
                        data = ctrl.ConvertirFormato(IdSeguridad);

                        //Se incrementa la cantidad de impresion para bloquear el documento si no tiene permiso de gestion
                        try
                        {
                            TblConDocumentos datos_doc = ctrl.ConsultarPorCodigo(IdSeguridad);
                            datos_doc.Impresiones += 1;
                            ctrl.Actualizar(datos_doc);
                        }
                        catch (Exception)
                        {
                        }

                        break;
                    case TipoFormato.Planilla:
                        break;
                    case TipoFormato.Productos:
                        Ctrl_Administrativo ctrl_administrativ = new Ctrl_Administrativo(autenticacion);
                        report = ctrl_administrativ.FormatoProductos(Convert.ToInt32(codigo_transaccion), lista_productos);

                        return report;
                    /*case TipoFormato.Caso:
						break;					
					case TipoFormato.Terceros:
						break;
					case TipoFormato.Asamblea:
						break;
					case TipoFormato.Cesantias:
						break;
					case TipoFormato.LiquidacionDef:
						break;
					case TipoFormato.Recaudos:
						break;
					case TipoFormato.Prima:
						break;
					case TipoFormato.CesantiasAnt:
						break;
					case TipoFormato.ListaChequeo:
						break;
					case TipoFormato.CertificadoLaboral:
						break;
					case TipoFormato.SaldoContable:
						break;
					case TipoFormato.PagosConAnexo:
						break;
					case TipoFormato.Ven_Contratos:
						break;*/
                    default:
                        break;
                }

                if (data != null)
                    report.DataSource = data;

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
            return report;
        }

        #endregion

        #region Formato

        public string ObtenerFormatoXml(Guid IdSeguridad)
        {
            try
            {
                TblFormatosNet formato = Consultar(IdSeguridad);

                if (formato == null)
                    throw new ApplicationException("Formato no encontrado.");

                if (formato.ByteFormatoWeb == null)
                    throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", formato.IntIdFormato));

                string formato_xml = string.Empty;
                using (var memoryStream = new MemoryStream(formato.ByteFormatoWeb))
                using (var reader = new StreamReader(memoryStream))
                {
                    formato_xml = reader.ReadToEnd();
                }

                return formato_xml;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }


        #endregion

    }
}
