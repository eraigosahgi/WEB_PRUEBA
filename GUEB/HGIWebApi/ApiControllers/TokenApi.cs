using FworkHgi;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Usuarios;
using HGICtrlGeneral.Utilitarios;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using WebApi.Jwt;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{

    public class TokenApiController : ApiController
    {

        #region Crear Cliente
        [AllowAnonymous]
        [HttpPost]
        [Route("Api/CrearClienteNuevo")]
        public HttpResponseMessage CrearClienteNuevo(TblEmpresas empresa, string nombre_db, string edicion, bool enviar_correo = true)
        {
            try
            {

                Utilitario.Almacenar("CrearClienteNuevo", empresa.StrNit);

                //string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
                string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
                Utilitario.Almacenar("CrearClienteNuevo reporte_bd_servidor: " + reporte_bd_servidor, empresa.StrNit);

                string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
                Utilitario.Almacenar("CrearClienteNuevo reporte_bd_usuario: " + reporte_bd_usuario, empresa.StrNit);

                string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");
                Utilitario.Almacenar("CrearClienteNuevo reporte_bd_clave: " + reporte_bd_clave, empresa.StrNit);

                string ruta_modelo = Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_modelo");
                Utilitario.Almacenar("CrearClienteNuevo ruta_modelo: " + ruta_modelo, empresa.StrNit);

                string ruta_bases_datos = Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_bases_datos");
                Utilitario.Almacenar("CrearClienteNuevo ruta_bases_datos: " + ruta_bases_datos, empresa.StrNit);


                //string nombre_db = string.Format("{0}{1}", empresa.StrEmpresa.Substring(0, 1), empresa.StrNit);

                SqlConnection conexion = new SqlConnection(string.Format("Data Source={0};Initial Catalog=master;User ID={1};Password={2};MultipleActiveResultSets=True;Connect Timeout=100;Encrypt=False;Application Name=Happgi__;", reporte_bd_servidor, reporte_bd_usuario, reporte_bd_clave));
                Utilitario.Almacenar("CrearClienteNuevo conexion:" + conexion, empresa.StrNit);

                conexion.Open();
                Utilitario.Almacenar("CrearClienteNuevo Open:", empresa.StrNit);

                string sql_comprar_db = string.Format(@"SELECT * FROM sysdatabases WHERE (name = '{0}')", nombre_db);

                SqlCommand command = new SqlCommand(sql_comprar_db, conexion);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    Utilitario.Almacenar("CrearClienteNuevo reader.HasRows", empresa.StrNit);
                    while (reader.Read())
                    {
                        Utilitario.Almacenar("CrearClienteNuevo reader.Read base de datos existente", empresa.StrNit);
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, string.Format("Base de datos: {0}, ya existe", nombre_db));
                    }
                }

                string clave_admin = CrearClaveDinamica();
                Utilitario.Almacenar("CrearClienteNuevo clave_admin: " + clave_admin, empresa.StrNit);

                string resultado = string.Empty;
                Utilitario.Almacenar("CrearClienteNuevo resultado: " + resultado, empresa.StrNit);

                //Si esta marcada la opcion de notificar, entonces se crea el ambiente en segundo plano y se envia correo de una vez
                if (enviar_correo)
                {
                    resultado = string.Format("Hemos enviado un correo a la dirección: {0}, para continuar con el proceso.", empresa.StrMail);
                    Utilitario.Almacenar("CrearClienteNuevo enviar_correo: " + resultado, empresa.StrNit);

                }
                else
                {
                    //Se notifica al usuario que crea la empresa, los datos para que haga la prueba de ingreso.
                    resultado = string.Format("Cliente: {0} creado con éxito <br>  usuario:admin <br> clave:{1} ", empresa.StrEmpresa, clave_admin);
                    Utilitario.Almacenar("CrearClienteNuevo notificacion exito: " + resultado, empresa.StrNit);
                }

                Utilitario.Almacenar("CrearClienteNuevo CrearCliente", empresa.StrNit);
                bool crear = CrearCliente(empresa, nombre_db, clave_admin, edicion, enviar_correo);
                if (crear)
                {
                    PeticionServidor peticion = new PeticionServidor();
                    peticion.IdentificacionEmpresa = empresa.StrNit;
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(IdentificacionEmpresa): " + peticion.IdentificacionEmpresa, empresa.StrNit);

                    peticion.CodigoLicencia = "1";
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(CodigoLicencia): " + peticion.CodigoLicencia, empresa.StrNit);

                    peticion.CodigoCompania = "-1";
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(CodigoCompania): " + peticion.CodigoCompania, empresa.StrNit);

                    peticion.Servidor = reporte_bd_servidor;
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(Servidor): " + peticion.Servidor, empresa.StrNit);

                    peticion.BaseDatos = nombre_db;
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(BaseDatos): " + peticion.BaseDatos, empresa.StrNit);

                    peticion.NuevoRegistro = true;
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(NuevoRegistro): " + peticion.NuevoRegistro, empresa.StrNit);

                    peticion.UsuarioBD = reporte_bd_usuario;
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(UsuarioBD): " + peticion.UsuarioBD, empresa.StrNit);

                    peticion.ClaveBD = reporte_bd_clave;
                    Utilitario.Almacenar("CrearClienteNuevo Peticion(ClaveBD): " + peticion.ClaveBD, empresa.StrNit);

                    string RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
                    Utilitario.Almacenar("CrearClienteNuevo RutaPlataformaServicios: " + RutaPlataformaServicios, empresa.StrNit);


                    Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
                    string url_licencia = string.Empty;
                    //try
                    //{
                    url_licencia = clase_configuraciones.ObtenerUrl(RutaPlataformaServicios, AmbientesUrl.HappgiLicencia, 1);
                    //	url_licencia += "Api/ValidarRegistroServidor";
                    //	Utilitario.Almacenar("CrearClienteNuevo url_licencia: " + url_licencia, empresa.StrNit);

                    //}
                    //catch (Exception ex)
                    //{
                    //	Utilitario.Almacenar("Error CrearClienteNuevo url_licencia: " + ex, empresa.StrNit);
                    //	throw new ApplicationException("Error al consultar la url de licencia");
                    //}
                    try
                    {
                        //Aqui ya no vamos a registrar mas servidor ya que este servidor se va a registrar directamente en el portal de registro
                        url_licencia = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPortalLicenciamiento");
                        url_licencia += "Api/Servidor/RegistrarServidor";
                        Utilitario.Almacenar("CrearClienteNuevo URL RegistrarServidor " + url_licencia, empresa.StrNit);
                        RegistrarServidor(peticion, url_licencia);
                        Utilitario.Almacenar("CrearClienteNuevo RegistrarServidor", empresa.StrNit);

                    }
                    catch (Exception ex)
                    {
                        Utilitario.Almacenar("Error CrearClienteNuevo RegistrarServidor: " + ex.Message, empresa.StrNit);
                    }
                }

                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor", empresa.StrNit);
                InformacionServidor respuesta = new InformacionServidor();
                respuesta.BaseDatos = nombre_db;
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(BaseDatos): " + respuesta.BaseDatos, empresa.StrNit);

                respuesta.Servidor = reporte_bd_servidor;
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(Servidor): " + respuesta.Servidor, empresa.StrNit);

                respuesta.UsuarioBd = reporte_bd_usuario;
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(UsuarioBd): " + respuesta.UsuarioBd, empresa.StrNit);

                respuesta.ClaveBaseDatos = reporte_bd_clave;
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(ClaveBaseDatos): " + respuesta.ClaveBaseDatos, empresa.StrNit);

                respuesta.CodigoLicencia = "1";
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(CodigoLicencia): " + respuesta.CodigoLicencia, empresa.StrNit);

                respuesta.IdentificacionEmpresa = empresa.StrNit;
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(IdentificacionEmpresa): " + respuesta.IdentificacionEmpresa, empresa.StrNit);

                respuesta.Notificacion = new Notificacion(NotificacionCodigo.OK, new Exception(resultado));
                Utilitario.Almacenar("CrearClienteNuevo InformacionServidor(Notificacion): " + respuesta.Notificacion, empresa.StrNit);

                Utilitario.Almacenar("CrearClienteNuevo ok", empresa.StrNit);
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("Error en CrearClienteNuevo " + excepcion.Message, empresa.StrNit);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        /// <summary>
        ///  Crear cliente de manera Async
        /// </summary>
        /// <param name="empresa"></param>
        /// <param name="nombre_db"></param>
        /// <param name="clave_admin"></param>
        /// <param name="enviar_correo"></param>
        /// <returns></returns>
        public async Task TareaCrearCliente(TblEmpresas empresa, string nombre_db, string clave_admin, string edicion, bool enviar_correo = true)
        {
            try
            {
                var Tarea = TareaCrearClienteAsyn(empresa, nombre_db, clave_admin, edicion, enviar_correo);
                await Task.WhenAny(Tarea);
            }
            catch (Exception excepcion)
            {
                throw excepcion;
            }
        }

        /// <summary>
        /// Crear cliente de manera Async
        /// </summary>
        /// <param name="empresa"></param>
        /// <param name="nombre_db"></param>
        /// <param name="clave_admin"></param>
        /// <param name="enviar_correo"></param>
        /// <returns></returns>
        public async Task TareaCrearClienteAsyn(TblEmpresas empresa, string nombre_db, string clave_admin, string edicion, bool enviar_correo = true)
        {
            await Task.Factory.StartNew(() =>
            {
                try
                {
                    CrearCliente(empresa, nombre_db, clave_admin, edicion, enviar_correo);
                }
                catch (Exception excepcion)
                {
                    throw excepcion;
                }
            });

        }

        /// <summary>
        /// Crear cliente de manera sincronica
        /// </summary>
        /// <param name="empresa"></param>
        /// <param name="nombre_db"></param>
        /// <param name="clave_admin"></param>
        /// <param name="enviar_correo"></param>
        public bool CrearCliente(TblEmpresas empresa, string nombre_db, string clave_admin, string edicion, bool enviar_correo = true)
        {
            ///            
            Utilitario.Almacenar("CrearCliente antes de Restarurar", empresa.StrNit);
            Restarurar(nombre_db, edicion, empresa.StrNit);
            Utilitario.Almacenar("CrearCliente despues de Restarurar", empresa.StrNit);
            RespuestaLicenciaHappgi respuesta_licenciamiento = new RespuestaLicenciaHappgi();

            InformacionServidor InfoServidor = new InformacionServidor();

            InfoServidor.Servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
            Utilitario.Almacenar("CrearCliente InfoServidor (Servidor): " + InfoServidor.Servidor, empresa.StrNit);

            InfoServidor.BaseDatos = nombre_db;
            Utilitario.Almacenar("CrearCliente InfoServidor (BaseDatos): " + InfoServidor.BaseDatos, empresa.StrNit);

            InfoServidor.UsuarioBd = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
            Utilitario.Almacenar("CrearCliente InfoServidor (UsuarioBd): " + InfoServidor.UsuarioBd, empresa.StrNit);

            InfoServidor.ClaveBaseDatos = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");
            Utilitario.Almacenar("CrearCliente InfoServidor (ClaveBaseDatos): " + InfoServidor.ClaveBaseDatos, empresa.StrNit);


            List<Licencia> LicenciasRegistradas = new List<Licencia>();

            Licencia Licencia = new Licencia();
            Licencia.AplicacionCodigo = "23";
            Utilitario.Almacenar("CrearCliente Licencia (AplicacionCodigo): " + Licencia.AplicacionCodigo, empresa.StrNit);

            Licencia.EdicionAplicativo = 1;
            Utilitario.Almacenar("CrearCliente InfoServidor (EdicionAplicativo): " + Licencia.EdicionAplicativo, empresa.StrNit);

            Utilitario.Almacenar("CrearCliente LicenciasRegistradas antes de agregar Licencia", empresa.StrNit);
            LicenciasRegistradas.Add(Licencia);
            Utilitario.Almacenar("CrearCliente LicenciasRegistradas despues de agregar Licencia: " + LicenciasRegistradas, empresa.StrNit);

            respuesta_licenciamiento.LicenciasRegistradas = LicenciasRegistradas;
            Utilitario.Almacenar("CrearCliente respuesta_licenciamiento(LicenciasRegistradas): " + respuesta_licenciamiento.LicenciasRegistradas, empresa.StrNit);

            respuesta_licenciamiento.InfoServidor = InfoServidor;
            Utilitario.Almacenar("CrearCliente respuesta_licenciamiento(InfoServidor): " + respuesta_licenciamiento.InfoServidor, empresa.StrNit);


            HGIDataMigraciones.Migracion.ValidarCambios(empresa.StrNit, respuesta_licenciamiento.InfoServidor.Servidor, respuesta_licenciamiento.InfoServidor.BaseDatos, respuesta_licenciamiento.InfoServidor.UsuarioBd, respuesta_licenciamiento.InfoServidor.ClaveBaseDatos, Convert.ToInt32(respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault().AplicacionCodigo), respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault().EdicionAplicativo, empresa.StrMail);
            Utilitario.Almacenar("CrearCliente despues de validar cambios Migracion", empresa.StrNit);

            ModeloAutenticacion authentication = new ModeloAutenticacion(respuesta_licenciamiento.TerceroIdentificacion, respuesta_licenciamiento.InfoServidor.Servidor, respuesta_licenciamiento.InfoServidor.BaseDatos, respuesta_licenciamiento.InfoServidor.UsuarioBd, respuesta_licenciamiento.InfoServidor.ClaveBaseDatos, Convert.ToInt32(Licencia.AplicacionCodigo), Licencia.EdicionAplicativo, "admin", MotorBd.Sql, true, respuesta_licenciamiento.IP);

            string RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
            Utilitario.Almacenar("CrearCliente RutaPlataformaServicios: " + RutaPlataformaServicios, empresa.StrNit);

            AutenticacionParametros autenticacion_parametros = new AutenticacionParametros();
            autenticacion_parametros.RutaPlataformaServicios = RutaPlataformaServicios;

            authentication.App_Parametros = autenticacion_parametros;

            Ctrl_Usuarios _ctrl = new Ctrl_Usuarios(authentication);

            Utilitario.Almacenar("CrearCliente Antes de ConfiguracionInicial", empresa.StrNit);
            ConfiguracionInicial(respuesta_licenciamiento, empresa, "admin", clave_admin, edicion, authentication);
            Utilitario.Almacenar("CrearCliente Despues de ConfiguracionInicial", empresa.StrNit);


            if (enviar_correo)
            {
                Utilitario.Almacenar("CrearCliente enviar_correo", empresa.StrNit);
                string RutaPlataformaWeb = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaSitioWeb");
                Utilitario.Almacenar("CrearCliente RutaPlataformaWeb: " + RutaPlataformaWeb, empresa.StrNit);

                string MailDefectoApp = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");
                Utilitario.Almacenar("CrearCliente MailDefectoApp: " + MailDefectoApp, empresa.StrNit);

                _ctrl.CorreoBienvenida(empresa.StrNit, "admin", RutaPlataformaWeb, MailDefectoApp, clave_admin);
                Utilitario.Almacenar("CrearCliente CorreoBienvenida", empresa.StrNit);

            }

            Utilitario.Almacenar("CrearCliente finaliza retorna true", empresa.StrNit);
            return true;
        }


        public void Restarurar(string nombre_db, string edicion, string nit)
        {
            try
            {

                Utilitario.Almacenar("Restarurar Incia proceso", nit);

                string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
                Utilitario.Almacenar("Restarurar reporte_empresa_identificacion: " + reporte_empresa_identificacion, nit);

                string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
                Utilitario.Almacenar("Restarurar reporte_bd_servidor: " + reporte_bd_servidor, nit);

                string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
                Utilitario.Almacenar("Restarurar reporte_bd_usuario: " + reporte_bd_usuario, nit);

                string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");
                Utilitario.Almacenar("Restarurar reporte_bd_clave: " + reporte_bd_clave, nit);

                string ruta_modelo = Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_modelo");
                Utilitario.Almacenar("Restarurar ruta_modelo: " + ruta_modelo, nit);


                if (edicion == "2")
                {
                    //Happgi Plus
                    ruta_modelo += @"\ModeloHappgi.bak";
                    Utilitario.Almacenar("Restarurar edicion happgi plus ruta_modelo: " + ruta_modelo, nit);
                }
                else
                {
                    //Happgi Lite
                    ruta_modelo += @"\ModeloHappgiLite.bak";
                    Utilitario.Almacenar("Restarurar edicion happgi lite ruta_modelo: " + ruta_modelo, nit);
                }

                string ruta_bases_datos = Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_bases_datos");
                Utilitario.Almacenar("Restarurar ruta_bases_datos: " + ruta_bases_datos, nit);

                string nombre_logical_name_data = "";
                string nombre_logical_name_log = "";

                SqlConnection conexion = new SqlConnection(string.Format("Data Source={0};Initial Catalog=master;User ID={1};Password={2};MultipleActiveResultSets=True;Connect Timeout=100;Encrypt=False;Application Name=Happgi__;", reporte_bd_servidor, reporte_bd_usuario, reporte_bd_clave));
                Utilitario.Almacenar("Restarurar conexion: " + conexion, nit);

                conexion.Open();
                Utilitario.Almacenar("Restarurar Conexion open", nit);

                string sql = string.Format(@"RESTORE FILELISTONLY FROM DISK = '{0}'
                           WITH  FILE = 1", ruta_modelo);
                SqlCommand command = new SqlCommand(sql, conexion);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ///Nombre del archivo de datos
                        if (reader.GetString(2) == "D")
                        {
                            nombre_logical_name_data = reader.GetString(0);
                            Utilitario.Almacenar("Restarurar nombre_logical_name_data: " + nombre_logical_name_data, nit);

                        }
                        ///Nombre del archivo de log
                        if (reader.GetString(2) == "L")
                        {
                            nombre_logical_name_log = reader.GetString(0);
                            Utilitario.Almacenar("Restarurar nombre_logical_name_log: " + nombre_logical_name_log, nit);

                        }
                    }
                }


                string sql_restore = string.Format(@"Restore DATABASE [{0}]
                                    from DISK = N'{1}'
                                    WITH  FILE = 1
                                    , MOVE N'{2}' TO N'{3}{0}.Mdf'
                                    , MOVE N'{4}' TO N'{3}{0}.Ldf'
                                    ,NOUNLOAD
                                    ,REPLACE
                                    ,STATS = 10", nombre_db, ruta_modelo, nombre_logical_name_data, ruta_bases_datos, nombre_logical_name_log);

                command = new SqlCommand(sql_restore, conexion);
                command.ExecuteNonQuery();

                sql_restore = string.Format(@"ALTER DATABASE {0} MODIFY FILE (NAME=N'{1}', NEWNAME=N'{0}_Data')", nombre_db, nombre_logical_name_data);

                command = new SqlCommand(sql_restore, conexion);
                command.ExecuteNonQuery();

                sql_restore = string.Format(@"ALTER DATABASE {0} MODIFY FILE (NAME=N'{1}', NEWNAME=N'{0}_Log')", nombre_db, nombre_logical_name_log);

                command = new SqlCommand(sql_restore, conexion);
                command.ExecuteNonQuery();


                conexion.Close();
                Utilitario.Almacenar("Restarurar Conexion close", nit);

            }
            catch (Exception ex)
            {
                Utilitario.Almacenar("Error en Restarurar " + ex.Message, nit);
                throw ex;
            }
        }

        /// <summary>
        /// Crea la configuracion Inicial del usuario
        /// </summary>
        /// <returns></returns>
        public bool ConfiguracionInicial(RespuestaLicenciaHappgi respuesta_licencia_happgi, TblEmpresas empresa, string usuario_login, string ClaveAdmin, string edicion, ModeloAutenticacion autenticacion)
        {
            Utilitario.Almacenar("ConfiguracionInicial Inicio", empresa.StrNit);

            string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
            string archivo_ayuda = string.Empty;
            string sql_script = string.Empty;
            try
            {
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas Empresa_Base = new TblEmpresas();
                Empresa_Base = _empresa.Consultar().FirstOrDefault();
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base: " + Empresa_Base, empresa.StrNit);

                Empresa_Base.IdSeguridad = Guid.NewGuid();
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (IdSeguridad): " + Empresa_Base.IdSeguridad, empresa.StrNit);

                Empresa_Base.StrNit = empresa.StrNit;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrNit): " + Empresa_Base.StrNit, empresa.StrNit);

                Empresa_Base.StrDV = empresa.StrDV;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrDV): " + Empresa_Base.StrDV, empresa.StrNit);

                Empresa_Base.StrEmpresa = empresa.StrEmpresa;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrEmpresa): " + Empresa_Base.StrEmpresa, empresa.StrNit);

                Empresa_Base.StrTipoId = empresa.StrTipoId;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrTipoId): " + Empresa_Base.StrTipoId, empresa.StrNit);

                Empresa_Base.StrMail = empresa.StrMail;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrMail): " + Empresa_Base.StrMail, empresa.StrNit);

                Empresa_Base.StrDireccion = empresa.StrDireccion;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrDireccion): " + Empresa_Base.StrDireccion, empresa.StrNit);

                Empresa_Base.StrTelefono = empresa.StrTelefono;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (StrTelefono): " + Empresa_Base.StrTelefono, empresa.StrNit);

                Empresa_Base.IntTipoPersona = empresa.IntTipoPersona;
                Utilitario.Almacenar("ConfiguracionInicial Empresa_Base (IntTipoPersona): " + Empresa_Base.IntTipoPersona, empresa.StrNit);

                Utilitario.Almacenar("ConfiguracionInicial Empresa antes de actualizar", empresa.StrNit);
                _empresa.Actualizar(Empresa_Base);
                Utilitario.Almacenar("ConfiguracionInicial Empresa despues de actualizar: " + _empresa, empresa.StrNit);

                Ctrl_Registro _registro = new Ctrl_Registro(autenticacion);
                TblRegistro registro = _registro.Consultar().FirstOrDefault();

                registro.StrNit = empresa.StrNit;
                Utilitario.Almacenar("ConfiguracionInicial registro (StrNit): " + registro.StrNit, empresa.StrNit);

                Utilitario.Almacenar("ConfiguracionInicial Registro antes de actualizar", empresa.StrNit);
                _registro.Actualizar(registro);
                Utilitario.Almacenar("ConfiguracionInicial Registro despues de actualizar: " + _registro, empresa.StrNit);

                //Actualizar Periodo Administrativo Luego se debe mirar las validaciones para nomina y contable
                if (Convert.ToInt32(respuesta_licencia_happgi.LicenciasRegistradas[0].AplicacionCodigo) == 23)
                {
                    Ctrl_Calendario _ctrl = new Ctrl_Calendario(autenticacion);
                    TblCalendarioAdm CalendarioAdm = new TblCalendarioAdm();
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm", empresa.StrNit);

                    CalendarioAdm.IntAno = Convert.ToInt16(DateTime.Now.Year);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IntAno): " + CalendarioAdm.IntAno, empresa.StrNit);

                    CalendarioAdm.IntMes = Convert.ToInt16(DateTime.Now.Month);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IntMes): " + CalendarioAdm.IntMes, empresa.StrNit);

                    CalendarioAdm.IntPeriodo = Convert.ToInt16(DateTime.Now.Month);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IntPeriodo): " + CalendarioAdm.IntPeriodo, empresa.StrNit);

                    CalendarioAdm.DatFechaInicial = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(DatFechaInicial): " + CalendarioAdm.DatFechaInicial, empresa.StrNit);

                    CalendarioAdm.DatFechaFinal = CalendarioAdm.DatFechaInicial.Value.AddMonths(1).AddDays(-1);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(DatFechaFinal): " + CalendarioAdm.DatFechaFinal, empresa.StrNit);

                    CalendarioAdm.IdSeguridad = Guid.NewGuid();
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IdSeguridad): " + CalendarioAdm.IdSeguridad, empresa.StrNit);

                    Utilitario.Almacenar("ConfiguracionInicial antes de agregar CalendarioAdm", empresa.StrNit);
                    _ctrl.Add(CalendarioAdm);
                    Utilitario.Almacenar("ConfiguracionInicial despues de agregar CalendarioAdm", empresa.StrNit);


                    Ctrl_CalendarioNom ctrl_calendario_nom = new Ctrl_CalendarioNom(autenticacion);
                    TblCalendarioNom CalendarioNom = new TblCalendarioNom();
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioNom", empresa.StrNit);

                    CalendarioNom.IntAno = Convert.ToInt16(DateTime.Now.Year);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IntAno): " + CalendarioNom.IntAno, empresa.StrNit);

                    CalendarioNom.IntMes = Convert.ToInt16(DateTime.Now.Month);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IntMes): " + CalendarioNom.IntMes, empresa.StrNit);

                    CalendarioNom.IntPeriodo = Convert.ToInt16(DateTime.Now.Month);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IntPeriodo): " + CalendarioNom.IntPeriodo, empresa.StrNit);

                    CalendarioNom.DatFechaInicial = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(DatFechaInicial): " + CalendarioNom.DatFechaInicial, empresa.StrNit);

                    CalendarioNom.DatFechaFinal = CalendarioAdm.DatFechaInicial.Value.AddMonths(1).AddDays(-1);
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(DatFechaFinal): " + CalendarioNom.DatFechaFinal, empresa.StrNit);

                    CalendarioNom.IdSeguridad = Guid.NewGuid();
                    Utilitario.Almacenar("ConfiguracionInicial CalendarioAdm(IdSeguridad): " + CalendarioNom.IdSeguridad, empresa.StrNit);

                    Utilitario.Almacenar("ConfiguracionInicial antes de agregar CalendarioNom", empresa.StrNit);
                    ctrl_calendario_nom.Add(CalendarioNom);
                    Utilitario.Almacenar("ConfiguracionInicial despues de agregar CalendarioNom", empresa.StrNit);

                    Ctrl_Usuarios _ctrlUsuario = new Ctrl_Usuarios(autenticacion);
                    TblUsuarios usuario = new TblUsuarios();

                    usuario = _ctrlUsuario.Consultar(usuario_login);
                    Utilitario.Almacenar("ConfiguracionInicial usuario", empresa.StrNit);

                    usuario.IntAnoAd = Convert.ToInt16(DateTime.Now.Year);
                    Utilitario.Almacenar("ConfiguracionInicial usuario(IntAnoAd): " + usuario.IntAnoAd, empresa.StrNit);

                    usuario.IntPeriodoAd = Convert.ToInt16(DateTime.Now.Month);
                    Utilitario.Almacenar("ConfiguracionInicial usuario(IntPeriodoAd): " + usuario.IntPeriodoAd, empresa.StrNit);

                    usuario.StrMail = empresa.StrMail;
                    Utilitario.Almacenar("ConfiguracionInicial usuario(StrMail): " + usuario.StrMail, empresa.StrNit);

                    usuario.StrClave = Cl_Seguridad.Encripta(ClaveAdmin);
                    Utilitario.Almacenar("ConfiguracionInicial usuario(StrClave): " + usuario.StrClave, empresa.StrNit);

                    //CONFIGURACIÓN DE USUARIO PARA MODULO POS
                    usuario.IntAnoPo = Convert.ToInt16(DateTime.Now.Year);
                    Utilitario.Almacenar("ConfiguracionInicial usuario(IntAnoPo): " + usuario.IntAnoPo, empresa.StrNit);

                    usuario.IntPeriodoPo = Convert.ToInt16(DateTime.Now.Month);
                    Utilitario.Almacenar("ConfiguracionInicial usuario(IntPeriodoPo): " + usuario.IntPeriodoPo, empresa.StrNit);

                    usuario.IntEmpresaPo = empresa.IntIdEmpresa;
                    Utilitario.Almacenar("ConfiguracionInicial usuario(IntEmpresaPo): " + usuario.IntEmpresaPo, empresa.StrNit);

                    Utilitario.Almacenar("ConfiguracionInicial antes de actualizar usuario", empresa.StrNit);
                    _ctrlUsuario.Actualizar(usuario);
                    Utilitario.Almacenar("ConfiguracionInicial despues de actualizar usuario", empresa.StrNit);
                }

                Utilitario.Almacenar("ConfiguracionInicial retorna true", empresa.StrNit);
                return true;

            }
            catch (Exception ex)
            {
                Utilitario.Almacenar("Error ConfiguracionInicial retorna false: " + ex.Message, empresa.StrNit);
                return false;
            }
        }


        /// <summary>
        /// Obtiene el modelo de datos por defecto de happgi, principalmente porque alli estan los datos de los reportes
        /// </summary>
        /// <returns></returns>
        public ModeloAutenticacion ObtenerModeloReportes()
        {

            string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
            string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
            string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
            string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
            string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

            ModeloAutenticacion auth;
            MotorBd motor = new MotorBd();
            auth = new ModeloAutenticacion(reporte_empresa_identificacion, reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, 1, 1, "1", motor);

            return auth;

        }


        /// <summary>
        /// Crear contrase;a segura para el primer inicio 
        /// </summary>
        /// <returns></returns>
        public string CrearClaveDinamica()
        {
            Random rdn = new Random();
            string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890%$#@";
            int longitud = caracteres.Length;
            char letra;
            int longitudContrasenia = 10;
            string contraseniaAleatoria = string.Empty;
            for (int i = 0; i < longitudContrasenia; i++)
            {
                letra = caracteres[rdn.Next(longitud)];
                contraseniaAleatoria += letra.ToString();
            }

            Utilitario.Almacenar("CrearClaveDinamica", "Creada");
            return contraseniaAleatoria;
        }


        /// <summary>
        /// Regitrar Servidor de base de datos en el ERP
        /// </summary>
        /// <param name="peticion"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public InformacionServidor RegistrarServidor(PeticionServidor peticion, string url)
        {

            try
            {
                Utilitario.Almacenar("RegistrarServidor Ingreso", url);

                //ServicePointManager.Expect100Continue = true;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";

                string ObjeDatos = JsonConvert.SerializeObject(peticion);
                Utilitario.Almacenar("RegistrarServidor ObjeDatos: " + ObjeDatos, url);

                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                byte[] bytes = encoding.GetBytes(ObjeDatos);

                request.ContentLength = bytes.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(bytes, 0, bytes.Length);
                }
                string resp = string.Empty;

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    resp = reader.ReadToEnd();
                    Utilitario.Almacenar("RegistrarServidor using reader: " + resp, url);

                }

                InformacionServidor Result = new InformacionServidor();
                Utilitario.Almacenar("RegistrarServidor InformacionServidor: " + Result, url);

                InformacionServidor datos;
                try
                {
                    datos = JsonConvert.DeserializeObject<InformacionServidor>(resp);
                    Utilitario.Almacenar("RegistrarServidor InformacionServidor datos: " + datos, url);

                }
                catch (Exception ex)
                {
                    Utilitario.Almacenar("Error RegistrarServidor InformacionServidor datos: " + ex.Message, url);
                    string error = ex.Message;
                    throw;
                }

                Utilitario.Almacenar("RegistrarServidor ok", url);
                return Result;
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("Error RegistrarServidor: " + excepcion.Message, url);
                throw new ApplicationException(string.Format("Error Registro de servidor : {0}", excepcion.Message));
            }

        }

        #endregion

        /// <summary>
        /// Método Autenticar para uso interno (aplicaciones propias de HGI SAS)
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="clave"></param>
        /// <param name="cod_compania"></param>
        /// <param name="cod_empresa"></param>
        /// <param name="id_aplicativo"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("Api/Authentication")]
        public HttpResponseMessage Authentication(RespuestaLicenciaHappgi respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string usuario_clave)
        {
            try
            {

                try
                {
                    //Si desde la licencia, viene el usuario o la clave en null, se coloca la clave generica de base de datos de hgi
                    if (string.IsNullOrWhiteSpace(respuesta_licenciamiento.InfoServidor.UsuarioBd))
                    {
                        respuesta_licenciamiento.InfoServidor.UsuarioBd = "Hgi";
                    }
                    if (string.IsNullOrWhiteSpace(respuesta_licenciamiento.InfoServidor.ClaveBaseDatos))
                    {
                        respuesta_licenciamiento.InfoServidor.ClaveBaseDatos = "Hgi";
                    }

                }
                catch (Exception)
                {
                }

                ModeloAutenticacion authentication = new ModeloAutenticacion(empresa_identificacion, respuesta_licenciamiento.InfoServidor.Servidor, respuesta_licenciamiento.InfoServidor.BaseDatos, respuesta_licenciamiento.InfoServidor.UsuarioBd, respuesta_licenciamiento.InfoServidor.ClaveBaseDatos, Convert.ToInt32(respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault().AplicacionCodigo), respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault().EdicionAplicativo, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.IP);

                //Se valida si tiene algun proceso de actualizacion pendiente
                HGIDataMigraciones.Migracion.ValidarCambios(authentication.Empresa_Identificacion, authentication.BD_Servidor, authentication.BD_Nombre, authentication.BD_Usuario, authentication.BD_Clave, authentication.App_Codigo, authentication.App_Edicion_Codigo, authentication.App_Usuario);
                //Se valida autenticacion y se crea el token
                AutenticacionRespuesta respuesta_token = JwtManager.GenerateToken(respuesta_licenciamiento, empresa_identificacion, usuario_codigo, usuario_clave, string.Empty, true);
                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);

            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/AuthenticationAsterisk")]
        public HttpResponseMessage AuthenticationAsterisk(string empresa_identificacion, string usuario_codigo, string usuario_clave)
        {
            try
            {

                RespuestaLicenciaHappgi respuesta_licenciamiento = new RespuestaLicenciaHappgi();

                string reporte_bd_servidor = "192.168.0.251\\HGINET";

                string reporte_bd_usuario = "Hgi";

                string reporte_bd_clave = "Hgi";                

                string ruta_bases_datos = "HGI";

                InformacionServidor InfoServidor = new InformacionServidor();
                InfoServidor.Servidor = reporte_bd_servidor;
                InfoServidor.UsuarioBd = reporte_bd_usuario;
                InfoServidor.ClaveBaseDatos = reporte_bd_clave;
                InfoServidor.BaseDatos = ruta_bases_datos;

                respuesta_licenciamiento.InfoServidor = InfoServidor;

                List<Licencia> LicenciasRegistradas = new List<Licencia>();
                Licencia Licencia = new Licencia();
                Licencia.AplicacionCodigo = "23";
                Licencia.AplicacionDescripcion = "HGISAS";
                Licencia.NumeroAccesos = 100;

                InformacionLicencia info = new InformacionLicencia();
                info.NumeroAccesos = 100;




                Notificacion not = new Notificacion();
                not.Codigo = 0;
                not.Mensaje = "";

                Licencia.Notificacion = not;
                respuesta_licenciamiento.Notificacion = not;


                LicenciasRegistradas.Add(Licencia);

                respuesta_licenciamiento.LicenciasRegistradas = LicenciasRegistradas;



                respuesta_licenciamiento.IP = "101";

                ModeloAutenticacion authentication = new ModeloAutenticacion(empresa_identificacion, respuesta_licenciamiento.InfoServidor.Servidor, respuesta_licenciamiento.InfoServidor.BaseDatos, respuesta_licenciamiento.InfoServidor.UsuarioBd, respuesta_licenciamiento.InfoServidor.ClaveBaseDatos, Convert.ToInt32(respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault().AplicacionCodigo), 23, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.IP);

                //Se valida si tiene algun proceso de actualizacion pendiente
                //HGIDataMigraciones.Migracion.ValidarCambios(authentication.Empresa_Identificacion, authentication.BD_Servidor, authentication.BD_Nombre, authentication.BD_Usuario, authentication.BD_Clave, authentication.App_Codigo, authentication.App_Edicion_Codigo, authentication.App_Usuario);
                //Se valida autenticacion y se crea el token
                AutenticacionRespuesta respuesta_token = JwtManager.GenerateToken(respuesta_licenciamiento, empresa_identificacion, usuario_codigo, usuario_clave, Licencia.AplicacionCodigo, true);
                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token.JwtToken);

            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Asterisk/tercero_valido")]
        public HttpResponseMessage tercero_valido(string tercero)
        {
            bool tercero_valido = false;
            try
            {
                if (tercero.Length > 3)
                {
                    tercero_valido = true;
                }

                return Request.CreateResponse(HttpStatusCode.OK, tercero_valido);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }



        [AllowAnonymous]
        [HttpPost]
        [Route("Api/AuthenticationEcommerce")]
        public HttpResponseMessage AuthenticationEcommerce(RespuestaLicenciamiento respuesta_licenciamiento)
        {
            try
            {
                if (respuesta_licenciamiento == null)
                    throw new ApplicationException("No se encontró la licencia de uso del producto.");

                AutenticacionRespuesta respuesta_token = JwtManager.GenerateTokenEcommerce(respuesta_licenciamiento, true);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/UpdateWebConfig")]
        public HttpResponseMessage UpdateWebConfig(string NombreClave, string Valor)
        {
            try
            {

                Configuration config = WebConfigurationManager.OpenWebConfiguration("/");

                if (!string.IsNullOrWhiteSpace(NombreClave))
                {
                    string oldValue = config.AppSettings.Settings[NombreClave].Value;
                    config.AppSettings.Settings[NombreClave].Value = Valor;
                }

                config.Save(ConfigurationSaveMode.Modified);


                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }

        /// <summary>
        /// Método Autenticar para uso interno (aplicaciones propias de HGI SAS)
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="clave"></param>
        /// <param name="cod_compania"></param>
        /// <param name="cod_empresa"></param>
        /// <param name="id_aplicativo"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("Api/AuthenticationERP")]
        public HttpResponseMessage AuthenticationERP(string empresa_identificacion, string usuario_codigo, string usuario_clave)
        {
            try
            {

                RespuestaLicenciaHappgi respuesta_licencia = new RespuestaLicenciaHappgi();

                string cod_app = CodigosAplicativo.Happgi.GetHashCode().ToString();

                Peticion objeto_peticion = new Peticion();
                objeto_peticion.CodigoAplicativo = cod_app;
                objeto_peticion.IdentificacionEmpresa = empresa_identificacion;
                objeto_peticion.EdicionAplicativo = 99;

                ValidarLicencia datos_licencia = new ValidarLicencia();
                datos_licencia.CodigoAplicativo = cod_app;
                datos_licencia.CodigoCompania = "-1";
                datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                datos_licencia.IdentificacionEmpresa = empresa_identificacion;

                // obtiene el parámetro de configuración para consultar la URL de Plataforma
                string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();

                respuesta_licencia = ctl_licencia.ProcesarLicenciaHappgi(objeto_peticion, datos_licencia, ruta_plataforma_servicios, ruta_fisica);

                AutenticacionRespuesta respuesta_token = JwtManager.GenerateToken(respuesta_licencia, empresa_identificacion, usuario_codigo, usuario_clave, string.Empty, true);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/ObtenerAutenticacion")]
        public HttpResponseMessage ObtenerAutenticacion()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos("", false, Crud.Consultar, User);

                return Request.CreateResponse(HttpStatusCode.OK, auth);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }



        /// <summary>
        /// Obtiene el tiempo en minutos de la vigencia del token.
        /// </summary>
        /// <returns></returns>
        private int TiempoToken()
        {
            int minutos_sesion = 0;

            try
            {
                minutos_sesion = 20;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }

            return minutos_sesion;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Api/Prueba")]

        public HttpResponseMessage Prueba()
        {
            try
            {
                var identity = User?.Identity as ClaimsIdentity;
                ObjAuth ObjtToken = new ObjAuth();
                ObjtToken = ObtenerClaims(identity);

                return Request.CreateResponse(HttpStatusCode.OK, string.Format("Datos del Token: {0}", JsonConvert.SerializeObject(ObjtToken)));
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }

        /// <summary>
        /// Almancena en el objeto de autenticación del token la información del usuario conectado.
        /// </summary>
        /// <param name="TokenClaims">Objeto de indentificación Claims</param>
        /// <returns>Retorna un objeto de tipo Objtoken</returns>
        public ObjAuth ObtenerClaims(ClaimsIdentity TokenClaims)
        {
            try
            {
                ObjAuth ObjtToken = new ObjAuth();
                ObjtToken.IdentificacionEmpresa = TokenClaims.FindFirst("IdentificacionEmpresa").Value;
                ObjtToken.CodigoUsuario = TokenClaims.FindFirst("CodigoUsuario").Value;
                ObjtToken.ClaveUsuario = TokenClaims.FindFirst("ClaveUsuario").Value;
                ObjtToken.ServidorBd = TokenClaims.FindFirst("ServidorBd").Value;
                ObjtToken.BaseDatos = TokenClaims.FindFirst("BaseDatos").Value;
                ObjtToken.ClaveBd = TokenClaims.FindFirst("ClaveBd").Value;
                ObjtToken.UsuarioBd = TokenClaims.FindFirst("UsuarioBd").Value;
                ObjtToken.CodigoAplicativo = Convert.ToInt32(TokenClaims.FindFirst("CodigoAplicativo").Value);
                ObjtToken.EdicionAplicativo = Convert.ToInt32(TokenClaims.FindFirst("EdicionAplicativo").Value);
                ObjtToken.IpServicios = TokenClaims.FindFirst("IpServicios").Value;
                ObjtToken.CodigoCia = TokenClaims.FindFirst("CodigoCia").Value;

                ObjtToken.UsuarioCodigoEmpresa = Convert.ToInt16(TokenClaims.FindFirst("UsuarioCodigoEmpresa").Value);
                ObjtToken.UsuarioAnyo = Convert.ToInt16(TokenClaims.FindFirst("UsuarioAnyo").Value);
                ObjtToken.UsuarioPeriodo = Convert.ToInt16(TokenClaims.FindFirst("UsuarioPeriodo").Value);
                ObjtToken.UsuarioEstado = Convert.ToInt16(TokenClaims.FindFirst("UsuarioEstado").Value);
                ObjtToken.UsuarioEstacion = TokenClaims.FindFirst("UsuarioEstacion").Value;
                ObjtToken.UsuarioFechaUa = Convert.ToDateTime(TokenClaims.FindFirst("UsuarioFechaUa").Value);
                ObjtToken.UsuarioToken = TokenClaims.FindFirst("UsuarioToken").Value;
                ObjtToken.UsuarioModulo = Convert.ToInt16(TokenClaims.FindFirst("UsuarioModulo").Value);
                ObjtToken.NumeroAccesosApp = Convert.ToInt16(TokenClaims.FindFirst("NumeroAccesosApp").Value);
                ObjtToken.NumeroEmpresasApp = Convert.ToInt16(TokenClaims.FindFirst("NumeroEmpresasApp").Value);
                ObjtToken.NumeroCompaniasApp = Convert.ToInt16(TokenClaims.FindFirst("NumeroCompaniasApp").Value);
                ObjtToken.PeriodoDeGracia = Convert.ToBoolean(TokenClaims.FindFirst("PeriodoDeGracia").Value);


                return ObjtToken;
            }
            catch (Exception)
            {
                throw;
            }

        }

    }
}