using HGICtrlGeneral;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Cartera
{
    class Ctrl_Cartera : BaseObject<TmpSp_Cartera>
    {
        #region Constructores		

        public Ctrl_Cartera(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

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

    }
}
