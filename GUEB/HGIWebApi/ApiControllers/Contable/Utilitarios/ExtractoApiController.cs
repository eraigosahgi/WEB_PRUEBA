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


        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Importar(string banco, string origen, string ruta, int decimales)
        {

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
                        break;
                    case "Bogota":
                        break;
                    case "Caja Social":
                        break;
                    case "Popular":
                        break;
                    case "Bbva":
                        break;
                    case "Davivienda":
                        break;
                    case "Occidente":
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
        private static object ImpBancolombia(string banco, string ruta, int decimales, ModeloAutenticacion auth)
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
                        default:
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
            catch (Exception e)
            {
                if (e.Message.Contains("No se puede reconocer la cadena como valor DateTime válido."))
                {
                    throw new ApplicationException("Formato no compatible");
                }
                else
                {
                    throw e;
                }
            }

            return true;
        }



        /// <summary>
        /// Origen ImpBancolombiaLeg
        /// </summary>
        /// <returns></returns>
        private static object ImpBancolombiaLeg(string banco, string ruta, int decimales, ModeloAutenticacion auth)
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
                        default:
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

                    if (aDatos.Length != encabezado.Count)
                    {
                        throw new ApplicationException("Formato no compatible");
                    }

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
            catch (Exception e)
            {
                if (e.Message.Contains("No se puede reconocer la cadena como valor DateTime válido."))
                {
                    throw new ApplicationException("Formato no compatible");
                }
                else
                {
                    throw e;
                }
            }

            return true;
        }
        #endregion



    }

}
