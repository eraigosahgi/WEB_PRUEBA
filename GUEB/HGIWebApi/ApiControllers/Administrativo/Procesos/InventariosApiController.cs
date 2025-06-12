using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Administrativo;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Procesos
{

	public class InventariosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Inventario;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Productos };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosInventario;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Inventario; //Permiso administrativo
                    break;
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
		[HttpPut]
		[Route("api/Inventarios/ProcesarInvetario")]
		public HttpResponseMessage ProcesarInvetario(byte saldo_anterior = 0)
		{
			try
			{
				//Si es inventario es el permiso original
				if (saldo_anterior == 1)
				{
					//Permiso
					CodigoOpcion = CodigosPermisos.InventarioConSaldoInicial;
				}

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				//Proceso Inventario
				try
				{
					Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);
					proceso_admin.ProcesarInvetario(saldo_anterior);
				}
				catch (Exception ex)
				{
					List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

					MensajeResultado mensaje_resultado = new MensajeResultado();
					string datos = string.Empty;

					string[] resultado = ex.Message.Split('|');

					foreach (var item in resultado)
					{
						if (!item.Equals("Inconsistencia: "))
						{
							mensaje_resultado = new MensajeResultado();
							mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
							lista_inconsistencias.Add(mensaje_resultado);
						}
					}
					var mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
					return Request.CreateResponse(HttpStatusCode.OK, mensaje);
				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, "Proceso Realizado con Exito");
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
		public class MensajeResultado
		{
			public string Mensaje { get; set; }

		}

        #region Servicios Web 
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Inventario/Obtener")]
        public HttpResponseMessage Obtener(string codigo_producto, string movil, string ecommerce, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color, string sku, string ean)
        {
            try
            {
                // se completan los filtros en caso que lleguen vacíos
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";
                if (string.IsNullOrWhiteSpace(movil))
                    movil = "*";
                if (string.IsNullOrWhiteSpace(ecommerce))
                    ecommerce = "*";
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";
                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    codigo_bodega = "*";
                if (string.IsNullOrWhiteSpace(codigo_lote))
                    codigo_lote = "*";
                if (string.IsNullOrWhiteSpace(codigo_talla))
                    codigo_talla = "*";
                if (string.IsNullOrWhiteSpace(codigo_color))
                    codigo_color = "*";
                if (string.IsNullOrWhiteSpace(sku))
                    sku = "*";
                if (string.IsNullOrWhiteSpace(ean))
                    ean = "*";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<Saldo> datos = ctrl_Saldo.ConsultarLista(codigo_producto, movil, ecommerce, codigo_bodega, codigo_lote, codigo_talla, codigo_color, sku, ean);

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
        [Route("Api/Inventario/ValidarSaldoEcommerce")]
        public HttpResponseMessage ValidarSaldoEcommerce(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                // se completan los filtros en caso que lleguen vacíos
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";

                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";

                if (string.IsNullOrWhiteSpace(codigo_lote))
                    codigo_lote = "*";

                if (string.IsNullOrWhiteSpace(codigo_talla))
                    codigo_talla = "*";

                if (string.IsNullOrWhiteSpace(codigo_color))
                    codigo_color = "*";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<Saldo> datos = ctrl_Saldo.ValidarSaldoEcommerce(codigo_producto, codigo_lote, codigo_talla, codigo_color);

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
        [Route("Api/Inventario/ObtenerInventario")]
        public HttpResponseMessage ObtenerInventario(string codigo_producto, string codigo_bodega, string codigo_lote)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";
                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    codigo_bodega = "*";
                if (string.IsNullOrWhiteSpace(codigo_lote))
                    codigo_lote = "*";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<Saldo> datos = ctrl_Saldo.Obtener(codigo_producto, codigo_bodega, codigo_lote, auth.App_Parametros.UsuarioCodigoEmpresa.ToString());
                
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
        [Route("Api/Inventario/ObtenerInventarioLotes")]
        public HttpResponseMessage ObtenerInventarioLotes(string codigo_producto, string codigo_bodega, string codigo_lote, string sku, string ean)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";
                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    codigo_bodega = "*";
                if (string.IsNullOrWhiteSpace(codigo_lote))
                    codigo_lote = "*";
                if (string.IsNullOrWhiteSpace(sku))
                    codigo_lote = "*";
                if (string.IsNullOrWhiteSpace(ean))
                    codigo_lote = "*";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);
                
                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<Saldo> datos = ctrl_Saldo.ObtenerInventarioLotes(codigo_producto, codigo_bodega, codigo_lote, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), sku, ean);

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
        [Route("Api/Inventario/ObtenerSaldoInventario")]
        public HttpResponseMessage ObtenerSaldoInventario(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";
                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    codigo_bodega = "*";
                if (string.IsNullOrWhiteSpace(codigo_lote))
                    codigo_lote = "*";
                if (string.IsNullOrWhiteSpace(codigo_talla))
                    codigo_talla = "*";
                if (string.IsNullOrWhiteSpace(codigo_color))
                    codigo_color = "*";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<Saldo> datos = ctrl_Saldo.ConsultarListaSaldosProducto(codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, auth.App_Parametros.UsuarioCodigoEmpresa.ToString());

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
        [Route("Api/Inventario/ObtenerInventarioDetallado")]
        public HttpResponseMessage ObtenerInventarioDetallado(string codigo_producto, string codigo_bodega, string codigo_lote, DateTime fecha_inventario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";
                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    codigo_bodega = "*";
                if (string.IsNullOrWhiteSpace(codigo_lote))
                    codigo_lote = "*";

                if (fecha_inventario == null)
                    throw new Exception("La Fecha del Inventario es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<SaldoDetallado> datos = ctrl_Saldo.ObtenerSaldoDetallado(auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_producto, codigo_bodega, codigo_lote, fecha_inventario);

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
        [Route("Api/Inventario/ObtenerProductosPorTercero")]
        public HttpResponseMessage ObtenerProductosPorTercero(string tipo_tercero, string codigo_producto, string codigo_transaccion, string codigo_tercero, bool calcula_precio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Saldo ctrl_Saldo = new Ctrl_Saldo(auth);
                List<SaldoDetallado> datos = ctrl_Saldo.ObtenerProductosPorTipoTercero(tipo_tercero, codigo_producto, codigo_transaccion, codigo_tercero, calcula_precio, auth.App_Usuario);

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
