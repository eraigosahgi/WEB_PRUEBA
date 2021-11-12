using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
//using HGICtrlGeneral.Localizacion;
using WebApi.Jwt.Filters;
using static HGICtrlGeneral.Terceros.Ctrl_Terceros;

namespace HGIWebApi.ApiControllers
{
    public class TerceroApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Terceros;
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 25:
                    CodigoOpcion = CodigosPermisos.NomEmpresas;//Permiso Nómina
                    break;

                case 24:
                    CodigoOpcion = CodigosPermisos.ConTerceros;//Permiso Contable
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Terceros; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                List<TblTerceros> terceros = new List<TblTerceros>();
                object terceros_genericos = null;

                object resultado;

                if (valida_permiso)
                {
                    terceros = _tercero.Consultar();
                }
                else
                {
                    terceros_genericos = _tercero.ConsultarControlGenerico();
                }


                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = terceros.Select(d => new
                        {
                            d.IdSeguridad,
                            d.StrIdTercero,
                            d.IntDv,
                            Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                            d.StrApellido1,
                            d.StrApellido2,
                            d.StrNombre,
                            d.StrNombre1,
                            d.StrNombre2,
                            d.StrNombreComercial,
                            d.DatFechaIngreso,
                            d.DatFechaAct,
                            d.StrDireccion,
                            d.StrTelefono,
                            d.StrCelular,
                            d.IntTipoTercero,
                            d.StrVendedor,
                            d.StrCiudad,
                            //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                            d.StrTipoId,
                            d.IntTipoPersona,
                            d.StrMailFE,
                            d.StrMail,
                            d.StrWeb,
                            d.StrFax,
                            d.StrCodPostal,
                            d.IntRegimen,
                            d.StrActividadEco,
                            d.IntResp05,
                            d.IntResp07,
                            d.IntResp09,
                            d.IntResp35,
                            d.IntAutoRetenedor,
                            d.IntGranContribuyente,
                            d.StrParametro1,
                            d.IntTEstado,
                            d.StrLineaNegocio,
                            d.StrSector,
                            d.StrSucursal,
                            d.StrBarrio,
                            d.StrCuenta,
                            d.StrEntidad,
                            d.StrCiudadBanco,
                            d.StrCodigoBanco,
                            d.IntTipoCuenta,
                            d.StrDireccion2,
                            d.DatFechaRetiro,
                            d.StrCausaRetiro,
                            d.IntDescuento,
                            d.IntPorGenDocAux,
                            d.IntRetenedorIca,
                            d.IntNoManejaBasesReteIva,
                            d.IntNoManejaBases,
                            d.IntContratoEstabilidad,
                            d.StrOtrosDatos

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = terceros_genericos;
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }


        // Consultas de los Grids en el tab Movimiento

        #region ConsultarTabMovimientos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarMovimientos")]
        public HttpResponseMessage ConsultarMovimientos(string id_tercero, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Terceros _objeto = new Ctrl_Terceros(auth);

                // var datos = _objeto.ConsultarMovimientos(id_tercero);

                List<Sp_Movimiento_Tercero> lista_Movimientos = new List<Sp_Movimiento_Tercero>();

                Sp_Movimiento_Tercero Movimiento = new Sp_Movimiento_Tercero();

                Movimiento.Transaccion = 0;
                Movimiento.Descripcion = "Saldo Inicial";
                Movimiento.Documento = "1";
                Movimiento.DocRef = "2";
                //Movimiento.Fecha = "yy-mm-dd";
                Movimiento.Valor = 1000;
                Movimiento.Iva = 2000;
                Movimiento.Total = 3000;


                lista_Movimientos.Add(Movimiento);
                Movimiento = new Sp_Movimiento_Tercero();

                Movimiento.Transaccion = 1;
                Movimiento.Descripcion = "Saldo Final";
                Movimiento.Documento = "2";
                Movimiento.DocRef = "3";
                //Movimiento.Fecha = "yy-mm-dd";
                Movimiento.Valor = 4000;
                Movimiento.Iva = 1000;
                Movimiento.Total = 5000;


                lista_Movimientos.Add(Movimiento);

                var resultado = lista_Movimientos;
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class Sp_Movimiento_Tercero
        {
            public Guid IdSeguridad { get; set; }
            public int Transaccion { get; set; }
            public string Descripcion { get; set; }
            public string Documento { get; set; }
            public string DocRef { get; set; }
            public DateTime Fecha { get; set; }
            public decimal Valor { get; set; }
            public decimal Iva { get; set; }
            public decimal Total { get; set; }

        }

        #endregion

        #region ConsultarSubTabProductos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarProductos")]
        public HttpResponseMessage ConsultarProductos(string id_tercero, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Terceros _objeto = new Ctrl_Terceros(auth);

                // var datos = _objeto.ConsultarMovimientos(id_tercero);

                List<Sp_Producto_Tercero> lista_Productos = new List<Sp_Producto_Tercero>();

                Sp_Producto_Tercero Producto = new Sp_Producto_Tercero();

                Producto.producto = 0;
                Producto.descripcion = "Paquete de papas";
                Producto.cantidad = 1;
                Producto.valor = 1000;
                Producto.costo = 100;


                lista_Productos.Add(Producto);
                Producto = new Sp_Producto_Tercero();


                Producto.producto = 1;
                Producto.descripcion = "Paquete de Doritos";
                Producto.cantidad = 1;
                Producto.valor = 2000;
                Producto.costo = 2000;


                lista_Productos.Add(Producto);

                var resultado = lista_Productos;
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class Sp_Producto_Tercero
        {
            public Guid IdSeguridad { get; set; }
            public int producto { get; set; }
            public string descripcion { get; set; }
            public int cantidad { get; set; }
            public decimal valor { get; set; }
            public decimal costo { get; set; }

        }

        #endregion

        #region ConsultarSubTabPagos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarPagos")]
        public HttpResponseMessage ConsultarPagos(string id_tercero, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Terceros _objeto = new Ctrl_Terceros(auth);

                // var datos = _objeto.ConsultarMovimientos(id_tercero);

                List<Sp_Pagos_Tercero> lista_Pagos = new List<Sp_Pagos_Tercero>();

                Sp_Pagos_Tercero Pago = new Sp_Pagos_Tercero();

                Pago.transaccion = 2;
                Pago.descripcionn = "Prueba";
                Pago.documentoo = "Ojalá que funcione";
                //Pago.fecha = "yy-mm-dd";
                Pago.conceptoo = "No sé que escribir I";
                Pago.valorr = 1000;


                lista_Pagos.Add(Pago);
                Pago = new Sp_Pagos_Tercero();


                Pago.transaccion = 3;
                Pago.descripcionn = "Prueba I";
                Pago.documentoo = "Ojalá que funcione II";
                //Pago.fecha = "yy-mm-dd";
                Pago.conceptoo = "No sé que escribir II";
                Pago.valorr = 2000;


                lista_Pagos.Add(Pago);

                var resultado = lista_Pagos;
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class Sp_Pagos_Tercero
        {
            public Guid IdSeguridad { get; set; }
            public int transaccion { get; set; }
            public string descripcionn { get; set; }
            public string documentoo { get; set; }
            public DateTime fecha { get; set; }
            public string conceptoo { get; set; }
            public decimal valorr { get; set; }

        }

        #endregion

        //****************************************



        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_identificacion, bool valida_permiso = true)
        {
            try
            {

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

                object resultado;

                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = new
                        {
                            tercero.IdSeguridad,
                            tercero.StrIdTercero,
                            tercero.IntDv,
                            Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                            tercero.StrApellido1,
                            tercero.StrApellido2,
                            tercero.StrNombre,
                            tercero.StrNombre1,
                            tercero.StrNombre2,
                            tercero.StrNombreComercial,
                            tercero.DatFechaIngreso,
                            tercero.DatFechaAct,
                            tercero.StrDireccion,
                            tercero.StrTelefono,
                            tercero.StrCelular,
                            tercero.IntTipoTercero,
                            tercero.StrVendedor,
                            tercero.StrCiudad,
                            //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                            tercero.StrTipoId,
                            tercero.IntTipoPersona,
                            tercero.StrMailFE,
                            tercero.StrMail,
                            tercero.StrWeb,
                            tercero.StrFax,
                            tercero.StrCodPostal,
                            tercero.IntRegimen,
                            tercero.StrActividadEco,
                            tercero.IntResp05,
                            tercero.IntResp07,
                            tercero.IntResp09,
                            tercero.IntResp35,
                            tercero.IntAutoRetenedor,
                            tercero.IntGranContribuyente,
                            tercero.StrParametro1,
                            tercero.IntTEstado,
                            tercero.StrLineaNegocio,
                            tercero.StrSector,
                            tercero.StrSucursal,
                            tercero.StrBarrio,
                            tercero.StrCuenta,
                            tercero.StrEntidad,
                            tercero.StrCiudadBanco,
                            tercero.StrCodigoBanco,
                            tercero.IntTipoCuenta,
                            tercero.StrDireccion2,
                            tercero.DatFechaRetiro,
                            tercero.StrCausaRetiro,
                            tercero.IntDescuento,
                            tercero.IntPorGenDocAux,
                            tercero.IntRetenedorIca,
                            tercero.IntNoManejaBasesReteIva,
                            tercero.IntNoManejaBases,
                            tercero.IntContratoEstabilidad,
                            tercero.StrOtrosDatos
                        }
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        Codigo = tercero.StrIdTercero,
                        Descripcion = tercero.StrNombre,
                        IdSeguridad = tercero.IdSeguridad
                    };

                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }



        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarConPaginacion")]
        public HttpResponseMessage ConsultarConPaginacion(int desde, int hasta)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                List<TblTerceros> Terceros = _tercero.ConsultarConPaginacion(desde, hasta);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = Terceros.Select(d => new
                    {
                        d.IdSeguridad,
                        d.StrIdTercero,
                        Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                        d.IntDv,
                        StrApellido1 = (string.IsNullOrEmpty(d.StrApellido1)) ? string.Empty : d.StrApellido1,
                        StrApellido2 = (string.IsNullOrEmpty(d.StrApellido2)) ? string.Empty : d.StrApellido2,
                        d.StrNombre,
                        StrNombre1 = (string.IsNullOrEmpty(d.StrNombre1)) ? string.Empty : d.StrNombre1,
                        StrNombre2 = (string.IsNullOrEmpty(d.StrNombre2)) ? string.Empty : d.StrNombre2,
                        d.StrNombreComercial,
                        d.DatFechaIngreso,
                        d.DatFechaAct,
                        d.StrDireccion,
                        d.StrTelefono,
                        d.StrCelular,
                        d.IntTipoTercero,
                        d.StrVendedor,
                        d.StrCiudad,
                        //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        d.StrTipoId,
                        d.IntTipoPersona,
                        d.StrMailFE,
                        d.StrMail,
                        d.StrWeb,
                        d.StrFax,
                        d.StrCodPostal,
                        d.IntRegimen,
                        d.StrActividadEco,
                        d.IntResp05,
                        d.IntResp07,
                        d.IntResp09,
                        d.IntResp35,
                        d.IntAutoRetenedor,
                        d.IntGranContribuyente,
                        d.StrParametro1,
                        d.IntTEstado,
                        d.StrLineaNegocio,
                        d.StrSector,
                        d.StrSucursal,
                        d.StrBarrio,
                        d.StrCuenta,
                        d.StrEntidad,
                        d.StrCiudadBanco,
                        d.StrCodigoBanco,
                        d.IntTipoCuenta,
                        d.StrDireccion2,
                        d.DatFechaRetiro,
                        d.StrCausaRetiro,
                        d.IntDescuento,
                        d.IntPorGenDocAux,
                        d.IntRetenedorIca,
                        d.IntNoManejaBasesReteIva,
                        d.IntNoManejaBases,
                        d.IntContratoEstabilidad,
                        d.StrOtrosDatos

                    })
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }



        /// Consulta de Empresas y Terceros
        #region Empresas_Terceros
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarIdentificacion")]
        public HttpResponseMessage ConsultarIdentificacion(string Codigo_Tercero)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_EmpresasTerceros _Tercero = new Ctrl_EmpresasTerceros(auth);

                List<TblTerceros> tercero = _Tercero.Consultar_Identificacion(Codigo_Tercero);

                object resultado;
                //Resultado de validación con permisos
                resultado = tercero.Select(d => new
                {
                    d.IdSeguridad,
                    d.StrIdTercero,
                    Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                    d.IntDv,
                    StrApellido1 = (string.IsNullOrEmpty(d.StrApellido1)) ? string.Empty : d.StrApellido1,
                    StrApellido2 = (string.IsNullOrEmpty(d.StrApellido2)) ? string.Empty : d.StrApellido2,
                    d.StrNombre,
                    StrNombre1 = (string.IsNullOrEmpty(d.StrNombre1)) ? string.Empty : d.StrNombre1,
                    StrNombre2 = (string.IsNullOrEmpty(d.StrNombre2)) ? string.Empty : d.StrNombre2,
                    d.StrNombreComercial,
                    d.DatFechaIngreso,
                    d.DatFechaAct,
                    d.StrDireccion,
                    d.StrTelefono,
                    d.StrCelular,
                    d.IntTipoTercero,
                    d.StrVendedor,
                    d.StrCiudad,
                    //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                    d.StrTipoId,
                    d.IntTipoPersona,
                    d.StrMailFE,
                    d.StrMail,
                    d.StrWeb,
                    d.StrFax,
                    d.StrCodPostal,
                    d.IntRegimen,
                    d.StrActividadEco,
                    d.IntResp05,
                    d.IntResp07,
                    d.IntResp09,
                    d.IntResp35,
                    d.IntAutoRetenedor,
                    d.IntGranContribuyente,
                    d.StrParametro1,
                    d.IntTEstado,
                    d.StrLineaNegocio,
                    d.StrSector,
                    d.StrSucursal,
                    d.StrBarrio,
                    d.StrCuenta,
                    d.StrEntidad,
                    d.StrCiudadBanco,
                    d.StrCodigoBanco,
                    d.IntTipoCuenta,
                    d.StrDireccion2,
                    d.DatFechaRetiro,
                    d.StrCausaRetiro,
                    d.IntDescuento,
                    d.IntPorGenDocAux,
                    d.IntRetenedorIca,
                    d.IntNoManejaBasesReteIva,
                    d.IntNoManejaBases,
                    d.IntContratoEstabilidad,
                    d.StrOtrosDatos

                });



                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        #endregion

        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Terceros/Actualizar")]
        public HttpResponseMessage Actualizar(TblTerceros TblTercero)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);


                //Guardamos registro
                TblTerceros tercero = _tercero.Actualizar(TblTercero);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new



                    {
                        Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                        tercero.StrIdTercero,
                        tercero.StrTipoId,
                        tercero.IntTipoPersona,
                        tercero.IntDv,
                        tercero.StrApellido1,
                        tercero.StrApellido2,
                        tercero.StrNombre,
                        tercero.StrNombre1,
                        tercero.StrNombre2,
                        tercero.StrNombreComercial,
                        tercero.StrDireccion,
                        tercero.StrMail,
                        tercero.StrMailFE,
                        tercero.StrCiudad,
                        tercero.StrLineaNegocio,
                        tercero.DatFechaIngreso,
                        tercero.StrTelefono,
                        tercero.StrWeb,
                        tercero.DatFechaAct,
                        tercero.StrCelular,
                        tercero.StrFax,
                        tercero.StrCodPostal,
                        tercero.IntTEstado,
                        tercero.IntRegimen,
                        tercero.IntResp05,
                        tercero.IntResp07,
                        tercero.IntResp09,
                        tercero.IntResp35,
                        tercero.IntAutoRetenedor,
                        tercero.IntGranContribuyente,
                        tercero.StrActividadEco,
                        tercero.IntTipoTercero,
                        tercero.StrSector,
                        tercero.StrSucursal,
                        tercero.StrBarrio,
                        tercero.StrVendedor,
                        tercero.StrCuenta,
                        tercero.IntTipoCuenta,
                        tercero.StrEntidad,
                        tercero.StrCiudadBanco,
                        tercero.StrCodigoBanco,
                        tercero.IntDescuento,
                        tercero.StrCausaRetiro,
                        tercero.IntPorGenDocAux,
                        tercero.StrDireccion2,
                        tercero.DatFechaRetiro,
                        //tercero.IntMarcado,
                        //tercero.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //tercero.IntSms,
                        //tercero.IntMail,
                        //tercero.IntTelefono,
                        //tercero.IntDireccion,
                        //tercero.IntRegimenFiscal,
                        tercero.IntRetenedorIca,
                        tercero.IntNoManejaBasesReteIva,
                        tercero.IntNoManejaBases,
                        tercero.IntContratoEstabilidad,
                        tercero.StrOtrosDatos,
                        tercero.IdSeguridad,
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Terceros/Insertar")]
        public HttpResponseMessage Insertar(TblTerceros TblTercero)
        {

            try
            {

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                //Guardamos registro
                TblTerceros tercero = _tercero.Insertar(TblTercero);

                HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
                TblCiudades ciudad = _ciudad.Consultar(TblTercero.StrCiudad);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                        tercero.StrIdTercero,
                        tercero.StrTipoId,
                        tercero.IntTipoPersona,
                        tercero.IntDv,
                        tercero.StrApellido1,
                        tercero.StrApellido2,
                        tercero.StrNombre,
                        tercero.StrNombre1,
                        tercero.StrNombre2,
                        tercero.StrNombreComercial,
                        tercero.StrDireccion,
                        tercero.StrMail,
                        tercero.StrMailFE,
                        tercero.StrCiudad,
                        tercero.StrLineaNegocio,
                        tercero.DatFechaIngreso,
                        tercero.StrTelefono,
                        tercero.StrWeb,
                        tercero.DatFechaAct,
                        tercero.StrCelular,
                        tercero.StrFax,
                        tercero.StrCodPostal,
                        tercero.IntTEstado,
                        tercero.IntRegimen,
                        tercero.IntResp05,
                        tercero.IntResp07,
                        tercero.IntResp09,
                        tercero.IntResp35,
                        tercero.IntAutoRetenedor,
                        tercero.IntGranContribuyente,
                        tercero.StrActividadEco,
                        tercero.IntTipoTercero,
                        tercero.StrSector,
                        tercero.StrSucursal,
                        tercero.StrBarrio,
                        tercero.StrVendedor,
                        tercero.StrCuenta,
                        tercero.IntTipoCuenta,
                        tercero.StrEntidad,
                        tercero.StrCiudadBanco,
                        tercero.StrCodigoBanco,
                        tercero.IntDescuento,
                        tercero.StrCausaRetiro,
                        tercero.IntPorGenDocAux,
                        tercero.StrDireccion2,
                        tercero.DatFechaRetiro,
                        //tercero.IntMarcado,
                        //tercero.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //tercero.IntSms,
                        //tercero.IntMail,
                        //tercero.IntTelefono,
                        //tercero.IntDireccion,
                        //tercero.IntRegimenFiscal,
                        tercero.IntRetenedorIca,
                        tercero.IntNoManejaBasesReteIva,
                        tercero.IntNoManejaBases,
                        tercero.IntContratoEstabilidad,
                        tercero.StrOtrosDatos,
                        tercero.IdSeguridad,
                    }
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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
        [Route("api/Terceros/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_identificacion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

                tercero = _tercero.Eliminar(tercero);

                if (tercero == null)
                    throw new ApplicationException(string.Format("No se eliminó el registro {0}", codigo_identificacion));

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        tercero.IdSeguridad,
                        tercero.StrIdTercero,
                        tercero.IntDv,
                        Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                        tercero.StrApellido1,
                        tercero.StrApellido2,
                        tercero.StrNombre,
                        tercero.StrNombre1,
                        tercero.StrNombre2,
                        tercero.StrNombreComercial,
                        tercero.DatFechaIngreso,
                        tercero.DatFechaAct,
                        tercero.StrDireccion,
                        tercero.StrTelefono,
                        tercero.StrCelular,
                        tercero.IntTipoTercero,
                        tercero.StrVendedor,
                        tercero.StrCiudad,
                        ////Nombre_ciudad = tercero.TblCiudades.StrDescripcion,
                        tercero.StrTipoId,
                        tercero.IntTipoPersona,
                        tercero.StrMailFE,
                        tercero.StrMail,
                        tercero.StrWeb,
                        tercero.StrFax,
                        tercero.StrCodPostal,
                        tercero.IntRegimen,
                        tercero.StrActividadEco,
                        tercero.IntResp05,
                        tercero.IntResp07,
                        tercero.IntResp09,
                        tercero.IntResp35,
                        tercero.IntAutoRetenedor,
                        tercero.IntGranContribuyente,
                        tercero.StrParametro1,
                        tercero.IntTEstado,
                        tercero.StrLineaNegocio
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConfiguracionTerceroDocumento")]
        public HttpResponseMessage ConfiguracionTerceroDocumento(string codigo_identificacion)
        {
            try
            {

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        tercero.StrIdTercero,
                        tercero.StrNombre,
                    }
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarConPaginacionCG")]
        public HttpResponseMessage ConsultarConPaginacionCG(int desde, int hasta)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                List<TblTerceros> Terceros = _tercero.ConsultarConPaginacion(desde, hasta);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = Terceros.Select(d => new
                    {
                        Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                        d.StrIdTercero,
                        d.StrTipoId,
                        d.IntTipoPersona,
                        d.IntDv,
                        d.StrApellido1,
                        d.StrApellido2,
                        d.StrNombre,
                        d.StrNombre1,
                        d.StrNombre2,
                        d.StrNombreComercial,
                        d.StrDireccion,
                        d.StrMail,
                        d.StrMailFE,
                        d.StrCiudad,
                        d.StrLineaNegocio,
                        d.DatFechaIngreso,
                        d.StrTelefono,
                        d.StrWeb,
                        d.DatFechaAct,
                        d.StrCelular,
                        d.StrFax,
                        d.StrCodPostal,
                        d.IntTEstado,
                        d.IntRegimen,
                        d.IntResp05,
                        d.IntResp07,
                        d.IntResp09,
                        d.IntResp35,
                        d.IntAutoRetenedor,
                        d.IntGranContribuyente,
                        d.StrActividadEco,
                        d.IntTipoTercero,
                        d.StrSector,
                        d.StrSucursal,
                        d.StrBarrio,
                        d.StrVendedor,
                        d.StrCuenta,
                        d.IntTipoCuenta,
                        d.StrEntidad,
                        d.StrCiudadBanco,
                        d.StrCodigoBanco,
                        d.IntDescuento,
                        d.StrCausaRetiro,
                        d.IntPorGenDocAux,
                        d.StrDireccion2,
                        d.DatFechaRetiro,
                        //d.IntMarcado,
                        //d.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //d.IntSms,
                        //d.IntMail,
                        //d.IntTelefono,
                        //d.IntDireccion,
                        //d.IntRegimenFiscal,
                        d.IntRetenedorIca,
                        d.IntNoManejaBasesReteIva,
                        d.IntNoManejaBases,
                        d.IntContratoEstabilidad,
                        d.StrOtrosDatos,
                        d.IdSeguridad,

                    })
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }


        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/CalcularDv")]
        public HttpResponseMessage CalcularDv(string codigo_identificacion)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                var resultado = new
                {
                    dv = Cl_Generales.CalculoDv(codigo_identificacion)
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }


    }
}