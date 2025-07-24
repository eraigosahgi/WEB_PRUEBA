using HGICtrlGeneral;
using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerAcess;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using static HGIData.ControllerAcess.Conexion_Dat;

namespace HGIWebApi.Controllers.HGIServiciosWeb
{
    public class Ctrl_ValidacionesAplicativo : BaseObject<TblRegistro>
    {

        #region Constructores 

        public Ctrl_ValidacionesAplicativo(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        public static RespuestaLicenciamiento Licenciamiento(string codigo_compania = "", short codigo_empresa = 1)
        {
            RespuestaLicenciamiento respuesta_licencia = new RespuestaLicenciamiento();
            DatosCompania datos_cia_dat = new DatosCompania();
            try
            {
                //Obtiene compañías del .dat
                Conexion_Dat clase_dat = new Conexion_Dat();
                datos_cia_dat = clase_dat.ConsultarCompaniasDat(codigo_compania).FirstOrDefault();

                ModeloAutenticacion modelo_autenticacion = new ModeloAutenticacion(datos_cia_dat.StrNit, datos_cia_dat.StrServidor, datos_cia_dat.StrBaseDatos, "Hgi", "Hgi", 1, 3, "Hgi");

                //Obtiene Registro de producto
                DatosPrograma datos_programa = clase_dat.ValidarRegistroPrograma(datos_cia_dat.StrIdCompania, CodigosAplicativo.HGInetServiciosWeb.GetHashCode().ToString(), datos_cia_dat.StrNit);

                if (!datos_programa.VerificacionValida)
                {
                    respuesta_licencia = ObtenerLicencia(datos_cia_dat, modelo_autenticacion);

                    if (!datos_programa.ProgramaExiste)
                        clase_dat.InsertRowAccess(respuesta_licencia, datos_cia_dat.StrIdCompania);
                    else
                        clase_dat.UpdateValidacion(respuesta_licencia, datos_cia_dat.StrIdCompania);
                }
                else
                {
                    respuesta_licencia = ConvertirPrograma(datos_cia_dat, datos_programa, codigo_empresa);
                }

                //Validar versión del aplicativo.
                Ctrl_Registro clase_registro = new Ctrl_Registro(modelo_autenticacion);
                TblRegistro datos_registro = clase_registro.Consultar().FirstOrDefault();
                respuesta_licencia.VersionERP = datos_registro.IntVersionBd;

                if (!datos_registro.IntVersionBd.Substring(0, 5).Equals(RecursosHGIServiciosWeb.Version_Codigo.Substring(0, 5)))
                    throw new ApplicationException("El aplicativo HGI Servicios Web no es compatible con la versión actual de HGI ERP");

            }
            catch (Exception exception)
            {
                string mensaje = string.Format("Error en la validación de la licencia de uso del producto - {0}", exception.Message);
                Cl_RegistroLog.EscribirLog(new Exception(mensaje), MensajeCategoria.Dat, MensajeTipo.Error, MensajeAccion.consulta);
                respuesta_licencia.Notificacion = new Notificacion();
                respuesta_licencia.Notificacion.Mensaje = mensaje;
            }

            respuesta_licencia.CompaniaCodigo = datos_cia_dat.StrIdCompania;
            respuesta_licencia.CompaniaDescripcion = datos_cia_dat.StrCompania;

            return respuesta_licencia;
        }


        public static RespuestaLicenciamiento ObtenerLicencia(DatosCompania datos_cia_dat, ModeloAutenticacion modelo_autenticacion)
        {
            try
            {
                RespuestaLicenciamiento respuesta_licencia = new RespuestaLicenciamiento();

                Peticion objeto_peticion = new Peticion();
                objeto_peticion.CodigoAplicativo = CodigosAplicativo.HGInetServiciosWeb.GetHashCode().ToString();
                objeto_peticion.IdentificacionEmpresa = datos_cia_dat.StrNit;

                ValidarLicencia objeto_licencia = new ValidarLicencia();
                objeto_licencia.CodigoAplicativo = CodigosAplicativo.HGInetServiciosWeb.GetHashCode().ToString();
                objeto_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                objeto_licencia.IdentificacionEmpresa = datos_cia_dat.StrNit;
                objeto_licencia.Version = RecursosHGIServiciosWeb.Version_Codigo;
                objeto_licencia.CodigoCompania = datos_cia_dat.StrIdCompania;
                objeto_licencia.CodigoLicencia = datos_cia_dat.IntCodLicencia.ToString();
                objeto_licencia.BaseDatos = datos_cia_dat.StrBaseDatos;
                objeto_licencia.Servidor = datos_cia_dat.StrServidor;

                Ctrl_Compania clase_cia = new Ctrl_Compania(modelo_autenticacion);
                TblParametrosCia datos_cia = clase_cia.Consultar();

                if (datos_cia == null)
                    throw new ApplicationException("No se encontraron los parámetros de la compañía");

                if (string.IsNullOrWhiteSpace(datos_cia.StrUrlPlataformaServicios))
                    throw new ApplicationException(string.Format("No se encontró una url configurada para plataforma de servicios en los parametros de la compañía {0}-{1}.", datos_cia_dat.StrIdCompania, datos_cia_dat.StrCompania));

                Cl_ValidacionesLicencia clase_licenciamiento = new Cl_ValidacionesLicencia();
                respuesta_licencia = clase_licenciamiento.ValidarLicencia(objeto_peticion, objeto_licencia, datos_cia.StrUrlPlataformaServicios);

                if (respuesta_licencia.Notificacion != null)
                    throw new ApplicationException(respuesta_licencia.Notificacion.Mensaje);

                return respuesta_licencia;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static RespuestaLicenciamiento ConvertirPrograma(DatosCompania datos_cia_dat, DatosPrograma datos_programa, short codigo_empresa)
        {
            try
            {
                RespuestaLicenciamiento respuesta_licencia = new RespuestaLicenciamiento();
                respuesta_licencia.IdentificacionEmpresa = datos_cia_dat.StrNit;
                respuesta_licencia.CodigoAplicativo = datos_programa.IdAplicacion.ToString();
                respuesta_licencia.EdicionAplicativo = datos_programa.IdEdicion;

                respuesta_licencia.DatosAdicionales = new InformacionAdicional();

                respuesta_licencia.DatosAdicionales.LicenciaValida = true;
                respuesta_licencia.DatosAdicionales.SerialAplicativo = datos_programa.StrSerialAplicacion;
                respuesta_licencia.DatosAdicionales.DescripcionAplicativo = Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(datos_programa.IdAplicacion));
                respuesta_licencia.DatosAdicionales.DescripcionEdicion = Cl_Version.ObtenerNombreEdicion(datos_programa.IdEdicion);
                respuesta_licencia.DatosAdicionales.NumeroCompaniasApp = datos_programa.intNroCompanias;
                respuesta_licencia.DatosAdicionales.NumeroEmpresasApp = datos_programa.intNroEmpresas;
                respuesta_licencia.DatosAdicionales.NumeroAccesosApp = datos_programa.IntNroConexiones;
                respuesta_licencia.DatosAdicionales.CodigoEmpresa = codigo_empresa;
                respuesta_licencia.DatosAdicionales.InfoServidor = new InformacionServidor();
                respuesta_licencia.DatosAdicionales.InfoServidor.BaseDatos = datos_cia_dat.StrBaseDatos;
                respuesta_licencia.DatosAdicionales.InfoServidor.Servidor = datos_cia_dat.StrServidor;

                return respuesta_licencia;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la versión del ERP
        /// </summary>
        /// <returns></returns>
        public ValidacionesAplicativo Obtener()
        {
            ValidacionesAplicativo _registro = (from registro in context.TblRegistro
                                                select new ValidacionesAplicativo
                                                {
                                                    Nombre = registro.StrNombre,
                                                    Estado = registro.IntEstado,
                                                    Ruta = registro.StrRutaC,
                                                    Version = registro.IntVersionBd,
                                                    ValAud = registro.IntValAud
                                                }).FirstOrDefault();
            return _registro;
        }

        #endregion

    }
}