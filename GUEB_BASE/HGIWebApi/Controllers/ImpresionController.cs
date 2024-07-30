using FworkHgi;
using HGICtrlUtilidades;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;
using WebApi.Jwt.Filters;
using static WebApi.Jwt.Filters.JwtAuthenticationAttribute;

namespace HGIWebApi.Controllers
{
    public class ImpresionController : ApiController
    {



        [AllowAnonymous]
        [HttpPost]
        [Route("Api/Test")]
        public HttpResponseMessage Test()
        {
            try
            {
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "Prueba Exitosa");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class Peticion
        {
            /// <summary>
            /// Número de identificación de la empresa
            /// </summary>
            public string IdentificacionEmpresa { get; set; }

            /// <summary>
            /// Código del aplicativo
            /// </summary>
            public string CodigoAplicativo { get; set; }

            /// <summary>
            /// Pin de la estación.
            /// NOTA:
            /// En el caso de HGInet Móvil este parametro será recibido con la siguiente estructura, 
            /// ya que cuenta con dos posibles códigos de estación (Imei - DeviceID)
            /// (1,2
            /// </summary>
            public string PinEstacion { get; set; }

            public int EdicionAplicativo { get; set; }
            public string DatosAdicionales { get; set; }

        }

        //[AllowAnonymous]
        //[HttpGet]
        //[Route("Api/Licencia")]
        //public HttpResponseMessage Licencia()
        //{
        //    try
        //    {

        //        //Peticion objeto_peticion = new Peticion();
        //        //objeto_peticion.CodigoAplicativo = "23";
        //        //objeto_peticion.IdentificacionEmpresa = "8896";
        //        //objeto_peticion.EdicionAplicativo = 99;

        //        //ValidarLicencia datos_licencia = new ValidarLicencia();
        //        //datos_licencia.CodigoAplicativo = objeto_peticion.CodigoAplicativo;
        //        //datos_licencia.CodigoCompania = "-1";
        //        //datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
        //        //datos_licencia.IdentificacionEmpresa = objeto_peticion.IdentificacionEmpresa;

        //        string url_licenciamiento = ConfigurationManager.AppSettings["UrlCloud"].ToString();

        //        //var datos = ValidarLicencia(objeto_peticion, datos_licencia, url_licenciamiento, 4, 1);


        //        //RespuestaLicenciamiento resp = JsonConvert.DeserializeObject<RespuestaLicenciamiento>(datos);



        //        string url_retorno = string.Empty;

        //        string url_licencia2 = string.Empty;
        //        try
        //        {
        //            string url_retorno2 = string.Empty;
        //            HttpWebRequest request2 = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/ObtenerUrl?ambiente={1}&version={2}", url_licenciamiento, 4, 1));

        //            request2.Method = "GET";
        //            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

        //            HttpWebResponse response2 = request2.GetResponse() as HttpWebResponse;

        //            using (StreamReader vtStreamReader = new StreamReader(response2.GetResponseStream()))
        //            {

        //                url_licencia2 = vtStreamReader.ReadToEnd();
        //                MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(url_licencia2));

        //                DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(string));
        //                url_licencia2 = (string)vtDeserializador.ReadObject(vtMemoryStream);

        //                vtMemoryStream.Close();

        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            throw new ApplicationException(e.Message, e.InnerException);
        //        }



        //        string IdentificacionEmpresa = "8896";
        //        string CodigoAplicativo = "99";
        //        string CodigoCompania = "1";

        //        HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/ObtenerDatosAplicativo?IdentificacionEmpresa={1}&CodigoAplicativo={2}&CodigoCompania={3}&ValidaContrato={4}", url_licencia2, IdentificacionEmpresa, CodigoAplicativo, CodigoCompania, false));

        //        request.Method = "GET";

        //        HttpWebResponse response = request.GetResponse() as HttpWebResponse;

        //        using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
        //        {

        //            var url_licencia = vtStreamReader.ReadToEnd();
        //            MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(url_licencia));

        //            DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(string));
        //            ////Objeto Licencia

        //            vtMemoryStream.Close();

        //        }

        //        //Respuesta exitosa
        //        return Request.CreateResponse(HttpStatusCode.OK, "ss");
        //    }
        //    catch (Exception e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }
        //}


        //public string ValidarLicencia(Peticion objeto_principal, ValidarLicencia datos_licencia, string url_plataforma, int ambiente, int version)
        //{
        //    string url_licencia = string.Empty;
        //    try
        //    {

        //        try
        //        {
        //            string url_retorno = string.Empty;
        //            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/ObtenerUrl?ambiente={1}&version={2}", url_plataforma, ambiente, version));

        //            request.Method = "GET";
        //            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

        //            HttpWebResponse response = request.GetResponse() as HttpWebResponse;

        //            using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
        //            {

        //                url_licencia = vtStreamReader.ReadToEnd();
        //                MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(url_licencia));

        //                DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(string));
        //                url_licencia = (string)vtDeserializador.ReadObject(vtMemoryStream);

        //                vtMemoryStream.Close();

        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            throw new ApplicationException(e.Message, e.InnerException);
        //        }

        //        /////se sustituye por parametro en el web config ya que el mismo proyecto busca una url de licenciamiento siendo el mismo proyecto

        //        //url_licencia = ConfigurationManager.AppSettings["UrlPortalLicenciamiento"].ToString();

        //        string ruta_rest = string.Format("{0}Api/ValidarLicenciamiento", url_licencia);
        //        //RespuestaLicenciaHappgi respuesta = new RespuestaLicenciaHappgi();

        //        if (objeto_principal == null)
        //            throw new ApplicationException("Datos de la petición inválidos.");

        //        if (objeto_principal == null)
        //            throw new ApplicationException("Datos de la licencia inválidos.");

        //        if (string.IsNullOrWhiteSpace(objeto_principal.IdentificacionEmpresa) || objeto_principal.IdentificacionEmpresa.Equals("0"))
        //            throw new ApplicationException("Identificación de la empresa inválido.");

        //        try
        //        {
        //            string objeto_hijo = JsonConvert.SerializeObject(datos_licencia);

        //            //Construye la llave para la encripción de los datos.

        //            string llave_encripta = string.Empty;

        //            llave_encripta = string.Format("{0}#{1}", objeto_principal.IdentificacionEmpresa, objeto_principal.CodigoAplicativo);

        //            //Encripta el objeto de tipo datos_adicionales en formato json empleando la llave de seguridad.
        //            string encripta = Encryption(objeto_hijo, llave_encripta);

        //            //Asigna la encripción de los datos al objeto principal.
        //            objeto_principal.DatosAdicionales = encripta;

        //        }
        //        catch (Exception excepcion)
        //        {
        //            throw new ApplicationException(string.Format("Error en la serialización de los datos de la licencia. {0}", excepcion.Message), excepcion.InnerException);
        //        }





        //        ServicePointManager.Expect100Continue = false;

        //        HttpWebRequest request2 = (HttpWebRequest)WebRequest.Create(string.Format("{0}Api/ValidarLicenciamiento", url_licencia));
        //        request2.Method = "POST";
        //        request2.ContentType = "application/json";
        //        request2.Accept = "application/json; charset=utf-8";
        //        var datos_parametros = JsonConvert.SerializeObject(objeto_principal);
        //        System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
        //        byte[] bytes = encoding.GetBytes(datos_parametros.ToString());
        //        request2.ContentLength = bytes.Length;
        //        using (Stream requestStream = request2.GetRequestStream())
        //        {
        //            requestStream.Write(bytes, 0, bytes.Length);
        //        }
        //        string resp = string.Empty;
        //        HttpWebResponse response2 = request2.GetResponse() as HttpWebResponse;
        //        using (StreamReader reader = new StreamReader(response2.GetResponseStream()))
        //        {
        //            resp = reader.ReadToEnd();
        //        }
        //        //_CodHttp = response.StatusCode.GetHashCode();
        //        //result = JsonConvert.DeserializeObject<T>(resp);
        //        return resp;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        //RegistroLog.RegistroLog.EscribirLog(new Exception(string.Format("ValidarLicencia: Ruta Conexión: {0}; {1}", url_principal, JsonConvert.SerializeObject(excepcion))), MensajeCategoria.Licencia, MensajeTipo.Ninguno, MensajeAccion.consulta);
        //        string mensaje = excepcion.InnerException != null ? string.Format("{0} {1} {2}", excepcion.Message, excepcion.InnerException.Message, url_licencia) : string.Format("{0} {1}", excepcion.Message, url_licencia);
        //        throw new ApplicationException(mensaje);
        //    }
        //}

        public static string Encryption(string texto, string key)
        {
            byte[] bytes_cifrar = UTF8Encoding.UTF8.GetBytes(texto);

            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();

            tdes.Key = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            // transforma la cadena
            ICryptoTransform cTransform = tdes.CreateEncryptor();

            // arreglo de bytes donde se guarda la cadena cifrada
            byte[] resultado = cTransform.TransformFinalBlock(bytes_cifrar, 0, bytes_cifrar.Length);

            hashmd5.Clear();
            tdes.Clear();

            // retorna el resultado en forma de una cadena
            string texto_cifrado = Convert.ToBase64String(resultado, 0, resultado.Length).Replace("/", "()").Replace("+", "(.)");

            return texto_cifrado;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/Authentication")]
        public HttpResponseMessage Authentication(ObjAuth usuario)
        {
            try
            {
                Almacenar("Inicia autenticación", "811021438");

                Almacenar("Inicia autenticación" + JsonConvert.SerializeObject(usuario), "811021438");

                Cl_VariablesGlobales.ServidorSQL = usuario.Servidor;
                Cl_VariablesGlobales.BaseDatosSql = usuario.BaseDatos;
                Cl_VariablesGlobales.UsrSql = usuario.UsuarioBd;
                Cl_VariablesGlobales.PwdSql = usuario.ClaveBaseDatos;
                Cl_VariablesGlobales.ModoAut = 1;
                Cl_VariablesGlobales.IdAplicativo = 23;

                Almacenar("Inicia autenticación llena variables globales", "811021438");

                string clave = Cl_Seguridad.Encripta(usuario.Clave);
                Almacenar("Inicia 1 autenticación llena variables globales", "811021438");
                string codicion_usuario = string.Format(" where StrIdUsuario = '{0}'", usuario.Usuario);
                Almacenar("Inicia 2 autenticación llena variables globales", "811021438");

				ObjVariablesGlobales obj_variables_globales = null;
				string clave_db = Cl_FuncionesBD.GetCampoTablaString("TblUsuarios", "StrClave", codicion_usuario, ref obj_variables_globales);

                Almacenar("Inicia 3 autenticación llena variables globales", "811021438");

                if (string.IsNullOrEmpty(clave_db))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Datos de autenticación invalidos");
                }

                if (clave != clave_db)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Datos de autenticación invalidos.");
                }

                string Codicion = string.Format(" where IntIdEmpresa = {0}", 1);

				usuario.Ruta = Cl_FuncionesBD.GetCampoTablaString("TblEmpresas", "StrRutaDocumentos", Codicion,ref obj_variables_globales);
                usuario.Ruta = string.Format(@"{0}\dms\{1}\cia{2}\emp1\documentos\{3}\", usuario.Ruta, usuario.Empresa, usuario.CodigoCompania, usuario.Usuario);

                usuario.Clave = clave;

                string token = GenerateToken(usuario);

                Result result = new Result();
                result.Token = token;

                try
                {
                    ///Se hace este proceso para reutilizar el proceso de consultar archivos, el cual borra todos los archivos que esten en los directorios de impresion
                    ObjAuth datos_token = new ObjAuth();

                    datos_token.Empresa = usuario.Empresa;
                    datos_token.Usuario = usuario.Usuario;

                    datos_token.CodigoCompania = usuario.CodigoCompania;
                    datos_token.Ruta = usuario.Ruta;


                    ConsultarArcivos(datos_token);
                }
                catch (Exception)
                {

                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                Almacenar("Error al iniciar autenticación " + e.Message, "811021438");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class Result
        {
            public string Token { get; set; }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Consulta")]
        public HttpResponseMessage Consulta()
        {

            List<Archivos_Imprimir> archivos_imprimir = new List<Archivos_Imprimir>();
            ObjAuth datos_token = new ObjAuth();
            try
            {

                Almacenar("Inicio consulta:", "811021438");

                var identity = User?.Identity as ClaimsIdentity;

                datos_token = ObtenerClaims(identity);

                archivos_imprimir = ConsultarArcivos(datos_token);
                return Request.CreateResponse(HttpStatusCode.OK, archivos_imprimir);

            }
            catch (Exception e)
            {
                Almacenar(string.Format("Error : Consulta de {0} - {1} - {2}", datos_token.Empresa, datos_token.Usuario, e.Message), "811021438");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.OK, archivos_imprimir);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Consulta")]
        public HttpResponseMessage Consulta(int Codigo_Empresa)
        {

            List<Archivos_Imprimir> archivos_imprimir = new List<Archivos_Imprimir>();
            ObjAuth datos_token = new ObjAuth();
            try
            {

                Almacenar("Inicio consulta:", "811021438");

                var identity = User?.Identity as ClaimsIdentity;

                datos_token = ObtenerClaims(identity);

                archivos_imprimir = ConsultarArcivos(datos_token, Codigo_Empresa);
                return Request.CreateResponse(HttpStatusCode.OK, archivos_imprimir);

            }
            catch (Exception e)
            {
                Almacenar(string.Format("Error : Consulta de {0} - {1} - {2}", datos_token.Empresa, datos_token.Usuario, e.Message), "811021438");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.OK, archivos_imprimir);
            }
        }

        public List<Archivos_Imprimir> ConsultarArcivos(ObjAuth datos_token, int Codigo_Empresa = 1)
        {

            List<Archivos_Imprimir> archivos_imprimir = new List<Archivos_Imprimir>();
            Almacenar(string.Format("Consulta de {0} - {1}", datos_token.Empresa, datos_token.Usuario), "811021438");


            Archivos_Imprimir archivo_imprimir = new Archivos_Imprimir();


            if (Codigo_Empresa != 1)
            {
                datos_token.Ruta = datos_token.Ruta.Replace(@"\emp1\", string.Format(@"\emp{0}\", Codigo_Empresa));
            }

            //string ruta_validacion = string.Format(@"dms\{0}\cia{1}\emp{2}\documentos\{3}\", datos_token.Empresa, datos_token.CodigoCompania, Codigo_Empresa, datos_token.Usuario);

            //if (!datos_token.Ruta.Contains(ruta_validacion))
            //{
            //    throw new ApplicationException(string.Concat("error en la ruta, por favor autentique nuevamente"));
            //}

            if (!string.IsNullOrEmpty(datos_token.Ruta))
            {

                string[] archivos = Directory.GetFiles(datos_token.Ruta);

                foreach (string ruta in archivos)
                {
                    archivo_imprimir = new Archivos_Imprimir();
                    Almacenar(string.Format("ruta {0}", ruta), datos_token.Empresa);
                    var fi = new System.IO.FileInfo(ruta);

                    archivo_imprimir.Nombre_Archivo = string.Format("{0}", fi.Name);
                    Byte[] bytes = File.ReadAllBytes(fi.FullName);
                    archivo_imprimir.Archivo_Base64 = Convert.ToBase64String(bytes);
                    archivo_imprimir.Formato = "";
                    archivos_imprimir.Add(archivo_imprimir);
                    //Eliminamos el archivo
                    if (ruta.EndsWith(".pdf") || ruta.EndsWith(".xls") || ruta.EndsWith(".xlsx"))
                    {
                        File.Delete(ruta);
                    }


                }

                //*******************************Proceso de Directorio de formatos
                string[] archivos2 = Directory.GetDirectories(datos_token.Ruta);

                foreach (string dir in archivos2)
                {
                    archivos = Directory.GetFiles(dir);
                    foreach (string ruta in archivos)
                    {
                        archivo_imprimir = new Archivos_Imprimir();
                        Almacenar(string.Format("ruta formato {0}", ruta), datos_token.Empresa);
                        var fi = new System.IO.FileInfo(ruta);

                        archivo_imprimir.Nombre_Archivo = string.Format("{0}", fi.Name);
                        Byte[] bytes = File.ReadAllBytes(fi.FullName);
                        archivo_imprimir.Archivo_Base64 = Convert.ToBase64String(bytes);

                        try
                        {
                            var formato = dir.Split('\\');
                            archivo_imprimir.Formato = formato[formato.Length - 1];
                        }
                        catch (Exception)
                        {
                            archivo_imprimir.Formato = "";
                        }

                        archivos_imprimir.Add(archivo_imprimir);

                        //Eliminamos el archivo
                        if (ruta.EndsWith(".pdf") || ruta.EndsWith(".xls") || ruta.EndsWith(".xlsx"))
                        {
                            File.Delete(ruta);
                        }

                    }
                }
                //*******************************Proceso de Directorio de formatos

                //Respuesta exitosa
                return archivos_imprimir;

            }

            return archivos_imprimir;
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ObtenerFormatos")]
        public HttpResponseMessage ObtenerFormatos()
        {

            Almacenar("Consulta Formato:", "811021438");
            ObjAuth datos_token = new ObjAuth();
            List<Archivos_Imprimir> archivos_imprimir = new List<Archivos_Imprimir>();
            try
            {
                var identity = User?.Identity as ClaimsIdentity;

                datos_token = ObtenerClaims(identity);
                Almacenar(string.Format("Consulta de Formatos {0} - {1}", datos_token.Empresa, datos_token.Usuario), "811021438");

                Cl_VariablesGlobales.ServidorSQL = datos_token.Servidor;
                Cl_VariablesGlobales.BaseDatosSql = datos_token.BaseDatos;
                Cl_VariablesGlobales.UsrSql = datos_token.UsuarioBd;
                Cl_VariablesGlobales.PwdSql = datos_token.ClaveBaseDatos;
                Cl_VariablesGlobales.ModoAut = 1;
                Cl_VariablesGlobales.IdAplicativo = 23;
                var datos = Cl_FuncionesBD.GetFormatos();

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception e)
            {
                Almacenar(string.Format("Error : Consulta de {0} - {1} - {2}", datos_token.Empresa, datos_token.Usuario, e.Message), "811021438");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.OK, archivos_imprimir);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ObtenerEmpresas")]
        public HttpResponseMessage ObtenerEmpresas()
        {

            Almacenar("Consulta Empresas:", "811021438");
            ObjAuth datos_token = new ObjAuth();
            List<Archivos_Imprimir> archivos_imprimir = new List<Archivos_Imprimir>();
            try
            {
                var identity = User?.Identity as ClaimsIdentity;

                datos_token = ObtenerClaims(identity);
                Almacenar(string.Format("Consulta de Empresas {0} - {1}", datos_token.Empresa, datos_token.Usuario), "811021438");

                Cl_VariablesGlobales.ServidorSQL = datos_token.Servidor;
                Cl_VariablesGlobales.BaseDatosSql = datos_token.BaseDatos;
                Cl_VariablesGlobales.UsrSql = datos_token.UsuarioBd;
                Cl_VariablesGlobales.PwdSql = datos_token.ClaveBaseDatos;
                Cl_VariablesGlobales.ModoAut = 1;
                Cl_VariablesGlobales.IdAplicativo = 23;
                var datos = Cl_FuncionesBD.GetEmpresas();

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception e)
            {
                Almacenar(string.Format("Error : Consulta de {0} - {1} - {2}", datos_token.Empresa, datos_token.Usuario, e.Message), "811021438");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.OK, archivos_imprimir);
            }
        }

        public class Archivos_Imprimir
        {
            public string Nombre_Archivo { get; set; }
            public string Archivo_Base64 { get; set; }
            public string Formato { get; set; }
        }



        ///**********************************************************************************************************************
        ///
        private const string Secret = "db3OIsj+BXE9NZDy0t8W3TcNekrF+2d/1sFnWG4HnV8TZY30iTOdtVWJG8abWvB1GlOgJuQZdcF2Luqm/hccMw==";
        public string GenerateToken(ObjAuth usuario)
        {
            try
            {
                var symmetricKey = Convert.FromBase64String(Secret);
                var tokenHandler = new JwtSecurityTokenHandler();

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                            {
                            new Claim("Empresa",usuario.Empresa),
                            new Claim("Usuario",usuario.Usuario),
                            new Claim("Clave",usuario.Clave),
                            new Claim("Ruta", usuario.Ruta),
                            new Claim("Servidor",usuario.Servidor),
                            new Claim("BaseDatos",usuario.BaseDatos),
                            new Claim("UsuarioBd",usuario.UsuarioBd),
                            new Claim("ClaveBaseDatos",usuario.ClaveBaseDatos),
                            new Claim("CodigoCompania",usuario.CodigoCompania.ToString()),
                        }),

                    Expires = DateTime.Now.AddHours(24),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
                };

                var stoken = tokenHandler.CreateToken(tokenDescriptor);
                var token = tokenHandler.WriteToken(stoken);


                return token;
            }
            catch (Exception e)
            {
                throw e;
            }



        }

        public ObjAuth ObtenerClaims(ClaimsIdentity TokenClaims)
        {
            try
            {
                ObjAuth ObjtToken = new ObjAuth();
                ObjtToken.Empresa = TokenClaims.FindFirst("Empresa").Value;
                ObjtToken.Usuario = TokenClaims.FindFirst("Usuario").Value;
                ObjtToken.Clave = TokenClaims.FindFirst("Clave").Value;
                ObjtToken.Ruta = TokenClaims.FindFirst("Ruta").Value;
                ObjtToken.Servidor = TokenClaims.FindFirst("Servidor").Value;
                ObjtToken.BaseDatos = TokenClaims.FindFirst("BaseDatos").Value;
                ObjtToken.UsuarioBd = TokenClaims.FindFirst("UsuarioBd").Value;
                ObjtToken.ClaveBaseDatos = TokenClaims.FindFirst("ClaveBaseDatos").Value;
                ObjtToken.CodigoCompania = TokenClaims.FindFirst("CodigoCompania").Value;

                return ObjtToken;
            }
            catch (Exception)
            {
                throw;
            }

        }


        /// <summary>
        /// Actualiza las variables de conexion
        /// </summary>
        /// <returns></returns>



        public void Almacenar(object mensaje, string nit)
        {

            try
            {
                if (ConfigurationManager.AppSettings["Log"].ToString() == "1")
                {
                    StreamWriter sw = null;

                    try
                    {
                        // obtiene la ruta del archivo de auditoria
                        string ruta_log = string.Format(@"{0}\logs\{1}\", ObtenerDirectorioRaiz(), nit);

                        // asegura la existencia del archivo
                        CrearDirectorio(ruta_log);

                        // ruta completa del archivo de auditoria
                        ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, "Impresion", GetFecha().ToString(formato_fecha_hginet));

                        // asegura la creación del archivo de auditoría
                        Crear(ruta_log);

                        // valida la existencia del archivo
                        if (!ValidarExistencia(ruta_log))
                            throw new ApplicationException("Error al obtener la ruta del archivo de log.");

                        sw = new StreamWriter(ruta_log, true);

                        sw.WriteLine(string.Format("{0} - {1}", GetFecha().ToString("yyyy-MM-dd HH:mm:sss"), mensaje));
                        // sw.Flush(); para borrar lo que ya esta escrito
                        sw.Close();

                    }
                    catch (Exception)
                    {
                    }
                }

            }
            catch (Exception)
            {


            }


        }

        public static string ObtenerDirectorioRaiz()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        public static string CrearDirectorio(string ruta)
        {
            if (!ruta.EndsWith(@"\"))
                ruta = string.Format(@"{0}\", ruta);

            if (!Directory.Exists(ruta))
                Directory.CreateDirectory(ruta);

            return ruta;
        }

        public static DateTime GetFecha()
        {
            TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            return TimeZoneInfo.ConvertTime(DateTime.Now, timeZoneInfo);
        }

        public static readonly string formato_fecha_hginet = @"yyyy-MM-dd";

        public static bool Crear(string ruta)
        {
            if (!File.Exists(ruta))
            {
                FileStream fs = File.Create(ruta);
                fs.Close();
            }
            return true;
        }

        public static bool ValidarExistencia(string ruta)
        {
            if (File.Exists(ruta))
                return true;
            else
                return false;
        }



    }
}