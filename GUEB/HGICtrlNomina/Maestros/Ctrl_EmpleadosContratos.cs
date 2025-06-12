using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_EmpleadosContratos : BaseObject<TblEmpleadosContratos>
    {

        #region Constructores 
        public Ctrl_EmpleadosContratos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblEmpleadosContratos> Consultar()
        {
            var datos = (from item in context.TblEmpleadosContratos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtener contratos de un empleado
        /// </summary>
        /// <param name="empleado">Empleado</param>
        /// <returns>List<TblEmpleadosContratos></returns>
        public List<TblEmpleadosContratos> ConsultarPorEmpleado(string empleado)
        {
            var datos = (from item in context.TblEmpleadosContratos
                         where item.StrEmpleado.Equals(empleado)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblEmpleadosContratos ConsultarCodigoEmpleado(int codigo, string empleado)
        {

            var datos = (from item in context.TblEmpleadosContratos
                         where item.IntContrato == codigo
                         && item.StrEmpleado.Equals(empleado)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblEmpleadosContratos Insertar(TblEmpleadosContratos objeto)
        {
            TblEmpleadosContratos objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntContrato);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
        public TblEmpleadosContratos Actualizar(TblEmpleadosContratos objeto, int IntContrato)
        {
            TblEmpleadosContratos objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = ConsultarCodigoEmpleado(objeto.IntContrato, objeto.StrEmpleado);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.IntTipoContrato = objeto.IntTipoContrato;
                objeto_retorno.StrTipoCotizante = objeto.StrTipoCotizante;
                objeto_retorno.IntSalarioActual = objeto.IntSalarioActual;
                objeto_retorno.datFecIngreso = objeto.datFecIngreso;
                objeto_retorno.DatVenceContrato = objeto.DatVenceContrato;
                objeto_retorno.DatFecRetiro = objeto.DatFecRetiro;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.StrMotivoRetiro = objeto.StrMotivoRetiro;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntContrato);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
        public TblEmpleadosContratos Eliminar(TblEmpleadosContratos objeto)
        {
            TblEmpleadosContratos objeto_retorno = null;

            try
            {
                objeto_retorno = ConsultarCodigoEmpleado(objeto.IntContrato, objeto.StrEmpleado);

                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Codigo '{0}''{1}'", objeto.IntContrato, objeto.StrEmpleado);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

            return objeto_retorno;
        }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los contratos de empleados
        /// </summary>
        /// <param name="codigo_empleado"></param>
        /// <param name="estado"></param>
        /// <returns></returns>
        public List<TblEmpleadosContratos> ConsultarLista(string codigo_empleado, string estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_empleado))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_empleado"));

                if (string.IsNullOrWhiteSpace(estado))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "estado"));

                short id_estado = -1;
                short.TryParse(estado, out id_estado);

                var contratos = (from contrato in context.TblEmpleadosContratos
                                where (contrato.StrEmpleado.Equals(codigo_empleado) || codigo_empleado.Equals("*"))
                                && (contrato.IntEstado == id_estado || estado.Equals("*"))
                                orderby contrato.StrEmpleado
                                select contrato).ToList();

                return contratos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion 

        #region Convertir
        public TblEmpleadosContratos Convertir(TblEmpleadosContratos objeto)
        {
            try
            {
                objeto.StrTipoVinculacion = "0";
                objeto.StrCargo = "0";
                objeto.DatInicioAno = (DateTime)Cl_Fecha.GetFecha();
                objeto.IntSalarioHora = 0;
                objeto.DatLiqUltimaNomina = (DateTime)Cl_Fecha.GetFecha();
                objeto.IntLiqAuxTransporte = 0;
                objeto.IntLiqCesantias = 0;
                objeto.IntLiqIntCesantias = 0;
                objeto.IntLiqVacaciones = 0;
                objeto.IntLiqPrima = 0;
                objeto.IntLiqSalariosXPagar = 0;
                objeto.IntLiqIndemnizacion = 0;
                objeto.IntLiqOtrosPagos = 0;
                objeto.IntLiqDeducciones = 0;
                objeto.IntLiqPago = 0;
                objeto.IntdiasLaborados = 0;
                objeto.IntBaseLiquidacion = 0;
                objeto.StrLiqCesantias = "0";
                objeto.StrLiqIntCesantias = "0";
                objeto.StrLiqVacaciones = "0";
                objeto.StrLiqPrima = "0";
                objeto.StrLiqIndemnizacion = "0";
                objeto.IntLiqCesantiasAnt = 0;
                objeto.IntLiqIntCesantiasAnt = 0;
                objeto.StrLiqCesantiasAnt = "0";
                objeto.StrLiqIntCesantiasAnt = "0";
                objeto.StrOtrosPagos = "0";
                objeto.StrDeducciones = "0";

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntContrato);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

            return objeto;

        }

        #endregion


    }
}
