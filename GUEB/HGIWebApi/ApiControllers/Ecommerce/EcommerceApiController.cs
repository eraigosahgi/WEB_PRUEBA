using HGICtrlAdministrativo.Ecommerce;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Ecommerce
{
    public class EcommerceApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.EcommerceServiciosMagento };

        #region Servicios web
        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Ecommerce/EnviarNotificacion")]
        public HttpResponseMessage EnviarNotificacion(NotificacionEcommerce informacion_envio)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                bool datos = ctrl_Ecommerce.EnviarNotificacion(informacion_envio);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/ObtenerProductos")]
        public HttpResponseMessage ObtenerProductos(string codigo_producto, string codigo_categoria, string ruta_ws, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código de Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_categoria))
                    throw new Exception("El Código de la Categoría es obligatorio.");
                if (string.IsNullOrWhiteSpace(ruta_ws))
                    throw new Exception("La Ruta_ws es obligatorio.");
                if (fecha_inicio > fecha_fin)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");
                if (fecha_inicio == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");
                if (fecha_fin == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<ProductoEcommerce> datos = ctrl_Ecommerce.ConsultarFiltro(codigo_producto, codigo_categoria, ruta_ws, fecha_inicio, fecha_fin);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
        
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/ObtenerSaldosInventario")]
        public HttpResponseMessage ObtenerSaldosInventario(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color, string codigo_sku, string codigo_ean)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código de Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    throw new Exception("El Código de la Bodega es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_lote))
                    throw new Exception("El Código del Lote es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_talla))
                    throw new Exception("El Código de la Talla es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_color))
                    throw new Exception("El Código del Color es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_sku))
                    throw new Exception("El Código del SKU es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_ean))
                    throw new Exception("El Código del EAN es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<Saldo> datos = ctrl_Ecommerce.ConsultarSaldosEcommerce(codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, codigo_sku, codigo_ean);

                return Request.CreateResponse(HttpStatusCode.OK, datos);

            }

            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/ObtenerImagenesProducto")]
        public HttpResponseMessage ObtenerImagenesProducto(string codigo_producto, string codigo_categoria, string ruta_ws, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código de Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_categoria))
                    throw new Exception("El Código de la Categoría es obligatorio.");
                if (string.IsNullOrWhiteSpace(ruta_ws))
                    throw new Exception("La Ruta_ws es obligatorio.");
                if (fecha_inicio > fecha_fin)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");
                if (fecha_inicio == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");
                if (fecha_fin == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<ProductoImagenUrl> datos = ctrl_Ecommerce.ConsultarImagenesProducto(codigo_producto, codigo_categoria, ruta_ws, fecha_inicio, fecha_fin);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
        
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/ObtenerResumen")]
        public HttpResponseMessage ObtenerResumen(string codigo_producto, string codigo_categoria, string codigo_parametro1, string ruta_ws, string codigo_tercero, string tipo_tercero, bool calcula_precio, int cantidad_registros, int
        cantidad_omision, bool filtra_precios, decimal menor_precio, decimal mayor_precio, bool cargar_todo, int tipo_filtro, string texto_filtro, int orden_datos = 0, string codigo_transaccion = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código de Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_categoria))
                    throw new Exception("El Código de la Categoría es obligatorio.");
                if (string.IsNullOrWhiteSpace(ruta_ws))
                    throw new Exception("La Ruta_ws es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo del Tercero es obligatorio.");
                if (cantidad_registros < 0)
                    throw new ApplicationException("La Cantidad de registros del producto es obligatoria.");
                if (cantidad_omision < 0)
                    throw new ApplicationException("La Cantidad a Omitir es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<DetallesResumenEcommerce> datos = ctrl_Ecommerce.ConsultarResumen(codigo_producto, codigo_categoria, codigo_parametro1, ruta_ws, codigo_tercero, tipo_tercero, calcula_precio, cantidad_registros, cantidad_omision, filtra_precios,
                   menor_precio, mayor_precio, cargar_todo, tipo_filtro, texto_filtro, true, orden_datos, codigo_transaccion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/ValidarInventario")]
        public HttpResponseMessage ValidarInventario(List<DetallesResumenEcommerce> detalles)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<DetallesResumenEcommerce> datos = ctrl_Ecommerce.ValidarInventario(detalles);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/EncabezadoResumenEcommerce")]
        public HttpResponseMessage EncabezadoResumenEcommerce(string codigo_producto, string codigo_categoria, string codigo_parametro1, string codigo_tercero, string tipo_tercero, bool filtra_precios, decimal menor_precio,
            decimal mayor_precio, int tipo_filtro, string texto_filtro, bool incluir_filtros)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código de filtro_busqueda es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_categoria))
                    throw new Exception("El Código de la Categoría es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                EncabezadoResumenEcommerce datos = ctrl_Ecommerce.EncabezadoResumenEcommerce(codigo_producto, codigo_categoria, codigo_parametro1, codigo_tercero,
                tipo_tercero, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_filtro, incluir_filtros);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/NotificarVendedorTercero")]
        public HttpResponseMessage NotificarVendedorTercero(string transaccion, int numero_documento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (numero_documento == 0)
                    throw new Exception("El Número de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                bool datos = ctrl_Ecommerce.NotificarVendedorTercero(transaccion, numero_documento);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/HistorialCompras")]
        public HttpResponseMessage HistorialCompras(DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string estado_compra, string tercero, string transaccion)
        {
            try
            {
                if (fecha_inicial > fecha_final)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número del Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado_compra))
                    throw new Exception("El Estado de la compra es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<Documento> datos = ctrl_Ecommerce.HistorialCompras(fecha_inicial, fecha_final, numero_documento, estado_compra, tercero, transaccion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ecommerce/ResumenCompras")]
        public HttpResponseMessage ResumenCompras(string tercero, string transaccion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ecommerce ctrl_Ecommerce = new Ctrl_Ecommerce(auth);
                List<Documento> datos = ctrl_Ecommerce.ResumenCompras(tercero, transaccion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion
    }
}
