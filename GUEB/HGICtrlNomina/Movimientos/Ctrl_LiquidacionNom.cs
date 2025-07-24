using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb;
using HGICtrlNomina.Configuracion;
using HGICtrlNomina.Maestros;

namespace HGICtrlNomina.Movimientos
{
    public class Ctrl_LiquidacionNom : BaseObject<TblLiquidacion>
    {
        #region Constructor
        public Ctrl_LiquidacionNom(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblLiquidacion> Consultar()
        {
            var datos = (from item in context.TblLiquidacion
                         select item).ToList();

            return datos;
        }

        #region ConsultarPorEmpleado
        /// <summary>
        /// Obtener contratos de un empleado
        /// </summary>
        /// <param name="empleado">Empleado</param>
        /// <returns>List<TblEmpleadosContratos></returns>
        public List<TblLiquidacion> ConsultarPorEmpleado(string empleado, short anyo, short periodo)
        {

            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");


            var datos = (from item in context.TblLiquidacion
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         select item).ToList();

            return datos;
        }
        #endregion

        #region EmpleadoLiquidacion
        /// <summary>
        /// Obtener contratos de un empleado
        /// </summary>
        /// <param name="empleado">Empleado</param>
        /// <returns>List<TblEmpleadosContratos></returns>
        public TblLiquidacion ConsultarEmpleado(string empleado, short anyo, short periodo)
        {


            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");

            var datos = (from item in context.TblLiquidacion
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las liquidaciones de empleados
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="ano">ano</param>
        /// <param name="periodo">periodo</param>
        /// <param name="empleado">empleado</param>
        /// <param name="contrato">contrato</param>
        /// <returns>Lista de liquidaciones</returns>
        public List<DocumentoLiquidacion> ConsultarDocumentos(string empresa, string ano, string periodo, string empleado, string contrato)
        {
            try
            {
                // obtiene las liquidaciones
                List<TblLiquidacion> liquidaciones = Obtener(empresa, ano, periodo, empleado, contrato);
                
                var result = liquidaciones.GroupBy(x => x.StrEmpleado + x.IntEmpresa + x.IntAno + x.IntPeriodo + x.IntContrato).Select(g => g.First()).ToList();

                List<DocumentoLiquidacion> lista_doc_liq = new List<DocumentoLiquidacion>();
                Ctrl_LiquidacionNom liq_bd = new Ctrl_LiquidacionNom(autenticacion);

                foreach (var item in result)
                {
                    // crea el documento de liquidación
                    DocumentoLiquidacion doc_liq = new DocumentoLiquidacion();

                    List<TblLiquidacion> liquidacion_distinct = liquidaciones.Where(_x => _x.IntEmpresa == item.IntEmpresa && _x.StrEmpleado.Equals(item.StrEmpleado) && _x.IntAno == item.IntAno && _x.IntPeriodo == item.IntPeriodo && _x.IntContrato == item.IntContrato).ToList();

                    // obtiene el empleado de la liquidación
                    Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(autenticacion);
                    TblEmpleados emp = ctrl_Empleados.Consultar(item.StrEmpleado);

                    // adiciona el empleado
                    Empleado _empleado = new Empleado();
                    doc_liq.Empleado = _empleado.Convertir(emp);
                    doc_liq.Liquidacion = new List<Liquidacion>();

                    // adiciona los otros datos
                    doc_liq.Empresa = item.IntEmpresa;
                    doc_liq.Ano = item.IntAno;
                    doc_liq.Periodo = item.IntPeriodo;
                    doc_liq.CodigoEmpleado = item.StrEmpleado;
                    doc_liq.Contrato = item.IntContrato;

                    foreach (var itemLiq in liquidacion_distinct)
                    {
                        Liquidacion liquidacion = liq_bd.Convertir(itemLiq, true);

                        // adiciona a la lista de documentos de liquidacion la liquidación
                        doc_liq.Liquidacion.Add(liquidacion);

                        if (liquidacion.Concepto != null)
                        {
                            if (liquidacion.Concepto.TipoConcepto == 1)
                                doc_liq.ValorDevengado += itemLiq.intValor;
                            else
                                doc_liq.ValorDeduccion += itemLiq.intValor;
                        }
                    }

                    doc_liq.ValorNeto = doc_liq.ValorDevengado - doc_liq.ValorDeduccion;

                    // adiciona el documento de liquidación
                    lista_doc_liq.Add(doc_liq);
                }

                return lista_doc_liq;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las liquidaciones de los empleados
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="ano">ano</param>
        /// <param name="periodo">periodo</param>
        /// <param name="empleado">empleado</param>
        /// <param name="contrato">contrato</param>
        /// <returns>Liquidaciones</returns>
        public List<TblLiquidacion> Obtener(string empresa, string ano, string periodo, string empleado, string contrato)
        {
            try
            {
                short id_empresa = -1;
                short.TryParse(empresa, out id_empresa);

                short id_ano = -1;
                short.TryParse(ano, out id_ano);

                short id_periodo = -1;
                short.TryParse(periodo, out id_periodo);

                int id_contrato = -1;
                int.TryParse(contrato, out id_contrato);

                var liquidaciones = (from liquidacion in context.TblLiquidacion
                                     where (liquidacion.IntEmpresa == id_empresa || empresa.Equals("*"))
                                     && (liquidacion.IntAno == id_ano || ano.Equals("*"))
                                     && (liquidacion.IntPeriodo == id_periodo || periodo.Equals("*"))
                                     && (liquidacion.StrEmpleado.Equals(empleado) || empleado.Equals("*"))
                                     && (liquidacion.IntContrato == id_contrato || contrato.Equals("*"))
                                     orderby liquidacion.IntEmpresa, liquidacion.StrEmpleado, liquidacion.IntAno, liquidacion.IntPeriodo, liquidacion.IntContrato
                                     select liquidacion).ToList();

                return liquidaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las liquidaciones definitivas de empleados
        /// </summary>
        /// <param name="codigo_empleado">codigo_empleado</param>
        /// <param name="codigo_contrato">codigo_contrato</param>
        /// <returns>Lista de las liquidaciones definitivas de empleados</returns>
        public List<DocumentoLiquidacionDefinitiva> ObtenerDocumentos(string codigo_empleado, string codigo_contrato)
        {
            try
            {
                // obtiene el reporte de liquidación definitiva
                var liquidaciones = ConsultarLista(codigo_empleado, codigo_contrato);

                // convierte el reporte
                LiquidacionDefinitiva liquidacion_definitiva = new LiquidacionDefinitiva();
                List<LiquidacionDefinitiva> detalles = (from liquidacion in liquidaciones select liquidacion_definitiva.Convertir(liquidacion)).ToList();

                List<DocumentoLiquidacionDefinitiva> lista_documento = new List<DocumentoLiquidacionDefinitiva>();

                foreach (var item in detalles)
                {
                    // obtiene el empleado de la liquidación
                    Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(autenticacion);
                    TblEmpleados empleado = ctrl_Empleados.Consultar(item.Codigo);

                    // crea el documento de liquidación definitiva
                    Empleado empleados = new Empleado();
                    DocumentoLiquidacionDefinitiva doc_liq_def = DocLiquidacionDefinitiva(item, empleados.Convertir(empleado));
                    lista_documento.Add(doc_liq_def);
                }

                return lista_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// El documento de la liquidación definitivas de empleados
        /// </summary>
        /// <param name="liquidacion_definitiva">liquidacion_definitiva</param>
        /// <param name="empleado">empleado</param>
        /// <returns>Documento de la liquidación definitivas de empleados</returns>
        public DocumentoLiquidacionDefinitiva DocLiquidacionDefinitiva(LiquidacionDefinitiva liquidacion_definitiva, Empleado empleado)
        {
            DocumentoLiquidacionDefinitiva doc_liq_definitiva = new DocumentoLiquidacionDefinitiva();
            doc_liq_definitiva.LiquidacionDefinitiva = liquidacion_definitiva;
            doc_liq_definitiva.Empleado = empleado;

            return doc_liq_definitiva;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las liquidaciones definitivas de empleados
        /// </summary>
        /// <param name="codigo_empleado">codigo_empleado</param>
        /// <param name="codigo_contrato">codigo_contrato</param>
        /// <returns>Lista de las liquidaciones definitivas de empleados</returns>
        public List<TblEmpleadosContratos> ConsultarLista(string codigo_empleado, string codigo_contrato)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_empleado))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_empleado"));

                if (string.IsNullOrWhiteSpace(codigo_contrato))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_contrato"));

                short id_contrato = -1;
                short.TryParse(codigo_contrato, out id_contrato);

                var liquidaciones = (from liquidacion in context.TblEmpleadosContratos
                                     join empleado in context.TblEmpleados on liquidacion.StrEmpleado equals empleado.StrIdEmpleado
                                     where (empleado.StrIdEmpleado.Equals(codigo_empleado) || codigo_empleado.Equals("*"))
                                     && (liquidacion.IntContrato == id_contrato || codigo_contrato.Equals("*"))
                                     && (liquidacion.IntEstado == 0)
                                     orderby empleado.StrIdEmpleado, liquidacion.IntContrato
                                     select liquidacion).ToList();

                return liquidaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblLiquidacion">objeto de base de datos</param>
        /// <returns type="Liquidacion">objeto de servicios</returns>
        public Liquidacion Convertir(TblLiquidacion objeto_bd, bool objeto_completo = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "liquidacion", "TblLiquidacion"));

                Liquidacion retorno = new Liquidacion();

                retorno.CodigoConcepto = objeto_bd.StrConcepto;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.HorasW = objeto_bd.IntHorasW;
                retorno.Horas = objeto_bd.intHoras;
                retorno.Valor = objeto_bd.intValor;
                retorno.Saldo = objeto_bd.IntSaldo;
                retorno.Cuota = objeto_bd.IntCuota;
                retorno.SaldoAnterior = objeto_bd.IntSaldoAnt;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.Base = objeto_bd.IntBase;
                retorno.Acumulado = objeto_bd.intAcu;
                retorno.Tasa = objeto_bd.IntTasa;
                retorno.Origen = objeto_bd.IntOrigen;
                retorno.Observaciones = objeto_bd.StrObservaciones;

                if (objeto_completo)
                {
                    Ctrl_Conceptos ctrl_Conceptos = new Ctrl_Conceptos(autenticacion);
                    // obtiene los datos del concepto de nómina
                    TblConceptosNom concepto = ctrl_Conceptos.Consultar(objeto_bd.StrConcepto);

                    Concepto conceptos = new Concepto();
                    // asigna el concepto como objeto al objeto liquidación previa conversión
                    if (concepto != null)
                        retorno.Concepto = conceptos.Convertir(concepto);
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Liquidacion">objeto de servicios</param>
        /// <returns type="TblLiquidacion">objeto de base de datos</returns>
        public TblLiquidacion Convertir(Liquidacion objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "objeto_ws"));

                TblLiquidacion retorno = new TblLiquidacion();

                retorno.StrConcepto = objeto_ws.CodigoConcepto;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.IntHorasW = objeto_ws.HorasW;
                retorno.intHoras = objeto_ws.Horas;
                retorno.intValor = objeto_ws.Valor;
                retorno.IntSaldo = objeto_ws.Saldo;
                retorno.IntCuota = objeto_ws.Cuota;
                retorno.IntSaldoAnt = objeto_ws.SaldoAnterior;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.IntBase = objeto_ws.Base;
                retorno.intAcu = objeto_ws.Acumulado;
                retorno.IntTasa = objeto_ws.Tasa;
                retorno.IntOrigen = objeto_ws.Origen;
                retorno.StrObservaciones = objeto_ws.Observaciones;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
