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
        public TblEmpleadosContratos Consultar(int codigo)
        {

            var datos = (from item in context.TblEmpleadosContratos
                         where item.IntTipoContrato == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region ObtenerCotizante
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo_cotizante">código</param>
        /// <returns>objeto</returns>

        public string ObtenerCotizante(string codigo_cotizante)
        {
            var datos = (from item in context.TblTiposCotizantes
                         where item.StrIdTipo.Equals(codigo_cotizante)
                         select item).FirstOrDefault();


            return  datos.StrDescripcion;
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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoContrato);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblEmpleadosContratos Actualizar(TblEmpleadosContratos objeto, int IntTipoContrato)
        {
            TblEmpleadosContratos objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntTipoContrato);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoContrato);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Codigo '{0}'", objeto.IntTipoContrato);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Eliminar

        #region Convertir
        public TblEmpleadosContratos Convertir(TblEmpleadosContratos objeto)
        {
            TblEmpleadosContratos objeto_retorno = new TblEmpleadosContratos();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.StrEmpleado = "0";
                objeto_retorno.StrTipoVinculacion = "0";
                objeto_retorno.StrCargo = "0";
                objeto_retorno.DatInicioAno = (DateTime)Cl_Fecha.GetFecha();
                objeto_retorno.IntSalarioHora = 0;
                objeto_retorno.DatLiqUltimaNomina = (DateTime)Cl_Fecha.GetFecha();
                objeto_retorno.IntLiqAuxTransporte = 0;
                objeto_retorno.IntLiqCesantias = 0;
                objeto_retorno.IntLiqIntCesantias = 0;
                objeto_retorno.IntLiqVacaciones = 0;
                objeto_retorno.IntLiqPrima = 0;
                objeto_retorno.IntLiqSalariosXPagar = 0;
                objeto_retorno.IntLiqIndemnizacion = 0;
                objeto_retorno.IntLiqOtrosPagos = 0;
                objeto_retorno.IntLiqDeducciones = 0;
                objeto_retorno.IntLiqPago = 0;
                objeto_retorno.IntdiasLaborados = 0;
                objeto_retorno.IntBaseLiquidacion = 0;
                objeto_retorno.StrLiqCesantias = "0";
                objeto_retorno.StrLiqIntCesantias = "0";
                objeto_retorno.StrLiqVacaciones = "0";
                objeto_retorno.StrLiqPrima = "0";
                objeto_retorno.StrLiqIndemnizacion = "0";
                objeto_retorno.IntLiqCesantiasAnt = 0;
                objeto_retorno.IntLiqIntCesantiasAnt = 0;
                objeto_retorno.StrLiqCesantiasAnt = "0";
                objeto_retorno.StrLiqIntCesantiasAnt = "0";
                objeto_retorno.StrOtrosPagos = "0";
                objeto_retorno.StrDeducciones = "0";

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoContrato);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;

        }

        #endregion


    }
}
