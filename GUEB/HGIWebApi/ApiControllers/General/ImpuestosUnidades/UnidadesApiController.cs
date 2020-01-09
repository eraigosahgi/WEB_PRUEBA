using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIWebApi.ApiControllers
{
	public class UnidadesApiController : ApiController
	{
		
		// GET: api/UnidadesApi
		[AllowAnonymous]
		[HttpGet]
		[Route("api/Unidades/Obtener")]
		public HttpResponseMessage Obtener()
		{

			try
			{								
				ModeloAutenticacion auth = new ModeloAutenticacion(@"DESAQA-PC\SQL2014", "QA", "Hgi", "Hgi", 14, 1, "desarrollo", MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				List<TblUnidades> unidades = _unidad.Obtener();

				var resultado = unidades.Select(d => new
				{
					d.StrIdUnidad,
					d.StrDescripcion,
					d.StrCodigoDIAN,
					Permiso = new
					{
						Agregar= true,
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




		[AllowAnonymous]
		[HttpPost]
		[Route("api/Unidades/Guardar")]
		public HttpResponseMessage Guardar(TblUnidades TblUnidad)
		{

			try
			{
				ModeloAutenticacion auth = new ModeloAutenticacion(@"DESAQA-PC\SQL2014", "QA", "Hgi", "Hgi", 14, 1, "desarrollo", MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Guardar(TblUnidad);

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

		[AllowAnonymous]
		[HttpPut]
		[Route("api/Unidades/Editar")]
		public HttpResponseMessage Editar(TblUnidades TblUnidad, string Unidad)
		{
			try
			{				

				ModeloAutenticacion auth = new ModeloAutenticacion(@"DESAQA-PC\SQL2014", "QA", "Hgi", "Hgi", 14, 1, "desarrollo", MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Obtener(Unidad);

				unidades.StrIdUnidad = TblUnidad.StrIdUnidad;
				unidades.StrDescripcion = TblUnidad.StrDescripcion;
				unidades.StrCodigoDIAN = TblUnidad.StrCodigoDIAN;
				
				unidades = _unidad.Editar(unidades);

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


		[AllowAnonymous]
		[HttpDelete]
		[Route("api/Unidades/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdUnidad)
		{
			try
			{

				ModeloAutenticacion auth = new ModeloAutenticacion(@"DESAQA-PC\SQL2014", "QA", "Hgi", "Hgi", 14, 1, "desarrollo", MotorBd.Sql);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Obtener(StrIdUnidad);

				unidades= _unidad.Eliminar(unidades);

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
