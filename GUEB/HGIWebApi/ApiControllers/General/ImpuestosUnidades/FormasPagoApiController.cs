using HGICtrlUtilidades;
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

namespace HGIWebApi.ApiControllers.General.ImpuestosUnidades
{
	public class FormasPagoApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.FormasdePago;


        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 25:
                    CodigoOpcion = CodigosPermisos.NomFormasdePago;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.FormasdePago; //Permiso administrativo
                    break;
            }
        }
        #endregion

        // GET: api/FormasPagoApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/FormasPago/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

				List<TblFormasdePago> datos = _objeto.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(item => new
						{
							IntComision = item.IntComision ,
							item.IntConsulta,
							item.IntDescuento,
							item.IntFpGrupo,
							item.IntFpPuntosColombia,
							item.IntIdFormaPago,
							item.IntPos,
							IntRetencion = item.IntRetencion ,
							item.StrCodigoDIAN,
							item.StrDescripcion
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.IntIdFormaPago.ToString(),
						Descripcion = item.StrDescripcion
					});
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



		// GET: api/FormasPagoApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FormasPago/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(short codigo_objeto)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

				TblFormasdePago datos = _objeto.Consultar(codigo_objeto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntComision,
						datos.IntConsulta,
						datos.IntDescuento,
						datos.IntFpGrupo,
						datos.IntFpPuntosColombia,
						datos.IntIdFormaPago,
						datos.IntPos,
						datos.IntRetencion,
						datos.StrCodigoDIAN,
						datos.StrDescripcion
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



		[JwtAuthentication]
		[HttpPost]
		[Route("api/FormasPago/Insertar")]
		public HttpResponseMessage Insertar(TblFormasdePago TblFormasdePago)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

				//Guardamos registro
				TblFormasdePago datos = _objeto.Insertar(TblFormasdePago);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntComision,
						datos.IntConsulta,
						datos.IntDescuento,
						datos.IntFpGrupo,
						datos.IntFpPuntosColombia,
						datos.IntIdFormaPago,
						datos.IntPos,
						datos.IntRetencion,
						datos.StrCodigoDIAN,
						datos.StrDescripcion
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


		[JwtAuthentication]
		[HttpPut]
		[Route("api/FormasPago/Actualizar")]
		public HttpResponseMessage Actualizar(TblFormasdePago TblFormasdePago, short FormaPago)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

				TblFormasdePago datos = _objeto.Actualizar(TblFormasdePago, FormaPago);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntComision,
						datos.IntConsulta,
						datos.IntDescuento,
						datos.IntFpGrupo,
						datos.IntFpPuntosColombia,
						datos.IntIdFormaPago,
						datos.IntPos,
						datos.IntRetencion,
						datos.StrCodigoDIAN,
						datos.StrDescripcion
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


		[JwtAuthentication]
		[HttpDelete]
		[Route("api/FormasPago/Eliminar")]
		public HttpResponseMessage Eliminar(short IntIdFormaPago)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

				TblFormasdePago datos = _objeto.Consultar(IntIdFormaPago);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntComision,
						datos.IntConsulta,
						datos.IntDescuento,
						datos.IntFpGrupo,
						datos.IntFpPuntosColombia,
						datos.IntIdFormaPago,
						datos.IntPos,
						datos.IntRetencion,
						datos.StrCodigoDIAN,
						datos.StrDescripcion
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


	}
}
