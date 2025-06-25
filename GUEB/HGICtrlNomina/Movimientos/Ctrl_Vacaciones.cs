using HGICtrlNomina.Maestros;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Movimientos
{
    public class Ctrl_Vacaciones : BaseObject<TblVacaciones>
    {
        #region Constructores 

        public Ctrl_Vacaciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las vacaciones de los empleados
        /// </summary>
        /// <param name="codigo_empleado">codigo_empleado</param>
        /// <param name="codigo_contrato">codigo_contrato</param>
        /// <returns>Lista de las vacaciones de los empleados</returns>
        public List<DocumentoVacaciones> ObtenerVacaciones(string codigo_empleado, string codigo_contrato)
        {
            try
            {
                // obtiene las vacaciones
                List<TblVacaciones> vacaciones = ConsultarLista(codigo_empleado, codigo_contrato);

                // obtiene los empleados sin repetir
                var result = vacaciones
                    .GroupBy(x => x.StrEmpleado)
                    .Select(g => g.First())
                    .ToList();

                List<DocumentoVacaciones> lista_doc_vac = new List<DocumentoVacaciones>();

                foreach (var item in result)
                {
                    // crea el documento de vacaciones
                    DocumentoVacaciones doc_vac = new DocumentoVacaciones();
                    Vacaciones vac_bd = new Vacaciones();

                    IEnumerable<TblVacaciones> vacaciones_distinct = vacaciones.Where(_x => _x.StrEmpleado.Equals(item.StrEmpleado) && _x.IntContrato == item.IntContrato);

                    // obtiene el empleado
                    Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(autenticacion);
                    TblEmpleados emp = ctrl_Empleados.Consultar(item.StrEmpleado);

                    // adiciona el empleado
                    Empleado new_empleado = new Empleado();
                    doc_vac.Empleado = new_empleado.Convertir(emp);
                    doc_vac.Vacaciones = new List<Vacaciones>();

                    foreach (var itemVac in vacaciones_distinct)
                    {
                        // obtiene los detalles de las vacaciones del período
                        IEnumerable<TblVacacionesDet> vacaciones_detalle = ObtenerDetalle(itemVac.StrEmpleado, itemVac.IntContrato.ToString(), itemVac.IntPeriodo.ToString());

                        if (vacaciones_detalle != null && vacaciones_detalle.Count() > 0)
                        {
                            short liquidadoSecuenciaAnterior = 0;

                            foreach (TblVacacionesDet itemDet in vacaciones_detalle)
                            {
                                Vacaciones vacacion = vac_bd.Convertir(itemVac, true);

                                vacacion.Secuencia = Convert.ToInt16(itemDet.IntSecuencia);
                                vacacion.DiasDisfrutados = itemDet.IntDiasDisfrutados;
                                vacacion.DiasCompensados = itemDet.IntDiasCompensados;
                                vacacion.FechaInicialDisfrutadas = itemDet.DatFechaInicialD;
                                vacacion.FechaFinalDisfrutadas = itemDet.DatFechaFinalD;
                                vacacion.Valor = itemDet.IntValor;

                                // valida si la secuencia es la primera
                                if (vacacion.Secuencia == 1)
                                {
                                    if (vacacion.DiasCompensados != 0)
                                        vacacion.DiasTotalesLiquidados = vacacion.DiasCompensados;
                                    else
                                        vacacion.DiasTotalesLiquidados = vacacion.DiasDisfrutados;

                                    vacacion.DiasTotalesPendientes = Convert.ToInt16(vacacion.DiasCausados - vacacion.DiasTotalesLiquidados);
                                    liquidadoSecuenciaAnterior = vacacion.DiasTotalesLiquidados;
                                }
                                else
                                {
                                    vacacion.DiasTotalesLiquidados = Convert.ToInt16(liquidadoSecuenciaAnterior + vacacion.DiasDisfrutados);
                                    vacacion.DiasTotalesPendientes = Convert.ToInt16(vacacion.DiasCausados - vacacion.DiasTotalesLiquidados);
                                    liquidadoSecuenciaAnterior = vacacion.DiasTotalesLiquidados;
                                }

                                // adiciona a la lista las vacaciones
                                doc_vac.Vacaciones.Add(vacacion);
                            }
                        }
                        else
                        {
                            Vacaciones vacacion = vac_bd.Convertir(itemVac, true);

                            // adiciona a la lista las vacaciones
                            doc_vac.Vacaciones.Add(vacacion);
                        }
                    }

                    // adiciona el documento de vacaciones a la lista
                    lista_doc_vac.Add(doc_vac);
                }

                return lista_doc_vac;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las vacaciones de los empleados
        /// </summary>
        /// <param name="empleado">empleado</param>
        /// <param name="contrato">contrato</param>
        /// <returns>Lista de las vacaciones de los empleados</returns>
        public List<TblVacaciones> ConsultarLista(string empleado, string contrato)
        {
            try
            {
                short id_contrato = -1;

                short.TryParse(contrato, out id_contrato);

                var vacaciones = (from vac in context.TblVacaciones
                                  where (vac.StrEmpleado.Equals(empleado) || empleado.Equals("*"))
                                  && (vac.IntContrato == id_contrato || contrato.Equals("*"))
                                  orderby vac.StrEmpleado, vac.IntContrato, vac.IntPeriodo
                                  select vac).ToList();

                return vacaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los detalles de las vacaciones de los empleados
        /// </summary>
        /// <param name="empleado">empleado</param>
        /// <param name="contrato">contrato</param>
        /// <param name="periodo">periodo</param>
        /// <returns>Lista de los detalles de las vacaciones de los empleados</returns>
        public List<TblVacacionesDet> ObtenerDetalle(string empleado, string contrato, string periodo)
        {
            try
            {
                short id_contrato = -1;
                short.TryParse(contrato, out id_contrato);

                short id_periodo = -1;
                short.TryParse(periodo, out id_periodo);

                var vacaciones_det = (from vac in context.TblVacacionesDet
                                     where (vac.StrEmpleado.Equals(empleado) || empleado.Equals("*"))
                                     && (vac.IntContrato == id_contrato || contrato.Equals("*"))
                                     && (vac.IntPeriodo == id_periodo || periodo.Equals("*"))
                                     orderby vac.StrEmpleado, vac.IntContrato, vac.IntPeriodo
                                     select vac).ToList();

                return vacaciones_det;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        #endregion

    }
}
