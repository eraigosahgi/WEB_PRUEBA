using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlGeneral;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Usuarios;
using HGICtrlPos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlGeneral.Perfiles;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Cajas/{action}")]
    public class CajasApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.PosCajas;

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblCajas Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                Objeto.StrIdCaja = Objeto.StrIdCaja.Trim();

                //Guardamos registro
                TblCajas tabla = _ctrl.Insertar(Objeto);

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
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblCajas Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas tabla = _ctrl.Actualizar(Objeto);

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


        /// <summary>
        /// Actualiza el estado de la caja en operación
        /// </summary>
        /// <param name="StrIdCaja"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarSeleccionDeCaja(string StrIdCaja, bool estado = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);
                TblCajas datos = _ctrl.Consultar(StrIdCaja);

                if (datos.IntEstado2 != null)
                {
                    datos.IntEstado2 = estado;
                    datos.StrIdUsuarioO = auth.App_Usuario;
                    datos.DatFechaO = DateTime.Now;
                    _ctrl.Edit(datos);
                }

                return Request.CreateResponse(HttpStatusCode.OK, "");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarEstado(TblCajas Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas tabla = _ctrl.ActualizarEstado(Objeto);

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

        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarEstadoC(TblCajas Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas tabla = _ctrl.ActualizarEstadoC(Objeto);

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


        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarEstadoR(TblCajas Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas tabla = _ctrl.ActualizarEstadoR(Objeto);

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

        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarEstadoV(TblCajas Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas tabla = _ctrl.ActualizarEstadoV(Objeto);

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
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);
                Ctrl_UsuariosCaja _ctrluc = new Ctrl_UsuariosCaja(auth);
                Ctrl_VendedoresCaja _ctrlvc = new Ctrl_VendedoresCaja(auth);


                var existe_usuario = _ctrluc.Consultar(codigo_ctrl);
                var existe_vendedor = _ctrlvc.Consultar(codigo_ctrl);


                TblCajas tabla = _ctrl.Consultar(codigo_ctrl);


                if (existe_usuario != null || existe_vendedor != null)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Asegurese de que esta caja no tenga usuario o vendedor asociado");
                }
                else
                {
                    tabla = _ctrl.Eliminar(tabla);
                }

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

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                List<TblCajas> datos = _ctrl.Consultar();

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

        /// <summary>
        /// Consulta el estado de la caja por medio del ID.
        /// </summary>
        /// <param name="StrIdCaja"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarPorId(string StrIdCaja, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);
                TblCajas datos = _ctrl.Consultar(StrIdCaja);

                Ctrl_MovimientosCaja _ctrl_mov = new Ctrl_MovimientosCaja(auth);
                TblMovimientosCaja movcaja = _ctrl_mov.Consultar(StrIdCaja);
                Cl_FuncionesBDErp _bdErp = new Cl_FuncionesBDErp(auth);


                Dictionary<string, decimal> totalesGrupo = _ctrl.GetTotalesxGrupo(StrIdCaja);

                var listas = _ctrl.GetMovimientosxGrupo(StrIdCaja, 1);

                Ctrl_Documentos _doc = new Ctrl_Documentos(auth);

                datos.IntBase = totalesGrupo["baseTotal"];
                datos.IntVentas = totalesGrupo["ventasTotal"];
                datos.IntRecaudos = totalesGrupo["ventasTotal"];
                datos.IntRetiros = totalesGrupo["retirosTotal"];
                datos.IntSaldo = (datos.IntBase + datos.IntVentas) - datos.IntRetiros;

                if (datos.IntEstado.Value)
                {
                    decimal saldo_pago = datos.IntVentas;

                    if (saldo_pago != datos.IntVentas)
                    {
                        datos.IntVentas = saldo_pago;
                        datos.IntSaldo = (datos.IntBase + datos.IntVentas) - datos.IntRetiros;

                        datos = _ctrl.Edit(datos);
                    }

                    if (saldo_pago != movcaja.IntVentas)
                    {
                        movcaja.IntVentas = saldo_pago;
                        movcaja.IntSaldo = (movcaja.IntBase + movcaja.IntVentas) - movcaja.IntRetiros;

                        movcaja = _ctrl_mov.Edit(movcaja);
                    }
                }
                else
                {
                    datos.IntRetiros = 0;
                    datos.IntVentas = 0;
                    datos.IntRecaudos = 0;
                    datos.IntSaldo = (datos.IntBase + datos.IntVentas) - datos.IntRetiros;

                    datos = _ctrl.Edit(datos);
                }

                datos.IntBase = totalesGrupo["baseTotal"];
                datos.IntVentas = totalesGrupo["ventasTotal"];
                datos.IntRecaudos = totalesGrupo["ventasTotal"]; 
                datos.IntRetiros = totalesGrupo["retirosTotal"];
                datos.IntSaldo = (datos.IntBase + datos.IntVentas) - datos.IntRetiros;

                var datosConvertidos = Convertir(datos);
                var datosJson = JObject.FromObject(datosConvertidos);

                //Valor por Grupos
                datosJson["Efectivo"] = totalesGrupo["Efectivo"];
                datosJson["Cheque"] = totalesGrupo["Cheque"];
                datosJson["Transferencia"] = totalesGrupo["Transferencia"];
                datosJson["Tarjeta"] = totalesGrupo["Tarjeta"];
                datosJson["VentaCredito"] = totalesGrupo["VentaCredito"];
                datosJson["Bono"] = totalesGrupo["Bono"];
                datosJson["Vale"] = totalesGrupo["Vale"];
                datosJson["Otros"] = totalesGrupo["Otros"];
                datosJson["Consignacion"] = totalesGrupo["Consignacion"];
                datosJson["Domicilios"] = totalesGrupo["Domicilios"];
                datosJson["Devoluciones"] = totalesGrupo["Devoluciones"];

                datosJson["ListaVentas"] = JArray.FromObject(listas.Ventas);
                datosJson["ListaRecaudos"] = JArray.FromObject(listas.Recaudos);
                datosJson["ListaEgresos"] = JArray.FromObject(listas.Egresos);
                datosJson["ListaDevoluciones"] = JArray.FromObject(listas.Devoluciones);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = datosJson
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


        /// <summary>
        /// Consulta el estado de la caja por medio del ID. para luego validar si se puede seleccionar
        /// </summary>
        /// <param name="StrIdCaja"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage SeleccionarCaja(string StrIdCaja)
        {
            string mensaje = string.Empty;
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);
                TblCajas datos = _ctrl.Consultar(StrIdCaja);



                if (datos.IntEstado2 == null || datos.IntEstado2.Value == false)
                {
                    datos.IntEstado2 = true;
                    datos.StrIdUsuarioO = auth.App_Usuario;
                    datos.DatFechaO = DateTime.Now;
                    _ctrl.Edit(datos);
                }
                else
                {
                    if (datos.StrIdUsuarioO != auth.App_Usuario)
                    {
                        mensaje = string.Format(@"La caja se encuentra en operación por:
                                              Usuario: {0}
                                              Fecha  : {1}
                                              ", datos.StrIdUsuarioO, datos.DatFechaO.Value.ToString(Cl_Fecha.formato_fecha_hora));

                        Ctrl_UsuariosPerfil ctrl = new Ctrl_UsuariosPerfil(auth);
                        var perfil = ctrl.ConsultarPerfilUsuario(auth.App_Usuario, "01");

                        if (perfil != null || datos.IntEstado == false)
                        {
                            mensaje += "Desea cerrar la operación de esta caja?";
                        }
                    }
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, mensaje);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Consulta lista de cajas con soporte para filtrar y paginar con dxLookup de DevExtreme.
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="skip">Cantidad de elementos a ignorar</param>
        /// <param name="take">Cantidad de elementos a obtener</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Retorna objeto con lista de cajas</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true, bool activas = true, bool estados = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Cajas _objeto = new Ctrl_Cajas(auth);

                // Consultar cajas
                var resultado = _objeto.Obtener(loadOptions);

                if (activas == false && estados == false)
                {
                    // Convertir en lista
                    var cajas = resultado.data.OfType<dynamic>().ToList();

                    // Definir variable
                    List<dynamic> resulto_filtrado = new List<dynamic>();

                    // Recorrer lista de cajas
                    foreach (var item in cajas)
                    {
                        // Create a new dynamic ExpandoObject
                        dynamic nueva_caja = new ExpandoObject();

                        try
                        {
                            // Validar si la caja está activa o abierta
                            if (item.IntActiva.Equals(false) || item.IntEstado.Equals(false))
                            {
                                // Datos para caja deshabilitada
                                nueva_caja.StrIdCaja = item.StrIdCaja;
                                nueva_caja.StrDescripcion = item.StrDescripcion;
                                nueva_caja.IntActiva = item.IntActiva;
                                nueva_caja.IntEstado = item.IntEstado;
                                nueva_caja.disabled = true;
                            }
                            else
                            {
                                // Datos para caja habilitada
                                nueva_caja.StrIdCaja = item.StrIdCaja;
                                nueva_caja.StrDescripcion = item.StrDescripcion;
                                nueva_caja.IntActiva = item.IntActiva;
                                nueva_caja.IntEstado = item.IntEstado;
                                nueva_caja.disabled = false;
                            }
                        }
                        catch (Exception)
                        {

                            nueva_caja.StrIdCaja = item.StrIdCaja;
                            nueva_caja.StrDescripcion = item.StrDescripcion;
                            nueva_caja.IntActiva = false;
                            nueva_caja.IntEstado = item.IntEstado;
                            nueva_caja.disabled = true;
                        }

                        // Agregar caja a la lista
                        resulto_filtrado.Add(nueva_caja);
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, resulto_filtrado);
                }
                else if (activas == false && estados == true)
                {
                    // Convertir en lista
                    var cajas = resultado.data.OfType<dynamic>().ToList();

                    // Definir variable
                    List<dynamic> resulto_filtrado = new List<dynamic>();

                    // Recorrer lista de cajas
                    foreach (var item in cajas)
                    {
                        // Create a new dynamic ExpandoObject
                        dynamic nueva_caja = new ExpandoObject();

                        // Validar si la caja está activa o abierta
                        try
                        {
                            if (item.IntActiva)
                            {
                                // Datos para caja habilitada
                                nueva_caja.StrIdCaja = item.StrIdCaja;
                                nueva_caja.StrDescripcion = item.StrDescripcion;
                                nueva_caja.IntActiva = item.IntActiva;
                                nueva_caja.IntEstado = item.IntEstado;
                                nueva_caja.disabled = false;
                            }
                            else
                            {
                                // Datos para caja deshabilitada
                                nueva_caja.StrIdCaja = item.StrIdCaja;
                                nueva_caja.StrDescripcion = item.StrDescripcion;
                                nueva_caja.IntActiva = item.IntActiva;
                                nueva_caja.IntEstado = item.IntEstado;
                                nueva_caja.disabled = true;

                            }
                        }
                        catch (Exception)
                        {
                            nueva_caja.StrIdCaja = item.StrIdCaja;
                            nueva_caja.StrDescripcion = item.StrDescripcion;
                            nueva_caja.IntActiva = false;
                            nueva_caja.IntEstado = item.IntEstado;
                            nueva_caja.disabled = true;

                        }

                        // Agregar caja a la lista
                        resulto_filtrado.Add(nueva_caja);
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, resulto_filtrado);

                }

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Cajas _objeto = new Ctrl_Cajas(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de cajas con soporte para filtrar y paginar con dxLookup de DevExtreme.
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="skip">Cantidad de elementos a ignorar</param>
        /// <param name="take">Cantidad de elementos a obtener</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Retorna objeto con lista de cajas</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarAsignado(bool valida_permiso = true, bool activas = true, bool estados = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Cajas _objeto = new Ctrl_Cajas(auth);
                var datos = _objeto.ObtenerAsignado(auth.App_Usuario);

                if (activas == false && estados == false)
                {
                    // Convertir en lista
                    var cajas = datos.OfType<dynamic>().ToList();

                    // Definir variable
                    List<dynamic> resulto_filtrado = new List<dynamic>();

                    // Recorrer lista de cajas
                    foreach (var item in cajas)
                    {
                        // Create a new dynamic ExpandoObject
                        dynamic nueva_caja = new ExpandoObject();

                        // Validar si la caja está activa o abierta
                        if (item.IntActiva.Equals(false) || item.IntEstado.Equals(false))
                        {
                            // Datos para caja deshabilitada
                            nueva_caja.StrIdCaja = item.StrIdCaja;
                            nueva_caja.StrDescripcion = item.StrDescripcion;
                            nueva_caja.IntActiva = item.IntActiva;
                            nueva_caja.IntEstado = item.IntEstado;
                            nueva_caja.disabled = true;
                        }
                        else
                        {
                            // Datos para caja habilitada
                            nueva_caja.StrIdCaja = item.StrIdCaja;
                            nueva_caja.StrDescripcion = item.StrDescripcion;
                            nueva_caja.IntActiva = item.IntActiva;
                            nueva_caja.IntEstado = item.IntEstado;
                            nueva_caja.disabled = false;
                        }

                        // Agregar caja a la lista
                        resulto_filtrado.Add(nueva_caja);
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, resulto_filtrado);
                }
                else if (activas == false && estados == true)
                {
                    // Convertir en lista
                    var cajas = datos.OfType<dynamic>().ToList();

                    // Definir variable
                    List<dynamic> resulto_filtrado = new List<dynamic>();

                    // Recorrer lista de cajas
                    foreach (var item in cajas)
                    {
                        // Create a new dynamic ExpandoObject
                        dynamic nueva_caja = new ExpandoObject();

                        // Validar si la caja está activa o abierta
                        if (item.IntActiva.Equals(false))
                        {
                            // Datos para caja deshabilitada
                            nueva_caja.StrIdCaja = item.StrIdCaja;
                            nueva_caja.StrDescripcion = item.StrDescripcion;
                            nueva_caja.IntActiva = item.IntActiva;
                            nueva_caja.IntEstado = item.IntEstado;
                            nueva_caja.disabled = true;
                        }
                        else
                        {
                            // Datos para caja habilitada
                            nueva_caja.StrIdCaja = item.StrIdCaja;
                            nueva_caja.StrDescripcion = item.StrDescripcion;
                            nueva_caja.IntActiva = item.IntActiva;
                            nueva_caja.IntEstado = item.IntEstado;
                            nueva_caja.disabled = false;
                        }

                        // Agregar caja a la lista
                        resulto_filtrado.Add(nueva_caja);
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, resulto_filtrado);
                }

                var result = Convertir(datos);

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta los movimientos por el grupo indicado
        /// </summary>
        /// <param name="StrIdCaja"></param>
        /// <param name="grupo"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage MovimientosporGrupo(string StrIdCaja,int grupo, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);
                TblCajas datos = _ctrl.Consultar(StrIdCaja);

                Ctrl_MovimientosCaja _ctrl_mov = new Ctrl_MovimientosCaja(auth);
                TblMovimientosCaja movcaja = _ctrl_mov.Consultar(StrIdCaja);
                Cl_FuncionesBDErp _bdErp = new Cl_FuncionesBDErp(auth);

                var listas = _ctrl.GetMovimientosxGrupo(StrIdCaja, grupo);

                Ctrl_Documentos _doc = new Ctrl_Documentos(auth);

                var datosJson = new JObject();

                //Valor por Grupos

                datosJson["ListaVentas"] = JArray.FromObject(listas.Ventas);
                datosJson["ListaRecaudos"] = JArray.FromObject(listas.Recaudos);
                datosJson["ListaEgresos"] = JArray.FromObject(listas.Egresos);
                datosJson["ListaDevoluciones"] = JArray.FromObject(listas.Devoluciones);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = datosJson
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
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblCajas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblCajas> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdCaja,
                res.StrDescripcion,
                res.IntActiva,
                res.IntEstado,
                res.IntActivaTope,
                res.IntValorTope,
                res.IntBase,
                res.IntVentas,
                res.IntRecaudos,
                res.IntRetiros,
                res.IntSaldo,
                res.DatFechaA,
                res.StrIdUsuarioA,
                res.DatFechaC,
                res.StrIdUsuarioC,
                res.IntEstado2,
                res.StrIdUsuarioO,
                res.Intturno,
                res.DatFechaO,
                res.IntPermiteCierreSaldo,
                res.IdSeguridad,
                res.IntTopeRetiro,
                res.StrPlacaCaja,
                res.StrUbicacionCaja,
                res.StrTipoCaja,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblCajas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblCajas res)
        {

            object resultado = new
            {
                res.StrIdCaja,
                res.StrDescripcion,
                res.IntActiva,
                res.IntEstado,
                res.IntActivaTope,
                res.IntValorTope,
                res.IntBase,
                res.IntVentas,
                res.IntRecaudos,
                res.IntRetiros,
                res.IntSaldo,
                res.DatFechaA,
                res.StrIdUsuarioA,
                res.DatFechaC,
                res.StrIdUsuarioC,
                res.IntEstado2,
                res.StrIdUsuarioO,
                res.Intturno,
                res.DatFechaO,
                res.IntPermiteCierreSaldo,
                res.IdSeguridad,
                res.IntTopeRetiro,
                res.StrPlacaCaja,
                res.StrUbicacionCaja,
                res.StrTipoCaja,
            };

            return resultado;
        }

        #endregion
    }
}
