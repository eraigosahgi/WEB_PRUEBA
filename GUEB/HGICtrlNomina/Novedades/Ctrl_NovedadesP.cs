using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Localizacion;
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

    public class Ctrl_NovedadesP : BaseObject<TblNovedadesP>
    {

        #region Constructores 

        public Ctrl_NovedadesP(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblNovedadesP> ConsultarPorEmpleado(string empleado)
        {
            context.Configuration.LazyLoadingEnabled = false;

            List<TblNovedadesP> lista_novedades = new List<TblNovedadesP>();


            lista_novedades = (from item in context.TblNovedadesP.AsNoTracking()
                               where item.StrEmpleado == empleado
                               && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
                               && item.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
                               select item).ToList();

            return lista_novedades;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblNovedadesP> ConsultarPorConcepto(string concepto)
        {
            context.Configuration.LazyLoadingEnabled = false;

            List<TblNovedadesP> lista_novedades = new List<TblNovedadesP>();


            lista_novedades = (from item in context.TblNovedadesP.AsNoTracking()
                               where item.StrConcepto == concepto
                               && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
                               && item.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
                               select item).ToList();

            return lista_novedades;
        }

        /// <summary>
        /// Obtener una novedad en el periodo
        /// </summary>
        /// <param name="idseguridad">Id de Seguridad</param>
        /// <returns>TblNovedadesP</returns>
        public TblNovedadesP Consultar(Guid idseguridad)
        {
            context.Configuration.LazyLoadingEnabled = false;

            var novedad = (from item in context.TblNovedadesP.AsNoTracking()
                           where item.IdSeguridad == idseguridad
                           select item).FirstOrDefault();

            return novedad;
        }

        #endregion


        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblNovedadesP Insertar(TblNovedadesP objeto)
        {
            TblNovedadesP objeto_retorno = null;
            //objeto_retorno = Convertir(objeto);


            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.DatFecha = new DateTime(1900, 1, 1, 0, 0, 0, 0);
                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto.IntAno = autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;
                objeto.IntNomina = 1;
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

        #endregion


        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblNovedadesP Actualizar(TblNovedadesP objeto)
        {
            TblNovedadesP objeto_retorno = new TblNovedadesP();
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
                objeto_retorno.StrEmpleado = objeto.StrEmpleado;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.IntHoras = objeto.IntHoras;
                objeto_retorno.DatFechaInicial = objeto.DatFechaInicial;
                objeto_retorno.DatFechaFinal = objeto.DatFechaFinal;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;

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
        public TblNovedadesP Eliminar(TblNovedadesP objeto)
        {
            TblNovedadesP objeto_retorno = null;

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

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Inserta novedades del período en la base de datos
        /// </summary>
        /// <param name="novedades">datos de las novedades del período</param>
        /// <returns>datos de las novedades del período creadas</returns>       
        public List<Novedad> Agregar(List<Novedad> novedades)
        {
            try
            {
                foreach (var item in novedades)
                {
                    try
                    {
                        if (item.Empleado != null)
                            item.CodigoEmpleado = item.Empleado.Codigo;

                        if (item.Concepto != null)
                            item.CodigoConcepto = item.Concepto.IdConcepto;

                        TblNovedadesP novedades_grales = Agregar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return novedades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega las novedades a la tabla
        /// </summary>
        /// <param name="novedad">novedad</param>
        /// <returns>Novedades agregadas en la tabla</returns>
        public TblNovedadesP Agregar(Novedad novedad)
        {
            try
            {
                // valida si el objeto empleado viene con datos y asigna el código del mismo al objeto principal
                if (novedad.Empleado != null && string.IsNullOrWhiteSpace(novedad.CodigoEmpleado))
                    novedad.CodigoEmpleado = novedad.Empleado.Codigo;

                // valida si el objeto concepto viene con datos y asigna el id del mismo al objeto principal
                if (novedad.Concepto != null && string.IsNullOrWhiteSpace(novedad.CodigoConcepto))
                    novedad.CodigoConcepto = novedad.Concepto.IdConcepto;

                // valida los datos de la novedad del período
                novedad = Validar(novedad, Crud.Insertar);

                // convertir el objeto a base de datos
                TblNovedadesP novedad_periodo = ConvertirWS(novedad, true);

                // inserta el registro en la base de datos
                this.Add(novedad_periodo);

                return novedad_periodo;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza las novedades del período en la base de datos
        /// </summary>
        /// <param name="novedades">novedades</param>
        /// <returns>Lista novedades del período actualizadas</returns>
        public List<Novedad> Actualizar(List<Novedad> novedades)
        {
            try
            {
                foreach (var item in novedades)
                {
                    try
                    {
                        if (item.Empleado != null)
                            item.CodigoEmpleado = item.Empleado.Codigo;

                        if (item.Concepto != null)
                            item.CodigoConcepto = item.Concepto.IdConcepto;

                        TblNovedadesP novedades_grales = Actualizar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return novedades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza la novedad del período en la base de datos
        /// </summary>
        /// <param name="novedad"></param>
        /// <returns>Novedad del período actualizada</returns>
        public TblNovedadesP Actualizar(Novedad novedad)
        {
            try
            {
                // valida que el objeto no contenga error
                if (novedad.Error != null)
                    return Convertir(novedad, false);

                // valida si el objeto empleado viene con datos y asigna el código del mismo al objeto principal
                if (novedad.Empleado != null && string.IsNullOrWhiteSpace(novedad.CodigoEmpleado))
                    novedad.CodigoEmpleado = novedad.Empleado.Codigo;

                // valida si el objeto concepto viene con datos y asigna el id del mismo al objeto principal
                if (novedad.Concepto != null && string.IsNullOrWhiteSpace(novedad.CodigoConcepto))
                    novedad.CodigoConcepto = novedad.Concepto.IdConcepto;

                // valida los datos de la novedad del período
                novedad = Validar(novedad, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblNovedadesP novedad_periodo = ConvertirWS(novedad, false);

                // actualiza la novedad del período en la base de datos
                this.Edit(novedad_periodo);

                return novedad_periodo;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las lista de las novedades del período de los empleados
        /// </summary>
        /// <param name="ano"></param>
        /// <param name="periodo"></param>
        /// <param name="concepto"></param>
        /// <param name="empleado"></param>
        /// <param name="sucursal"></param>
        /// <param name="centro_costo"></param>
        /// <param name="subcentro_costo"></param>
        /// <returns>Lista de las novedades del período de los empleados</returns>
        public List<TblNovedadesP> ConsultarLista(string ano, string periodo, string concepto, string empleado, string sucursal, string centro_costo, string subcentro_costo)
        {
            try
            {
                short id_ano = -1;
                short.TryParse(ano, out id_ano);

                short id_periodo = -1;
                short.TryParse(periodo, out id_periodo);

                var novedades = (from novedad in context.TblNovedadesP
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

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Validar la información de la novedad general
        /// </summary>
        /// <param name="novedad">datos de la novedad general</param>
        /// <param name="operacion">indica el tipo de operación en base de datos</param>
        public Novedad Validar(Novedad novedad, Crud operacion)
        {
            // valida el objeto recibido
            if (novedad == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "novedad", "Novedad"));

            // valida si el período esta abierto (0)
            Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);

            if (_calendario.PeriodoGuardado(autenticacion.App_Parametros.UsuarioCodigoEmpresa, novedad.Ano, novedad.Periodo, (short)ConexionDatosHGInet.HGInet.Version.ObtenerIdAplicacion("HGInet Nómina")))
                throw new ApplicationException(string.Format("El período {0} de {1} se encuentra guardado; el registro no se creó.", novedad.Periodo, novedad.Ano));

            // valida la existencia y estado del empleado
            //Ctrl_Empleados _empleado = new Ctrl_Empleados(autenticacion);            
            //_empleado.ValidarExistenciaEmpleados(new string[] { "StrIdEmpleado", "IntEstado" }, new object[] { novedad.CodigoEmpleado, 1 }, true);
            Ctrl_Empleados _empleado = new Ctrl_Empleados(autenticacion);
            _empleado.ValidarExistenciaEmpleado(novedad.CodigoEmpleado, 1);

            // valida la existencia del concepto
            Ctrl_Conceptos _concepto = new Ctrl_Conceptos(autenticacion);
            // _concepto.ValidarExistenciaConcepto<TblConceptosNom>(new string[] { "StrIdConcepto" }, new object[] { novedad.CodigoConcepto }, true);
            _concepto.ValidarExistenciaConcepto(novedad.CodigoConcepto);

            // valida la existencia del contrato del empleado            
            // valida la existencia del documento de la novedad
            // valida la existencia de la sucursal
            Ctrl_Sucursales ctrl_Sucursales = new Ctrl_Sucursales(autenticacion);
            ctrl_Sucursales.ValidarExistenciaSucursales(novedad.Sucursal);

            // valida la existencia del centro de costo
            Ctrl_CentrosCostos ctrl_CentrosCostos = new Ctrl_CentrosCostos(autenticacion);
            ctrl_CentrosCostos.ValidarExistenciaCentroCosto(novedad.CentroCosto);

            // valida la existencia del subcentro de costo
            Ctrl_SubcentrosCostos ctrl_SubcentrosCostos = new Ctrl_SubcentrosCostos(autenticacion);
            ctrl_SubcentrosCostos.ValidarExistenciaSubcentrosCostos(novedad.SubcentroCosto);

            return novedad;
        }

        #endregion

        #region Convertir
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblNovedadesP">objeto de base de datos</param>
        /// <returns type="Novedad">objeto de servicios</returns>
        public Novedad Convertir(TblNovedadesP _objeto, bool objeto_completo = false)
        {
            try
            {
                if (_objeto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto", "TblNovedadesP"));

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
                novedad.Tipo = "Período";

                if (!string.IsNullOrWhiteSpace(_objeto.StrEmpleado) && objeto_completo)
                    novedad.Empleado = new_empleados.Convertir(ctrl_Empleados.Consultar(_objeto.StrEmpleado));

                if (!string.IsNullOrWhiteSpace(_objeto.StrConcepto) && objeto_completo)
                    novedad.Concepto = conceptos.Convertir(ctrl_Conceptos.Consultar(_objeto.StrConcepto));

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
        /// <returns type="TblNovedadesP">objeto de base de datos</returns>
        public TblNovedadesP Convertir(Novedad _objeto_serv, bool objeto_completo = false)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "Novedad"));

                TblNovedadesP novedad_periodo = new TblNovedadesP();
                Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(autenticacion);
                Ctrl_Conceptos ctrl_Conceptos = new Ctrl_Conceptos(autenticacion);

                novedad_periodo.IntAno = _objeto_serv.Ano;
                novedad_periodo.IntPeriodo = _objeto_serv.Periodo;
                novedad_periodo.StrEmpleado = _objeto_serv.CodigoEmpleado;
                novedad_periodo.IntContrato = _objeto_serv.Contrato;
                novedad_periodo.StrConcepto = _objeto_serv.CodigoConcepto;
                novedad_periodo.IntDocumento = _objeto_serv.Documento;
                novedad_periodo.DatFecha = _objeto_serv.Fecha;
                novedad_periodo.StrSucursal = _objeto_serv.Sucursal;
                novedad_periodo.StrCCosto = _objeto_serv.CentroCosto;
                novedad_periodo.StrSubCCosto = _objeto_serv.SubcentroCosto;
                novedad_periodo.IntHorasW = _objeto_serv.HorasW;
                novedad_periodo.IntHoras = _objeto_serv.Horas;
                novedad_periodo.IntValor = _objeto_serv.Valor;
                novedad_periodo.IntAcu = _objeto_serv.Acumula;
                novedad_periodo.IntOrigen = _objeto_serv.Origen;
                novedad_periodo.StrObservaciones = _objeto_serv.Observaciones;

                if (_objeto_serv.Empleado != null && objeto_completo)
                    novedad_periodo.TblEmpleados = ctrl_Empleados.Consultar(_objeto_serv.Empleado.Codigo);

                if (_objeto_serv.Concepto != null && objeto_completo)
                    novedad_periodo.TblConceptosNom = ctrl_Conceptos.Consultar(_objeto_serv.Concepto.IdConcepto);

                return novedad_periodo;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Convertir Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Convierte el objeto con sus diferentes tablas en el mismo contexto
        /// para evitar el error An entity object cannot be referenced by multiple instances of IEntityChangeTracker.
        /// </summary>
        /// <param name="novedad">novedad</param>
        /// <param name="objeto_completo">objeto_completo</param>
        /// <returns>Datos agregados en la tabla</returns>
        public TblNovedadesP ConvertirWS(Novedad novedad, bool objeto_completo = false)
        {
            if (novedad == null)
                throw new ArgumentException("La novedad es obligatoria.");

            short empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            // Consultar entidades relacionadas usando el contexto actual
            var empleado = this.context.TblEmpleados
                .FirstOrDefault(e => e.StrIdEmpleado == novedad.CodigoEmpleado);

            var concepto = this.context.TblConceptosNom
                .FirstOrDefault(c => c.StrIdConcepto == novedad.CodigoConcepto);

            var calendario = this.context.TblCalendarioNom
                .FirstOrDefault(c =>
                    c.IntAno == novedad.Ano &&
                    c.IntPeriodo == novedad.Periodo &&
                    c.IntEmpresa == empresa);

            // Hacer Attach si existen
            if (empleado != null) this.context.Set<TblEmpleados>().Attach(empleado);
            if (concepto != null) this.context.Set<TblConceptosNom>().Attach(concepto);
            if (calendario != null) this.context.Set<TblCalendarioNom>().Attach(calendario);

            // Crear la entidad
            var entidad = new TblNovedadesP
            {
                IntEmpresa = empresa,
                IntAno = novedad.Ano,
                IntPeriodo = novedad.Periodo,
                StrEmpleado = novedad.CodigoEmpleado,
                IntContrato = novedad.Contrato,
                StrConcepto = novedad.CodigoConcepto,
                IntDocumento = novedad.Documento,
                DatFecha = novedad.Fecha,
                DatFechaInicial = calendario?.DatFechaInicial ?? novedad.Fecha,
                DatFechaFinal = calendario?.DatFechaFinal ?? novedad.Fecha.AddDays(5),
                StrSucursal = novedad.Sucursal,
                StrCCosto = novedad.CentroCosto,
                StrSubCCosto = novedad.SubcentroCosto,
                IntHorasW = novedad.HorasW,
                IntHoras = novedad.Horas,
                IntValor = novedad.Valor,
                IntAcu = novedad.Acumula,
                IntOrigen = novedad.Origen,
                StrObservaciones = novedad.Observaciones,
                IntProceso = 0,
                IdSeguridad = Guid.NewGuid(),

                TblEmpleados = objeto_completo ? empleado : null,
                TblConceptosNom = objeto_completo ? concepto : null,
                TblCalendarioNom = objeto_completo ? calendario : null
            };

            return entidad;
        }

        #endregion

        #endregion

    }
}

