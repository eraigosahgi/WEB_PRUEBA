using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class UnidadesApiController : ApiController
	{

		private string CodigoOpcion = "10147";
		protected string OpcionPermiso
		{
			get
			{
				if (CodigoOpcion == null)
					CodigoOpcion = CodigosPermisos.Unidades;

				return CodigoOpcion;
			}
			set
			{
				if (CodigoOpcion == null)
					CodigoOpcion = CodigosPermisos.Unidades;
				else
					CodigoOpcion = value;
			}
		}


		// GET: api/UnidadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Unidades/Obtener")]
		public HttpResponseMessage Obtener()
		{
			try
			{
				ObjAuth data_token = ValidacionesToken.ValidarPermisos(OpcionPermiso, true, Crud.Consultar, User);

				ModeloAutenticacion auth = new ModeloAutenticacion(data_token.ServidorBd, data_token.BaseDatos, data_token.UsuarioBd, data_token.ClaveBd, 14, data_token.EdicionAplicativo, data_token.CodigoUsuario, MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				List<TblUnidades> unidades = _unidad.Obtener();

				var resultado = unidades.Select(d => new
				{
					d.StrIdUnidad,
					d.StrDescripcion,
					d.StrCodigoDIAN,
					Permiso = new
					{
						Agregar = true,
						Eliminar = true,
						Editar = true
					}

				});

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
		[HttpPost]
		[Route("api/Unidades/Guardar")]
		public HttpResponseMessage Guardar(TblUnidades TblUnidad)
		{

			try
			{
				ObjAuth data_token = ValidacionesToken.ValidarPermisos(OpcionPermiso, true, Crud.Insertar, User);

				ModeloAutenticacion auth = new ModeloAutenticacion(data_token.ServidorBd, data_token.BaseDatos, data_token.UsuarioBd, data_token.ClaveBd, 14, data_token.EdicionAplicativo, data_token.CodigoUsuario, MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Crear(TblUnidad);

				var resultado = new
				{
					unidades.StrIdUnidad,
					unidades.StrDescripcion,
					unidades.StrCodigoDIAN,
					Permiso = new
					{
						Agregar = true,
						Eliminar = false,
						Editar = false
					}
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
		[Route("api/Unidades/Editar")]
		public HttpResponseMessage Editar(TblUnidades TblUnidad, string Unidad)
		{
			try
			{

				ObjAuth data_token = ValidacionesToken.ValidarPermisos(OpcionPermiso, true, Crud.Actualizar, User);

				ModeloAutenticacion auth = new ModeloAutenticacion(data_token.ServidorBd, data_token.BaseDatos, data_token.UsuarioBd, data_token.ClaveBd, 1, data_token.EdicionAplicativo, data_token.CodigoUsuario, MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Editar(TblUnidad, Unidad);

				var resultado = new
				{
					unidades.StrIdUnidad,
					unidades.StrDescripcion,
					unidades.StrCodigoDIAN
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
		[HttpDelete]
		[Route("api/Unidades/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdUnidad)
		{
			try
			{

				ObjAuth data_token = ValidacionesToken.ValidarPermisos(OpcionPermiso, true, Crud.Eliminar, User);

				ModeloAutenticacion auth = new ModeloAutenticacion(data_token.ServidorBd, data_token.BaseDatos, data_token.UsuarioBd, data_token.ClaveBd, 14, data_token.EdicionAplicativo, data_token.CodigoUsuario, MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Obtener(StrIdUnidad);

				unidades = _unidad.Eliminar(unidades);

				var resultado = new
				{
					unidades.StrIdUnidad,
					unidades.StrDescripcion,
					unidades.StrCodigoDIAN
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
	}
}
