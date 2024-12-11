using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using System.IO;
using System.Globalization;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Extracto/{action}")]
    public class ExtractoApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.ConExtractos;

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblExtracto Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);


                //Guardamos registro
                TblExtracto tabla = _ctrl.Insertar(Objeto);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        public class ObjImportar
        {
            public string banco { get; set; }
            public string origen { get; set; }
            public string ruta { get; set; }
            public int decimales { get; set; }

        }

        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Importar(ObjImportar Objeto)
        {
            string banco = Objeto.banco;
            string origen = Objeto.origen;
            string ruta = Objeto.ruta;
            int decimales = Objeto.decimales;

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                List<TblExtracto> datos = _ctrl.ConsultarPorBanco(banco);

                foreach (var item in datos)
                {
                    _ctrl.Eliminar(item);
                }

                switch (origen)
                {
                    case "Bancolombia":
                        ImpBancolombia(banco, ruta, decimales, auth);
                        break;
                    case "BancolombiaLeg":
                        ImpBancolombiaLeg(banco, ruta, decimales, auth);
                        break;
                    case "BancolombiaMov":
                        ImpBancolombiaMov(banco, ruta, decimales, auth);
                        break;
                    case "Bogota":
                        ImpBogotaPlano(banco, ruta, decimales, auth);
                        break;
                    case "Caja Social":
                        ImpCajaSocial(banco, ruta, decimales, auth);
                        break;
                    case "Popular":
                        ImpPopular(banco, ruta, decimales, auth);
                        break;
                    case "Bbva":
                        ImpBbva(banco, ruta, decimales, auth);
                        break;
                    case "Davivienda":
                        ImpDavivienda(banco, ruta, decimales, auth);
                        break;
                    case "Occidente":
                        ImpOccidente(banco, ruta, decimales, auth);
                        break;
                    default:
                        break;
                }

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblExtracto Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                TblExtracto tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(Guid codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                TblExtracto tabla = _ctrl.Consultar(codigo_ctrl);

                tabla = _ctrl.Eliminar(tabla);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                List<TblExtracto> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
                };


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(string banco, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                List<TblExtracto> datos = _ctrl.ConsultarPorBanco(banco);

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
                };


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Extracto _objeto = new Ctrl_Extracto(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Extracto _objeto = new Ctrl_Extracto(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblExtracto</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblExtracto> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
                res.IntAno,
                res.IntPeriodo,
                res.StrBanco,
                res.IntId,
                res.StrDocumento,
                res.StrConcepto,
                res.IntValor,
                res.IntConciliado,
                res.DatFecha,
                res.StrDetalle,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblExtracto</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblExtracto res)
        {

            object resultado = new
            {
                res.IntEmpresa,
                res.IntAno,
                res.IntPeriodo,
                res.StrBanco,
                res.IntId,
                res.StrDocumento,
                res.StrConcepto,
                res.IntValor,
                res.IntConciliado,
                res.DatFecha,
                res.StrDetalle,
                res.IdSeguridad,
            };

            return resultado;
        }

        /// <summary>
        /// Origen ImpBancolombia
        /// </summary>
        /// <returns></returns>
        private void ImpBancolombia(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Fecha", "Cuenta", "Consecutivo", "1", "Oficina", "Tipo", "Descripcion", "Documento", "Valor", "Oficina2", "C/D" };
                for (int i = 0; i < encabezado.Count; i++)
                {
                    var caso = encabezado[i];
                    switch (caso)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 1, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[PosDocumento]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[PosDetalle].ToString().Trim();
                    string StrConcepto = aDatos[PosTipo].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (StrConcepto != "0")
                    {
                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.StrConcepto = StrConcepto;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }

                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }

        }

        /// <summary>
        /// Origen ImpBancolombiaLeg
        /// </summary>
        /// <returns></returns>
        private void ImpBancolombiaLeg(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Fecha", "Cuenta", "Consecutivo", "1", "Oficina", "Documento", "Descripcion", "Descripcion1", "0", "Valor", "Oficina2", "C/D", "Valor2" };
                for (int i = 0; i < encabezado.Count; i++)
                {
                    var caso = encabezado[i];
                    switch (caso)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 3, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[PosDocumento]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[PosDetalle].ToString().Trim();
                    string StrConcepto = aDatos[PosTipo].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (IntDocumento != "0")
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.StrConcepto = StrConcepto;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }

        }


        /// <summary>
        /// Origen ImpBancolombiaLeg
        /// </summary>
        /// <returns></returns>
        private void ImpBancolombiaMov(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Cuenta", "Oficina", "1", "Fecha", "Espacio1", "Valor", "Documento", "Descripcion", "Descripcion1" };
                for (int i = 0; i < encabezado.Count; i++)
                {
                    var caso = encabezado[i];
                    switch (caso)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 1, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[PosDocumento]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[PosDetalle].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (IntDocumento != "0")
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }

                }

                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }

        /// <summary>
        /// Origen ImpBogota
        /// </summary>
        /// <returns></returns>
        private void ImpBogotaPlano(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            string StrDC;
            int posicion;
            int longitud;
            string fecha;
            decimal IntValor;
            string IntDocumento;
            string StrDetalle;
            DateTime DatFecha;

            try
            {

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);

                while ((sr.Peek() >= 0))
                {
                    var linea = sr.ReadLine();

                    int IntTipo = 0;

                    posicion = 18;
                    longitud = 8;
                    fecha = linea.Substring(posicion, longitud);
                    DatFecha = Cl_Fecha.FechaDeTexto(fecha, 1, auth.App_Parametros.UsuarioAnyo);

                    posicion = 26;
                    longitud = 10;
                    IntDocumento = linea.Substring(posicion, longitud);

                    posicion = 36;
                    longitud = 15;
                    IntValor = decimal.Parse(linea.Substring(posicion, longitud).Trim());

                    posicion = 53;
                    longitud = 30;
                    StrDetalle = linea.Substring(posicion, longitud).Trim();

                    posicion = 150;
                    longitud = 1;
                    StrDC = linea.Substring(posicion, longitud).Trim();

                    IntTipo = 1;
                    switch (StrDC)
                    {
                        case "D":
                        case "d":
                            {
                                IntValor = IntValor * -1;
                                break;
                            }

                        case "C":
                        case "c":
                            {
                                break;
                            }

                        default:
                            {
                                IntTipo = 0;
                                break;
                            }
                    }

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }

        /// <summary>
        /// Origen ImpCajaSocial
        /// </summary>
        /// <returns></returns>
        private void ImpCajaSocial(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            decimal IntValor = 0;
            string StrTexto, StrDetalle, IntDocumento;
            int IntTipo = 0;
            DateTime? DatFecha = null;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Cuenta", "Fecha", "Descripcion", "Documento", "Oficina", "Valor", "Oficina2", "C/D" };

                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    StrTexto = aDatos[PosFecha].Replace("\"", "");
                    if (string.IsNullOrEmpty(StrTexto))
                        IntTipo = 0;
                    else
                    {
                        IntTipo = 1;
                        DatFecha = Cl_Fecha.FechaDeTexto(StrTexto, 2, auth.App_Parametros.UsuarioAnyo);
                    }

                    IntDocumento = aDatos[PosDocumento].Replace("\"", "");
                    IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    if ((aDatos[PosCD]).ToString().Trim() == "D")
                    {
                        IntValor = IntValor * -1;
                    }

                    IntValor = Math.Round(IntValor, Convert.ToInt32(decimales));

                    StrDetalle = aDatos[PosDetalle].Replace("\"", "");

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpPopular
        /// </summary>
        /// <returns></returns>
        private void ImpPopular(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            decimal IntValor = 0;
            string StrDetalle, IntDocumento;
            int IntTipo = 0;
            DateTime DatFecha;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Fecha", "Hora", "FechaTr", "Transaccion", "Causal", "Descripcion", "Documento", "Origen", "Valor", "ValorE", "ValorCh", "C/D" };

                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);

                    DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 1, auth.App_Parametros.UsuarioAnyo);
                    IntDocumento = aDatos[PosDocumento].ToString().Trim();
                    IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);

                    if ((aDatos[PosCD]).ToString().Trim() == "D")
                    {
                        IntValor = IntValor * -1;
                    }

                    IntValor = Math.Round(IntValor, Convert.ToInt32(decimales));
                    StrDetalle = aDatos[PosDetalle].ToString().Trim();
                    IntTipo = 1;

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }
                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpBbva
        /// </summary>
        /// <returns></returns>
        private void ImpBbva(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            decimal IntValor;
            string IntDocumento;
            string StrDetalle;
            string StrTexto;
            DateTime DatFecha;

            try
            {
                List<string> encabezado = new List<string> { "Tipo", "Banco", "Oficina", "FechaOp", "FechaVal", "Concepto", "ConceptoBbva", "C/D", "valor", "Documento", "Referencia", "Libre" };

                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);

                while ((sr.Peek() >= 0))
                {
                    var linea = sr.ReadLine();

                    PosTipo = 1;
                    int LonTipo = 2;
                    int IntTipo = 0;
                    string StrTipo = linea.Substring(PosTipo, LonTipo);

                    if (StrTipo == "22")
                    {
                        IntTipo = 1;

                        StrTexto = linea.Substring(10, 6);
                        DatFecha = Cl_Fecha.FechaDeTexto(StrTexto, 4, auth.App_Parametros.UsuarioAnyo);

                        StrTexto = linea.Substring(10, 6);
                        IntDocumento = StrTexto;

                        StrTexto = linea.Substring(28, 14);
                        IntValor = Convert.ToDecimal(StrTexto, CultureInfo.InvariantCulture);
                        IntValor = IntValor / 100;
                        IntValor = Math.Round(IntValor, Convert.ToInt32(decimales));

                        StrTexto = linea.Substring(52, 25);
                        StrDetalle = StrTexto;

                        StrTexto = linea.Substring(27, 1);
                        IntTipo = Convert.ToInt32(StrTexto);

                        if (IntTipo == 1)
                        {
                            IntValor = IntValor * -1;
                        }

                        TblExtracto objeto = new TblExtracto();

                        if (IntTipo > 0)
                        {

                            objeto.StrBanco = banco;
                            objeto.StrDocumento = IntDocumento;
                            objeto.IntValor = IntValor;
                            objeto.DatFecha = DatFecha;
                            objeto.StrDetalle = StrDetalle;

                            _ctrl.Insertar(objeto);
                        }
                    }
                }

                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpDavivienda
        /// </summary>
        /// <returns></returns>
        private void ImpDavivienda(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;

            decimal IntValor = 0;
            string IntDocumento = string.Empty, StrDetalle = string.Empty, StrConcepto = string.Empty;
            DateTime? DatFecha = null;

            try
            {
                char delimitador = ';';
                List<string> encabezado = new List<string> { "Tipo", "FechaP", "Cuenta", "Fecha", "Hora", "Terminal", "Documento", "ValorCheque", "Valor", "Espacio1", "Oficina", "Motivo", "Referencia1", "Referencia2", "Saldo", "IndExcento", "VrExcento", "Canal", "CausalD", "Jornada" };

                // Encontrar las posiciones de los encabezados
                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Motivo":
                            PosDetalle = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);

                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);

                    DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha], 1, auth.App_Parametros.UsuarioAnyo);
                    IntDocumento = aDatos[PosDocumento].ToString().Trim();
                    decimal valor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(valor, Convert.ToInt32(decimales));
                    StrDetalle = aDatos[PosDetalle].ToString().Trim();

                    switch (StrDetalle)
                    {
                        case "0001":
                            StrDetalle = "CHEQUE DEVUELTO";
                            break;
                        case "0006":
                            StrDetalle = "TRASLADO DE FONDOS";
                            break;
                        case "0020":
                            StrDetalle = "COBRO EMPRESARIAL";
                            break;
                        case "0028":
                            StrDetalle = "PAGO DE NOMINA";
                            break;
                        case "0064":
                            StrDetalle = "COBRO DEPOSITOS LOCALES";
                            break;
                        case "0065":
                            StrDetalle = "COBRO PROCESO DE NOMINA";
                            break;
                        case "0067":
                            StrDetalle = "COBRO DNR";
                            break;
                        case "0068":
                            StrDetalle = "COBRO CONEXION PANTALLA";
                            break;
                    }

                    StrConcepto = aDatos[PosTipo].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (StrConcepto != "9999")
                    {
                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception e)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpBancolombia
        /// </summary>
        /// <returns></returns>
        private void ImpOccidente(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

            int IntTipo = 0;

            try
            {
                char delimitador = ';';
                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);

                    string Fecha1 = aDatos[3].Replace(".", "");
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(Fecha1, 3, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[16]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[10], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[24].ToString().Trim();

                    IntTipo = 1;

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {
                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        _ctrl.Insertar(objeto);
                    }
                }

                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }

        }
        #endregion

    }

}
