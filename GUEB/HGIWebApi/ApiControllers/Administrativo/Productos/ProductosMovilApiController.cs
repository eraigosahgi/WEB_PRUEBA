using HGICtrlAdministrativo.Productos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class ProductosMovilApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Productos };

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ProductosMovil/Obtener")]
        public HttpResponseMessage Obtener(string codigo_producto, string movil, string ecommerce, string estado, string kardex, bool incluir_foto, int numero_registros, int numero_pagina, DateTime fecha_actualizacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(movil))
                    throw new Exception("El Movil es obligatorio.");
                if (string.IsNullOrWhiteSpace(ecommerce))
                    throw new Exception("El Ecommerce es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(kardex))
                    throw new Exception("El Kardex es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<Producto> lista_productos = ctrl_Productos.ObtenerProductos(codigo_producto, movil, ecommerce, estado, kardex, incluir_foto, numero_registros, numero_pagina, fecha_actualizacion);

                return Request.CreateResponse(HttpStatusCode.OK, lista_productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ProductosMovil/ObtenerParametros")]
        public HttpResponseMessage ObtenerParametros()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<ParametrosProducto> lista_parametros = ctrl_Productos.ObtenerParametrosProductoMovil();

                return Request.CreateResponse(HttpStatusCode.OK, lista_parametros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

    }
}
