using HGICtrlGeneral;
using HGICtrlNomina.Configuracion;
using HGICtrlNomina.Maestros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Novedades
{
    public class Ctrl_NovedadesG : BaseObject<TblNovedadesG>
    {

        #region Constructores 

        public Ctrl_NovedadesG(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion
        
        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblNovedadesG> ConsultarPorEmpleado(string empleado)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblNovedadesG.AsNoTracking()
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblNovedadesG> ConsultarPorConcepto(string concepto)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblNovedadesG.AsNoTracking()
                         where item.StrConcepto.Equals(concepto)
                         && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtener una novedad en el periodo
        /// </summary>
        /// <param name="idseguridad">Id de Seguridad</param>
        /// <returns>TblNovedadesG</returns>
        public TblNovedadesG Consultar(Guid idseguridad)
        {
            context.Configuration.LazyLoadingEnabled = false;

            var novedad = (from item in context.TblNovedadesG.AsNoTracking()
                           where item.IdSeguridad == idseguridad
                           select item).FirstOrDefault();

            return novedad;
        }
        #endregion
        
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblNovedadesG Insertar(TblNovedadesG objeto)
        {
            TblNovedadesG objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.DatFecha = Cl_Fecha.GetFecha();
                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto.IntAno = autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;
                objeto.StrCCosto = "0";
                objeto.StrSubCCosto = "0";
                objeto.StrSucursal = "0";

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblNovedadesG Actualizar(TblNovedadesG objeto)
        {
            TblNovedadesG objeto_retorno = new TblNovedadesG();
            //objeto_retorno = objeto;// Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                this.Delete(objeto_retorno);
                objeto_retorno.StrConcepto = objeto.StrConcepto;
                objeto_retorno.IntContrato = objeto.IntContrato;
                objeto_retorno.IntDocumento = objeto.IntDocumento;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.IntHoras = objeto.IntHoras;
                objeto_retorno.DatFechaInicial = objeto.DatFechaInicial;
                objeto_retorno.DatFechaFinal = objeto.DatFechaFinal;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;
                objeto_retorno.StrCCosto = "0";
                objeto_retorno.StrSubCCosto = "0";
                objeto_retorno.StrSucursal = "0";


                objeto_retorno = this.Add(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion Actualizar
        
        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblNovedadesG Eliminar(TblNovedadesG objeto)
        {
            TblNovedadesG objeto_retorno = null;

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

        #endregion Eliminar

        #region Convertir

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblNovedadesG">objeto de base de datos</param>
        /// <returns type="Novedad">objeto de servicios</returns>
        public Novedad Convertir(TblNovedadesG _objeto, bool objeto_completo = false)
        {
            try
            {
                if (_objeto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto", "TblNovedadesG"));

                Novedad novedad = new Novedad();
                Empleado new_empleados = new Empleado();
                Concepto conceptos = new Concepto();
                Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(autenticacion);
                Ctrl_Conceptos ctrl_Conceptos = new Ctrl_Conceptos(autenticacion);
                
                novedad.Ano = _objeto.IntAno;
                novedad.Periodo = _objeto.IntPeriodo;
                novedad.CodigoEmpleado = _objeto.StrEmpleado;
                novedad.Contrato = _objeto.IntContrato;
                novedad.CodigoConcepto = _objeto.StrConcepto;
                novedad.Documento = _objeto.IntDocumento;
                novedad.Fecha = _objeto.DatFecha;
                novedad.Sucursal = _objeto.StrSucursal;
                novedad.CentroCosto = _objeto.StrCCosto;
                novedad.SubcentroCosto = _objeto.StrSubCCosto;
                novedad.HorasW = _objeto.IntHorasW;
                novedad.Horas = _objeto.IntHoras;
                novedad.Valor = _objeto.IntValor;
                novedad.Acumula = _objeto.IntAcu;
                novedad.Origen = _objeto.IntOrigen;
                novedad.Observaciones = _objeto.StrObservaciones;
                novedad.Tipo = "General";

                if (!string.IsNullOrWhiteSpace(_objeto.StrEmpleado) && objeto_completo)
                    novedad.Empleado = new_empleados.Convertir(ctrl_Empleados.Consultar(_objeto.StrEmpleado));

                if (!string.IsNullOrWhiteSpace(_objeto.StrConcepto) && objeto_completo)
                    novedad.Concepto = conceptos.Convertir(ctrl_Conceptos.Consultar( _objeto.StrConcepto));

                return novedad;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="Novedad">objeto de servicios</param>
        /// <returns type="TblNovedadesG">objeto de base de datos</returns>
        public TblNovedadesG Convertir(Novedad _objeto_serv, bool objeto_completo = false)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "Novedad"));

                TblNovedadesG novedad_gral = new TblNovedadesG();
                Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(autenticacion);
                Ctrl_Conceptos ctrl_Conceptos = new Ctrl_Conceptos(autenticacion);

                novedad_gral.IntAno = _objeto_serv.Ano;
                novedad_gral.IntPeriodo = _objeto_serv.Periodo;
                novedad_gral.StrEmpleado = _objeto_serv.CodigoEmpleado;
                novedad_gral.IntContrato = _objeto_serv.Contrato;
                novedad_gral.StrConcepto = _objeto_serv.CodigoConcepto;
                novedad_gral.IntDocumento = _objeto_serv.Documento;
                novedad_gral.DatFecha = _objeto_serv.Fecha;
                novedad_gral.StrSucursal = _objeto_serv.Sucursal;
                novedad_gral.StrCCosto = _objeto_serv.CentroCosto;
                novedad_gral.StrSubCCosto = _objeto_serv.SubcentroCosto;
                novedad_gral.IntHorasW = _objeto_serv.HorasW;
                novedad_gral.IntHoras = _objeto_serv.Horas;
                novedad_gral.IntValor = _objeto_serv.Valor;
                novedad_gral.IntAcu = _objeto_serv.Acumula;
                novedad_gral.IntOrigen = _objeto_serv.Origen;
                novedad_gral.StrObservaciones = _objeto_serv.Observaciones;

                if (_objeto_serv.Empleado != null && objeto_completo)
                    novedad_gral.TblEmpleados = ctrl_Empleados.Consultar(_objeto_serv.Empleado.Codigo);

                if (_objeto_serv.Concepto != null && objeto_completo)
                    novedad_gral.TblConceptosNom = ctrl_Conceptos.Consultar(_objeto_serv.Concepto.IdConcepto);

                return novedad_gral;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las novedades generales de los empleados
        /// </summary>
        /// <param name="ano">ano</param>
        /// <param name="periodo">periodo</param>
        /// <param name="concepto">concepto</param>
        /// <param name="empleado">empleado</param>
        /// <param name="sucursal">sucursal</param>
        /// <param name="centro_costo">centro_costo</param>
        /// <param name="subcentro_costo">subcentro_costo</param>
        /// <returns>Lista de las novedades generales de los empleados</returns>
        public List<TblNovedadesG> ConsultarLista(string ano, string periodo, string concepto, string empleado, string sucursal, string centro_costo, string subcentro_costo)
        {
            try
            {
                short id_ano = -1;
                short.TryParse(ano, out id_ano);

                short id_periodo = -1;
                short.TryParse(periodo, out id_periodo);

                var novedades = (from novedad in context.TblNovedadesG
                                where (novedad.IntAno == id_ano || ano.Equals("*"))
                                && (novedad.IntPeriodo == id_periodo || periodo.Equals("*"))
                                && (novedad.StrConcepto.Equals(concepto) || concepto.Equals("*"))
                                && (novedad.StrEmpleado.Equals(empleado) || empleado.Equals("*"))
                                && (novedad.StrSucursal.Equals(sucursal) || sucursal.Equals("*"))
                                && (novedad.StrCCosto.Equals(centro_costo) || centro_costo.Equals("*"))
                                && (novedad.StrSubCCosto.Equals(subcentro_costo) || subcentro_costo.Equals("*"))
                                orderby novedad.StrEmpleado
                                select novedad).ToList();

                return novedades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
