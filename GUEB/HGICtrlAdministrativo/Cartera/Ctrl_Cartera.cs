using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Cartera
{
    public class Ctrl_Cartera : BaseObject<TmpSp_Cartera>
    {
        #region Constructores		

        public Ctrl_Cartera(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// Obtiene los documentos de la cartera
        /// </summary>
        /// <param name="anyo">anyo</param>
        /// <param name="periodo">periodo</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="cuenta_por_cobrar">cuenta_por_cobrar</param>
        /// <param name="cuenta_por_pagar">cuenta_por_pagar</param>
        /// <param name="documento">documento</param>
        /// <param name="transaccion">transaccion</param>
        /// <param name="modo_cartera">modo_cartera</param>
        /// <returns>Documentos de la cartera</returns>

        public List<HGIData.HGIServiciosWeb.Cartera> ObtenerDocumentosCartera(string anyo, string periodo, string codigo_empresa, string codigo_tercero, short cuenta_por_cobrar, short cuenta_por_pagar, string documento, string transaccion, short modo_cartera = 0)
        {
            try
            {
                DateTime fecha_actual = Cl_Fecha.GetFecha().Date;
                short anyo_query = 0;
                short.TryParse(anyo, out anyo_query);

                short periodo_query = 0;
                short.TryParse(periodo, out periodo_query);

                short empresa_query = 0;
                short.TryParse(codigo_empresa, out empresa_query);

                //Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);

                int numero_doc = 0;
                int.TryParse(documento, out numero_doc);

                Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);

                //Obtiene los datos de la empresa
                TblEmpresas datos_empresa = clase_empresa.ConsultarEmpresa();


                List<HGIData.HGIServiciosWeb.Cartera> _reporte = (from cartera in context.Sp_Cartera(periodo, anyo, codigo_empresa, codigo_tercero, null, null, null, null, cuenta_por_cobrar.ToString(), cuenta_por_pagar.ToString(), modo_cartera, numero_doc, transaccion, null, null, null)
                                                                  select new HGIData.HGIServiciosWeb.Cartera
                                                                  {
                                                                      Anyo = cartera.IntAno,
                                                                      Cuota = cartera.IntCuota,
                                                                      Documento = cartera.IntDocumento,
                                                                      CodigoTercero = cartera.StrTercero,
                                                                      Edad = ObtenerEdadCartera(datos_empresa, cartera.IntEdadDoc.Value, cartera.IntEdadDocDoc.Value),
                                                                      CodigoEmpresa = cartera.IntEmpresa,
                                                                      Fecha = (cartera.DatFecha.HasValue) ? cartera.DatFecha.Value : new DateTime(1900, 1, 1),
                                                                      FechaVencimiento = (cartera.DatVencimiento.HasValue) ? cartera.DatVencimiento.Value : new DateTime(1900, 1, 1),
                                                                      Grupo = cartera.StrGrupo,
                                                                      Intereses = cartera.IntIntereses.HasValue ? cartera.IntIntereses.Value : 0,
                                                                      Periodo = cartera.IntPeriodo,
                                                                      SaldoFinal = cartera.IntSaldoF.HasValue ? cartera.IntSaldoF.Value : 0,
                                                                      SaldoInicial = cartera.IntSaldoI.HasValue ? cartera.IntSaldoI.Value : 0,
                                                                      TipoCartera = cartera.StrTipoCartera,
                                                                      Transaccion = cartera.IntTransaccion,
                                                                      ValorDocumento = cartera.IntVrDocumento.HasValue ? cartera.IntVrDocumento.Value : 0,
                                                                      ValorGeneradoPeriodo = cartera.IntIngresos.HasValue ? cartera.IntIngresos.Value : 0,
                                                                      ValorPagadoPeriodo = cartera.IntPagos.HasValue ? cartera.IntPagos.Value : 0,
                                                                      CodigoLocal = cartera.StrLocal,
                                                                      DescripcionLocal = cartera.StrDescripcionLocal,
                                                                      CodigoVendedor = cartera.StrIdVendedor,
                                                                      DocumentoReferencia = cartera.IntDocRef,
                                                                  }).ToList();
                return _reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// /// Retorna la edad según la parametrización del campo
		/// BitEdadXFDoc en los parametros generales de la empresa
        /// </summary>
        /// <param name="datos_empresa">datos_empresa</param>
        /// <param name="edad_doc">edad_doc</param>
        /// <param name="edad_doc_doc">edad_doc_doc</param>
        /// <returns></returns>
        public int ObtenerEdadCartera(TblEmpresas datos_empresa, int edad_doc, int edad_doc_doc)
        {
            try
            {
                //Valida el parametro BitEdadXFDoc
                //false: retorna edad_doc (calcula la edad sobre la fecha de vencimiento del documento).
                //true: retorna edad_doc_doc (calcula la edad sobre la fecha de generación del documento).
                if (!datos_empresa.BitEdadXFDoc.Value)
                    return edad_doc;
                else
                    return edad_doc_doc;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el informe de cartera
        /// </summary>
        /// <param name="anyo">anyo</param>
        /// <param name="periodo">periodo</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="tipo_cartera">tipo_cartera</param>
        /// <param name="grupo">grupo</param>
        /// <param name="cuenta_por_cobrar">cuenta_por_cobrar</param>
        /// <param name="cuenta_por_pagar">cuenta_por_pagar</param>
        /// <param name="codigo_clase">codigo_clase</param>
        /// <param name="modo_cartera">modo_cartera</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <returns>Informe de cartera</returns>
        public List<HGIData.HGIServiciosWeb.Cartera> ConsultarLista(string anyo, string periodo, string codigo_empresa, string codigo_tercero, string codigo_local, string tipo_cartera, string grupo, short cuenta_por_cobrar, short cuenta_por_pagar, string codigo_clase = "*", short modo_cartera = 0, string codigo_vendedor = "*")
        {
            try
            {
                DateTime fecha_actual = Cl_Fecha.GetFecha().Date;

                short anyo_query = 0;
                short.TryParse(anyo, out anyo_query);

                short periodo_query = 0;
                short.TryParse(periodo, out periodo_query);

                short empresa_query = 0;
                short.TryParse(codigo_empresa, out empresa_query);

                Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = clase_empresa.ConsultarEmpresa();

                List<HGIData.HGIServiciosWeb.Cartera> _reporte = (from cartera in context.Sp_Cartera(periodo, anyo, codigo_empresa, codigo_tercero, codigo_local, tipo_cartera, grupo, codigo_clase, cuenta_por_cobrar.ToString(), cuenta_por_pagar.ToString(), modo_cartera, -1, null, codigo_vendedor, null, null)
                                                                  select new HGIData.HGIServiciosWeb.Cartera
                                                                  {
                                                                      Anyo = cartera.IntAno,
                                                                      Cuota = cartera.IntCuota,
                                                                      Documento = cartera.IntDocumento,
                                                                      CodigoTercero = cartera.StrTercero,
                                                                      Edad = ObtenerEdadCartera(datos_empresa, cartera.IntEdadDoc.Value, cartera.IntEdadDocDoc.Value),
                                                                      CodigoEmpresa = cartera.IntEmpresa,
                                                                      Fecha = (cartera.DatFecha.HasValue) ? cartera.DatFecha.Value : new DateTime(1900, 1, 1),
                                                                      FechaVencimiento = (cartera.DatVencimiento.HasValue) ? cartera.DatVencimiento.Value : new DateTime(1900, 1, 1),
                                                                      Grupo = cartera.StrGrupo,
                                                                      Intereses = cartera.IntIntereses.HasValue ? cartera.IntIntereses.Value : 0,
                                                                      Periodo = cartera.IntPeriodo,
                                                                      SaldoFinal = cartera.IntSaldoF.HasValue ? cartera.IntSaldoF.Value : 0,
                                                                      SaldoInicial = cartera.IntSaldoI.HasValue ? cartera.IntSaldoI.Value : 0,
                                                                      TipoCartera = cartera.StrTipoCartera,
                                                                      Transaccion = cartera.IntTransaccion,
                                                                      ValorDocumento = cartera.IntVrDocumento.HasValue ? cartera.IntVrDocumento.Value : 0,
                                                                      ValorGeneradoPeriodo = cartera.IntIngresos.HasValue ? cartera.IntIngresos.Value : 0,
                                                                      ValorPagadoPeriodo = cartera.IntPagos.HasValue ? cartera.IntPagos.Value : 0,
                                                                      CodigoLocal = cartera.StrLocal,
                                                                      DescripcionLocal = cartera.StrDescripcionLocal,
                                                                      DocumentoReferencia = cartera.IntDocRef,
                                                                      CodigoClase = (modo_cartera == 1) ? codigo_clase : cartera.StrClase,
                                                                      CodigoVendedor = cartera.StrIdVendedor
                                                                  }).ToList();
                return _reporte;


            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el informe de cartera Detallada
        /// </summary>
        /// <param name="anyo">anyo</param>
        /// <param name="periodo">periodo</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="tipo_cartera">tipo_cartera</param>
        /// <param name="grupo">grupo</param>
        /// <param name="cuenta_por_cobrar">cuenta_por_cobrar</param>
        /// <param name="cuenta_por_pagar">cuenta_por_pagar</param>
        /// <param name="codigo_clase">codigo_clase</param>
        /// <param name="modo_cartera">modo_cartera</param>
        /// <param name="doc_vendedor">doc_vendedor</param>
        /// <param name="id_app">id_app</param>
        /// <returns>Informe de cartera Detallada</returns>
        public List<CarteraDetallada> ObtenerDetallada(string anyo, string periodo, string codigo_empresa, string codigo_tercero, string codigo_local, string codigo_vendedor, string tipo_cartera, string grupo, short cuenta_por_cobrar, short cuenta_por_pagar, string codigo_clase = "*", short modo_cartera = 0, bool doc_vendedor = false, int id_app = 0)
        {
            try
            {
                Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);
                Ctrl_Zonas _zona = new Ctrl_Zonas(autenticacion);
                Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
                List<Vendedor> vendedores = new List<Vendedor>();
                Vendedor obj_vendedor = new Vendedor();
                Zona _zonas = new Zona();
                HGIData.HGIServiciosWeb.Cartera _cartera = new HGIData.HGIServiciosWeb.Cartera();

                char separador = ',';

                int i = 0;
                List<CarteraDetallada> _reporte = new List<CarteraDetallada>();
                List<string> codigo_vendedores = new List<string>();

                bool vendedor_unico = false, cartera_completa = false;

                if (!codigo_vendedor.Equals("*"))
                {
                    vendedor_unico = true;
                    codigo_vendedores = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);
                }
                else
                    codigo_vendedores.Add(codigo_vendedor);

                List<HGIData.HGIServiciosWeb.Cartera> cartera_consulta = new List<HGIData.HGIServiciosWeb.Cartera>();

                if (vendedor_unico)
                {
                    if (codigo_vendedores.Count == 1)
                    {
                        //Obtiene el vendedor
                        //Vendedor datos_vendedor = _vendedor.ObtenerVendedor(codigo_vendedor);

                        TblVendedores datos_vendedor = _vendedor.Consultar(codigo_vendedor);

                        if (datos_vendedor != null)
                        {
                            //Valida Dato1 del vendedor.
                            //Si es igual a asterisco (*) -> Obtiene la cartera de todos los vendedores
                            //Si es diferente de asterisco (*) -> Obtiene la cartera asociada al vendedor.

                            if (string.IsNullOrWhiteSpace(datos_vendedor.StrVendDato1))
                                datos_vendedor.StrVendDato1 = "0";

                            if (!datos_vendedor.StrVendDato1.Equals("*"))
                            {
                                cartera_consulta = ConsultarLista(anyo, periodo, codigo_empresa, codigo_tercero, codigo_local, tipo_cartera, grupo, cuenta_por_cobrar, cuenta_por_pagar, codigo_clase, modo_cartera, codigo_vendedor);
                            }
                            else
                                cartera_completa = true;
                        }
                        else
                            cartera_completa = true;
                    }
                    else
                    {
                        cartera_consulta = ConsultarLista(anyo, periodo, codigo_empresa, codigo_tercero, codigo_local, tipo_cartera, grupo, cuenta_por_cobrar, cuenta_por_pagar, codigo_clase, modo_cartera, codigo_vendedor);
                    }
                }
                else
                    cartera_completa = true;

                if (cartera_completa)
                    //Obtiene la cartera sin importar la información del vendedor.
                    cartera_consulta = ConsultarLista(anyo, periodo, codigo_empresa, codigo_tercero, codigo_local, tipo_cartera, grupo, cuenta_por_cobrar, cuenta_por_pagar, codigo_clase, modo_cartera);

                //Valida que la cartera contenga información.
                if (cartera_consulta.Any())
                {

                    if (id_app == 10)
                    {
                        //Recorre la cartera, obtiene el tercero y la zona para construir el objeto detallado. 
                        foreach (HGIData.HGIServiciosWeb.Cartera item in cartera_consulta)
                        {
                            i += 1;
                            ///Crea la cartera detallada
                            CarteraDetallada cartera_detallada = new CarteraDetallada(item, null, null, null);
                            cartera_detallada.Posicion = i;

                            _reporte.Add(cartera_detallada);
                        }
                    }
                    else
                    {

                        foreach (var item in codigo_vendedores)
                        {
                            if (item.Equals("*"))
                                vendedores = (from objeto in _vendedor.ConsultarCodigo(item) select obj_vendedor.Convertir(objeto)).ToList();
                            else
                                vendedores.Add(_vendedor.ObtenerVendedor(item));
                        }

                        //Recorre la cartera, obtiene el tercero y la zona para construir el objeto detallado. 
                        foreach (HGIData.HGIServiciosWeb.Cartera item in cartera_consulta)
                        {
                            //Selecciona el vendedor de la lista de vendedores.
                            Vendedor vendedor_item = vendedores.Where(x => x.Codigo.Equals(item.CodigoVendedor)).FirstOrDefault();
                            TblTerceros tercero_item = new TblTerceros();
                            tercero_item = _tercero.ObtenerCodigoTercero(item.CodigoTercero, "*", "*", "*", "*", "*").FirstOrDefault();

                            if (tercero_item != null)
                            {
                                //Convierte el objeto de tipo TblTerceros a Objeto de Servicio.
                                Tercero tercero = _tercero.ConvertirWS(tercero_item, false, "*", "*", "*", null);

                                // obtener la zona del tercero
                                Zona zona = _zonas.Convertir(_zona.ConsultarPorCiudad(tercero.CodigoCiudad));
                                i += 1;
                                ///Crea la cartera detallada
                                CarteraDetallada cartera_detallada = new CarteraDetallada(item, tercero, zona, vendedor_item);
                                cartera_detallada.Posicion = i;

                                _reporte.Add(cartera_detallada);
                            }
                        }
                    }
                }

                return _reporte.ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos de pagos recaudados
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="tipo_pago">tipo_pago</param>
        /// <returns>Documentos de pagos recaudados</returns>
        public List<Recaudo> ObtenerRecaudo(string codigo_empresa, string codigo_tercero, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago)
        {
            try
            {
                DateTime fecha_actual = Cl_Fecha.GetFecha().Date;
                short empresa_query = 0;
                short.TryParse(codigo_empresa, out empresa_query);

                List<Recaudo> _reporte = (from detallePago in context.TblDetallePagos
                                          join documentoPago in context.TblDocPagos on new { detallePago.IntTipoRecibo, detallePago.IntRecibo, detallePago.IntEmpresa } equals new { documentoPago.IntTipoRecibo, documentoPago.IntRecibo, documentoPago.IntEmpresa }
                                          join documento in context.TblDocumentos on new { detallePago.IntTransaccion, detallePago.IntDocumento } equals new { documento.IntTransaccion, documento.IntDocumento }
                                          join tercero in context.TblTerceros on documento.StrTercero equals tercero.StrIdTercero
                                          join vendedor in context.TblVendedores on documento.StrDVendedor equals vendedor.StrIdVendedor
                                          join transaccion in context.TblTransacciones on detallePago.IntTipoRecibo equals transaccion.IntIdTransaccion
                                          join local in context.TblLocales on documento.StrLocal equals local.StrIdLocal
                                          join concepto in context.TblConceptosPago on detallePago.StrConcepto equals concepto.StrIdConceptoPago
                                          join clase in context.TblClases on documento.StrClase equals clase.StrIdClase
                                          where (detallePago.IntEmpresa == empresa_query || codigo_empresa.Equals("*"))
                                          && (detallePago.IntEmpresa == transaccion.IntEmpresa)
                                          && (detallePago.StrTercero.Equals(tercero.StrIdTercero))
                                          && (documentoPago.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                          && (documentoPago.DatFecha >= fecha_inicial && documentoPago.DatFecha <= fecha_final)
                                          && (transaccion.IntTipoPago == tipo_pago)
                                          orderby documento.IntDocumento
                                          select new { detallePago, documentoPago, documento, tercero, vendedor, transaccion, local, concepto, clase }).AsEnumerable().Select(registro => new Recaudo
                                          {
                                              CodigoEmpresa = registro.documentoPago.IntEmpresa,
                                              Anyo = registro.documentoPago.IntAno,
                                              Periodo = registro.documentoPago.IntPeriodo,
                                              TransaccionDocumento = registro.documento.IntTransaccion,
                                              NumeroDocumento = registro.documento.IntDocumento,
                                              CodigoTercero = registro.tercero.StrIdTercero,
                                              CodigoLocal = registro.documento.StrLocal,
                                              Cuota = registro.detallePago.IntCuota.ToString(),
                                              Fecha = registro.documento.DatFecha,
                                              FechaVencimiento = registro.documento.DatVencimiento,
                                              Edad = CalcularEdadCartera(registro.documentoPago.DatFecha, registro.documento.DatVencimiento, registro.documento.DatFecha),
                                              ValorDetallePago = registro.detallePago.IntPago,
                                              InteresDocumento = registro.documento.IntIntereses,
                                              NombreTercero = registro.tercero.StrNombre,
                                              CodigoVendedor = registro.vendedor.StrIdVendedor,
                                              Vendedor = registro.vendedor.StrNombre,
                                              FechaPago = registro.documentoPago.DatFecha,
                                              TransaccionPago = registro.detallePago.IntTipoRecibo,
                                              NumeroPago = registro.detallePago.IntRecibo,
                                              Detalle = registro.detallePago.StrDetalle,
                                              DescripcionLocal = registro.local.StrDescripcion,
                                              Concepto = registro.detallePago.StrConcepto,
                                              DescripcionConcepto = registro.concepto.StrDescripcion,
                                              CodigoClase = registro.documento.StrClase,
                                              DescripcionClase = registro.clase.StrDescripcion
                                          }).ToList();

                return _reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los saldos de cartera por clase del documento
        /// </summary>
        /// <param name="anyo">anyo</param>
        /// <param name="periodo">periodo</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="tipo_cartera">tipo_cartera</param>
        /// <param name="grupo">grupo</param>
        /// <param name="cuenta_por_cobrar">cuenta_por_cobrar</param>
        /// <returns>Saldos de cartera por clase del documento</returns>
        public List<ResumenCarteraPorClases> ResumenCarteraPorClases(string anyo, string periodo, string codigo_empresa, string codigo_tercero, string codigo_local, string tipo_cartera, string grupo, short cuenta_por_cobrar)
        {
            try
            {
                short anyo_query = 0;
                short.TryParse(anyo, out anyo_query);

                short periodo_query = 0;
                short.TryParse(periodo, out periodo_query);

                short empresa_query = 0;
                short.TryParse(codigo_empresa, out empresa_query);

                Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);

                Ctrl_ProductosClase clases = new Ctrl_ProductosClase(autenticacion);

                Ctrl_Bancos bancos = new Ctrl_Bancos(autenticacion);

                List<ResumenCarteraPorClases> _reporte = (from cartera in context.QryCartera
                                                          join documento in context.TblDocumentos on new { cartera.IntTransaccion, cartera.IntDocumento, cartera.IntEmpresa } equals new { documento.IntTransaccion, documento.IntDocumento, documento.IntEmpresa }
                                                          join transaccion in context.TblTransacciones on cartera.IntTransaccion equals transaccion.IntIdTransaccion
                                                          join local in context.TblLocales on documento.StrLocal equals local.StrIdLocal
                                                          where (cartera.IntEmpresa == empresa_query || codigo_empresa.Equals("*"))
                                                          && (cartera.IntEmpresa == transaccion.IntEmpresa)
                                                          && (cartera.IntAno == anyo_query || anyo.Equals("*"))
                                                          && (cartera.IntPeriodo == periodo_query || periodo.Equals("*"))
                                                          && (cartera.StrTipoCartera.Equals(tipo_cartera) || tipo_cartera.Equals("*"))
                                                          && (cartera.StrGrupo.Equals(grupo) || grupo.Equals("*"))
                                                          && (documento.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                                          && (documento.StrLocal.Equals(codigo_local) || codigo_local.Equals("*"))
                                                          && (transaccion.IntCxC == cuenta_por_cobrar)
                                                          && (cartera.IntSaldoF.HasValue && cartera.IntSaldoF.Value != 0)
                                                          group new { documento, cartera } by new { documento.StrClase, documento.StrTercero } into saldos
                                                          select new ResumenCarteraPorClases
                                                          {
                                                              CodigoClase = saldos.FirstOrDefault().documento.StrClase,
                                                              Saldo = (saldos.Sum(x => x.cartera.IntSaldoF).HasValue) ? saldos.Sum(x => x.cartera.IntSaldoF).Value : 0,
                                                              Tercero = saldos.FirstOrDefault().documento.StrTercero,
                                                              NombreTercero = saldos.FirstOrDefault().documento.TblTerceros.StrNombre
                                                          }).ToList();

                foreach (var item in _reporte)
                {
                    List<TblClases> datos_clase = clases.ConsultarCodigo(item.CodigoClase);
                    item.NombreClase = datos_clase.FirstOrDefault().StrDescripcion;

                    if (!string.IsNullOrWhiteSpace(datos_clase.FirstOrDefault().StrIdBanco))
                    {
                        item.CodigoBanco = datos_clase.FirstOrDefault().StrIdBanco;

                        List<TblBancos> datos_banco = bancos.ConsultarCodigo(datos_clase.FirstOrDefault().StrIdBanco);
                        item.NombreBanco = datos_banco.FirstOrDefault().StrDescripcion;
                    }
                    else
                        item.CodigoBanco = "";

                }

                return _reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Calcula la edad de los documentos por fechas
        /// </summary>
        /// <param name="fecha_pago">fecha_pago</param>
        /// <param name="fecha_doc_vence">fecha_doc_vence</param>
        /// <param name="fecha_doc">fecha_doc</param>
        /// <returns>La edad de los documentos por fechas</returns>
        public int CalcularEdadCartera(DateTime fecha_pago, DateTime fecha_doc_vence, DateTime fecha_doc)
        {
            try
            {
                int edad = 0;

                Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);

                //Obtiene los datos de la empresa
                TblEmpresas datos_empresa = clase_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                //Valida el parametro BitEdadXFDoc
                //false: retorna edad_doc (calcula la edad sobre la fecha de vencimiento del documento).
                //true: retorna edad_doc_doc (calcula la edad sobre la fecha de generación del documento).
                if (!datos_empresa.BitEdadXFDoc.Value)
                    edad = (fecha_pago - fecha_doc_vence).Days;
                else
                    edad = (fecha_pago - fecha_doc).Days;

                return edad;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos de pagos recaudados
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="tipo_pago">tipo_pago</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <returns>Documentos de pagos recaudados</returns>
        public List<Recaudo> ObtenerRecaudoPorVendedor(string codigo_empresa, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago, string codigo_vendedor)
        {
            try
            {
                char separador = ',';
                List<string> codigo_vendedores = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);
                DateTime fecha_actual = Cl_Fecha.GetFecha().Date;
                short empresa_query = 0;
                short.TryParse(codigo_empresa, out empresa_query);

                List<Recaudo> _reporte = (from detallePago in context.TblDetallePagos
                                          join documentoPago in context.TblDocPagos on new { detallePago.IntTipoRecibo, detallePago.IntRecibo, detallePago.IntEmpresa } equals new { documentoPago.IntTipoRecibo, documentoPago.IntRecibo, documentoPago.IntEmpresa }
                                          join documento in context.TblDocumentos on new { detallePago.IntTransaccion, detallePago.IntDocumento } equals new { documento.IntTransaccion, documento.IntDocumento }
                                          join vendedor in context.TblVendedores on documento.StrDVendedor equals vendedor.StrIdVendedor
                                          join tercero in context.TblTerceros on documento.StrTercero equals tercero.StrIdTercero
                                          join transaccion in context.TblTransacciones on detallePago.IntTipoRecibo equals transaccion.IntIdTransaccion
                                          where (detallePago.IntEmpresa == empresa_query || codigo_empresa.Equals("*"))
                                          && (detallePago.IntEmpresa == transaccion.IntEmpresa)
                                          && (detallePago.StrTercero.Equals(tercero.StrIdTercero))
                                          && (documentoPago.DatFecha >= fecha_inicial && documentoPago.DatFecha <= fecha_final)
                                          && (transaccion.IntTipoPago == tipo_pago)
                                          && (codigo_vendedores.Contains(documento.StrDVendedor) || codigo_vendedor.Equals("*"))
                                          group new { detallePago, documentoPago, documento, tercero, vendedor } by new { detallePago.IntRecibo } into recaudo
                                          select recaudo).AsEnumerable().Select(recaudo => new Recaudo
                                          {
                                              CodigoEmpresa = recaudo.FirstOrDefault().documentoPago.IntEmpresa,
                                              Anyo = recaudo.FirstOrDefault().documentoPago.IntAno,
                                              Periodo = recaudo.FirstOrDefault().documentoPago.IntPeriodo,
                                              TransaccionDocumento = recaudo.FirstOrDefault().documento.IntTransaccion,
                                              NumeroDocumento = recaudo.FirstOrDefault().documento.IntDocumento,
                                              CodigoTercero = recaudo.FirstOrDefault().tercero.StrIdTercero,
                                              CodigoLocal = recaudo.FirstOrDefault().documento.StrLocal,
                                              Cuota = recaudo.FirstOrDefault().detallePago.IntCuota.ToString(),
                                              Fecha = recaudo.FirstOrDefault().documento.DatFecha,
                                              FechaVencimiento = recaudo.FirstOrDefault().documento.DatVencimiento,
                                              Edad = CalcularEdadCartera(recaudo.FirstOrDefault().documentoPago.DatFecha, recaudo.FirstOrDefault().documento.DatVencimiento, recaudo.FirstOrDefault().documento.DatFecha),
                                              InteresDocumento = recaudo.FirstOrDefault().documento.IntIntereses,
                                              NombreTercero = recaudo.FirstOrDefault().tercero.StrNombre,
                                              CodigoVendedor = recaudo.FirstOrDefault().vendedor.StrIdVendedor,
                                              Vendedor = recaudo.FirstOrDefault().vendedor.StrNombre,
                                              FechaPago = recaudo.FirstOrDefault().documentoPago.DatFecha,
                                              TransaccionPago = recaudo.FirstOrDefault().detallePago.IntTipoRecibo,
                                              NumeroPago = recaudo.FirstOrDefault().detallePago.IntRecibo,
                                              Detalle = recaudo.FirstOrDefault().detallePago.StrDetalle,
                                              Concepto = recaudo.FirstOrDefault().detallePago.StrConcepto,
                                              CodigoClase = recaudo.FirstOrDefault().documento.StrClase,
                                              ValorDetallePago = recaudo.Sum(x => x.detallePago.IntPago)
                                          }).ToList();

                return _reporte;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
