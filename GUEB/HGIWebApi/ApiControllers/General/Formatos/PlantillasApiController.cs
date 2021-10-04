using HGICtrlFormatos;
using HGICtrlFormatos.Informes;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Formatos
{
	public class PlantillasApiController : ApiController
	{
		#region Consultar

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Plantillas/ConsultarPlantillasInforme")]
		public HttpResponseMessage ConsultarPlantillasInforme(string informe)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(informe, true, Crud.Consultar, User);

				Ctrl_Planillas ctrl_plantillas = new Ctrl_Planillas(auth);
				List<TblPlantillas> datos = ctrl_plantillas.Consultar(informe);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(item => new
					{
						item.Informe,
						item.Usuario,
						item.Aplicacion,
						item.Plantilla,
						item.Titulo,
						item.StrFuenteNom,
						item.IntFuenteTam,
						item.AgrupaSeccion,
						item.Agrupa11,
						item.Agrupa21,
						item.Agrupa31,
						item.Agrupa41,
						item.Agrupa51,
						item.Agrupa61,
						item.Agrupa71,
						item.Agrupa81,
						item.Agrupa91,
						item.Muestra1,
						item.Muestra2,
						item.Muestra3,
						item.Muestra4,
						item.Muestra5,
						item.Muestra6,
						item.Muestra7,
						item.Muestra8,
						item.Muestra9,
						item.StrCampo1,
						item.StrCampo2,
						item.StrCampo3,
						item.StrCampo4,
						item.StrCampo5,
						item.StrCampo6,
						item.StrCampo7,
						item.StrCampo8,
						item.StrCampo9,
						item.StrOrden1,
						item.StrOrden2,
						item.StrOrden3,
						item.StrOrden4,
						item.StrOrden5,
						item.StrOrden6,
						item.StrOrden7,
						item.StrOrden8,
						item.StrOrden9,
						item.IntOrden1,
						item.IntOrden2,
						item.IntOrden3,
						item.IntOrden4,
						item.IntOrden5,
						item.IntOrden6,
						item.IntOrden7,
						item.IntOrden8,
						item.IntOrden9,
						item.IntAlto1,
						item.IntAlto2,
						item.IntAlto3,
						item.IntAlto4,
						item.IntAlto5,
						item.IntAlto6,
						item.IntAlto7,
						item.IntAlto8,
						item.IntAlto9,
						item.IntSp1,
						item.IntSp2,
						item.IntSp3,
						item.IntSp4,
						item.IntSp5,
						item.IntSp6,
						item.IntSp7,
						item.IntSp8,
						item.IntSp9,
						item.IntBorde1,
						item.IntBorde2,
						item.IntBorde3,
						item.IntBorde4,
						item.IntBorde5,
						item.IntBorde6,
						item.IntBorde7,
						item.IntBorde8,
						item.IntBorde9,
						item.StrTexto1,
						item.StrTexto2,
						item.StrTexto3,
						item.StrTexto4,
						item.StrTexto5,
						item.StrTexto6,
						item.StrTexto7,
						item.StrTexto8,
						item.StrTexto9,
						item.IntRepite1,
						item.IntRepite2,
						item.IntRepite3,
						item.IntRepite4,
						item.IntRepite5,
						item.IntRepite6,
						item.IntRepite7,
						item.IntRepite8,
						item.IntRepite9,
						item.StrCol1,
						item.StrCol2,
						item.StrCol3,
						item.StrCol4,
						item.StrCol5,
						item.StrCol6,
						item.StrCol7,
						item.StrCol8,
						item.StrCol9,
						item.StrCol10,
						item.IntAnchoCol1,
						item.IntAnchoCol2,
						item.IntAnchoCol3,
						item.IntAnchoCol4,
						item.IntAnchoCol5,
						item.IntAnchoCol6,
						item.IntAnchoCol7,
						item.IntAnchoCol8,
						item.IntAnchoCol9,
						item.IntAnchoCol10,
						item.StrTxt1,
						item.StrTxt2,
						item.StrTxt3,
						item.StrTxt4,
						item.StrTxt5,
						item.StrTxt6,
						item.StrTxt7,
						item.StrTxt8,
						item.StrTxt9,
						item.IntChk1,
						item.IntChk2,
						item.IntChk3,
						item.IntChk4,
						item.IntChk5,
						item.IntChk6,
						item.IntChk7,
						item.IntChk8,
						item.IntChk9,
						item.IdSeguridad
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
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Plantillas/ConsultarPlantilla")]
		public HttpResponseMessage ConsultarPlantilla(string informe, string plantilla)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_Planillas ctrl_plantillas = new Ctrl_Planillas(auth);
				TblPlantillas datos = ctrl_plantillas.Consultar(informe, plantilla);

				var resultado = new
				{
					datos.Informe,
					datos.Usuario,
					datos.Aplicacion,
					datos.Plantilla,
					datos.Titulo,
					datos.StrFuenteNom,
					datos.IntFuenteTam,
					datos.AgrupaSeccion,
					datos.Agrupa11,
					datos.Agrupa21,
					datos.Agrupa31,
					datos.Agrupa41,
					datos.Agrupa51,
					datos.Agrupa61,
					datos.Agrupa71,
					datos.Agrupa81,
					datos.Agrupa91,
					datos.Muestra1,
					datos.Muestra2,
					datos.Muestra3,
					datos.Muestra4,
					datos.Muestra5,
					datos.Muestra6,
					datos.Muestra7,
					datos.Muestra8,
					datos.Muestra9,
					datos.StrCampo1,
					datos.StrCampo2,
					datos.StrCampo3,
					datos.StrCampo4,
					datos.StrCampo5,
					datos.StrCampo6,
					datos.StrCampo7,
					datos.StrCampo8,
					datos.StrCampo9,
					datos.StrOrden1,
					datos.StrOrden2,
					datos.StrOrden3,
					datos.StrOrden4,
					datos.StrOrden5,
					datos.StrOrden6,
					datos.StrOrden7,
					datos.StrOrden8,
					datos.StrOrden9,
					datos.IntOrden1,
					datos.IntOrden2,
					datos.IntOrden3,
					datos.IntOrden4,
					datos.IntOrden5,
					datos.IntOrden6,
					datos.IntOrden7,
					datos.IntOrden8,
					datos.IntOrden9,
					datos.IntAlto1,
					datos.IntAlto2,
					datos.IntAlto3,
					datos.IntAlto4,
					datos.IntAlto5,
					datos.IntAlto6,
					datos.IntAlto7,
					datos.IntAlto8,
					datos.IntAlto9,
					datos.IntSp1,
					datos.IntSp2,
					datos.IntSp3,
					datos.IntSp4,
					datos.IntSp5,
					datos.IntSp6,
					datos.IntSp7,
					datos.IntSp8,
					datos.IntSp9,
					datos.IntBorde1,
					datos.IntBorde2,
					datos.IntBorde3,
					datos.IntBorde4,
					datos.IntBorde5,
					datos.IntBorde6,
					datos.IntBorde7,
					datos.IntBorde8,
					datos.IntBorde9,
					datos.StrTexto1,
					datos.StrTexto2,
					datos.StrTexto3,
					datos.StrTexto4,
					datos.StrTexto5,
					datos.StrTexto6,
					datos.StrTexto7,
					datos.StrTexto8,
					datos.StrTexto9,
					datos.IntRepite1,
					datos.IntRepite2,
					datos.IntRepite3,
					datos.IntRepite4,
					datos.IntRepite5,
					datos.IntRepite6,
					datos.IntRepite7,
					datos.IntRepite8,
					datos.IntRepite9,
					datos.StrCol1,
					datos.StrCol2,
					datos.StrCol3,
					datos.StrCol4,
					datos.StrCol5,
					datos.StrCol6,
					datos.StrCol7,
					datos.StrCol8,
					datos.StrCol9,
					datos.StrCol10,
					datos.IntAnchoCol1,
					datos.IntAnchoCol2,
					datos.IntAnchoCol3,
					datos.IntAnchoCol4,
					datos.IntAnchoCol5,
					datos.IntAnchoCol6,
					datos.IntAnchoCol7,
					datos.IntAnchoCol8,
					datos.IntAnchoCol9,
					datos.IntAnchoCol10,
					datos.StrTxt1,
					datos.StrTxt2,
					datos.StrTxt3,
					datos.StrTxt4,
					datos.StrTxt5,
					datos.StrTxt6,
					datos.StrTxt7,
					datos.StrTxt8,
					datos.StrTxt9,
					datos.IntChk1,
					datos.IntChk2,
					datos.IntChk3,
					datos.IntChk4,
					datos.IntChk5,
					datos.IntChk6,
					datos.IntChk7,
					datos.IntChk8,
					datos.IntChk9,
					datos.IdSeguridad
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
		
		#endregion

		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Plantillas/Insertar")]
		public HttpResponseMessage Insertar(CondicionReporte filtros)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Planillas ctrl_plantillas = new Ctrl_Planillas(auth);
				TblPlantillas datos = ctrl_plantillas.Insertar(filtros);

				var resultado = new
				{
					datos.Informe,
					datos.Usuario,
					datos.Aplicacion,
					datos.Plantilla,
					datos.Titulo,
					datos.StrFuenteNom,
					datos.IntFuenteTam,
					datos.AgrupaSeccion,
					datos.Agrupa11,
					datos.Agrupa21,
					datos.Agrupa31,
					datos.Agrupa41,
					datos.Agrupa51,
					datos.Agrupa61,
					datos.Agrupa71,
					datos.Agrupa81,
					datos.Agrupa91,
					datos.Muestra1,
					datos.Muestra2,
					datos.Muestra3,
					datos.Muestra4,
					datos.Muestra5,
					datos.Muestra6,
					datos.Muestra7,
					datos.Muestra8,
					datos.Muestra9,
					datos.StrCampo1,
					datos.StrCampo2,
					datos.StrCampo3,
					datos.StrCampo4,
					datos.StrCampo5,
					datos.StrCampo6,
					datos.StrCampo7,
					datos.StrCampo8,
					datos.StrCampo9,
					datos.StrOrden1,
					datos.StrOrden2,
					datos.StrOrden3,
					datos.StrOrden4,
					datos.StrOrden5,
					datos.StrOrden6,
					datos.StrOrden7,
					datos.StrOrden8,
					datos.StrOrden9,
					datos.IntOrden1,
					datos.IntOrden2,
					datos.IntOrden3,
					datos.IntOrden4,
					datos.IntOrden5,
					datos.IntOrden6,
					datos.IntOrden7,
					datos.IntOrden8,
					datos.IntOrden9,
					datos.IntAlto1,
					datos.IntAlto2,
					datos.IntAlto3,
					datos.IntAlto4,
					datos.IntAlto5,
					datos.IntAlto6,
					datos.IntAlto7,
					datos.IntAlto8,
					datos.IntAlto9,
					datos.IntSp1,
					datos.IntSp2,
					datos.IntSp3,
					datos.IntSp4,
					datos.IntSp5,
					datos.IntSp6,
					datos.IntSp7,
					datos.IntSp8,
					datos.IntSp9,
					datos.IntBorde1,
					datos.IntBorde2,
					datos.IntBorde3,
					datos.IntBorde4,
					datos.IntBorde5,
					datos.IntBorde6,
					datos.IntBorde7,
					datos.IntBorde8,
					datos.IntBorde9,
					datos.StrTexto1,
					datos.StrTexto2,
					datos.StrTexto3,
					datos.StrTexto4,
					datos.StrTexto5,
					datos.StrTexto6,
					datos.StrTexto7,
					datos.StrTexto8,
					datos.StrTexto9,
					datos.IntRepite1,
					datos.IntRepite2,
					datos.IntRepite3,
					datos.IntRepite4,
					datos.IntRepite5,
					datos.IntRepite6,
					datos.IntRepite7,
					datos.IntRepite8,
					datos.IntRepite9,
					datos.StrCol1,
					datos.StrCol2,
					datos.StrCol3,
					datos.StrCol4,
					datos.StrCol5,
					datos.StrCol6,
					datos.StrCol7,
					datos.StrCol8,
					datos.StrCol9,
					datos.StrCol10,
					datos.IntAnchoCol1,
					datos.IntAnchoCol2,
					datos.IntAnchoCol3,
					datos.IntAnchoCol4,
					datos.IntAnchoCol5,
					datos.IntAnchoCol6,
					datos.IntAnchoCol7,
					datos.IntAnchoCol8,
					datos.IntAnchoCol9,
					datos.IntAnchoCol10,
					datos.StrTxt1,
					datos.StrTxt2,
					datos.StrTxt3,
					datos.StrTxt4,
					datos.StrTxt5,
					datos.StrTxt6,
					datos.StrTxt7,
					datos.StrTxt8,
					datos.StrTxt9,
					datos.IntChk1,
					datos.IntChk2,
					datos.IntChk3,
					datos.IntChk4,
					datos.IntChk5,
					datos.IntChk6,
					datos.IntChk7,
					datos.IntChk8,
					datos.IntChk9,
					datos.IdSeguridad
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

		#region CopiarPlantilla

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Plantillas/CopiarPlantilla")]
		public HttpResponseMessage CopiarPlantilla(string informe, string plantilla, string usuario_copia)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Planillas ctrl_plantillas = new Ctrl_Planillas(auth);
				TblPlantillas datos = ctrl_plantillas.CopiarPlantilla(informe, plantilla, usuario_copia);

				var resultado = new
				{
					datos.Informe,
					datos.Usuario,
					datos.Aplicacion,
					datos.Plantilla,
					datos.Titulo,
					datos.StrFuenteNom,
					datos.IntFuenteTam,
					datos.AgrupaSeccion,
					datos.Agrupa11,
					datos.Agrupa21,
					datos.Agrupa31,
					datos.Agrupa41,
					datos.Agrupa51,
					datos.Agrupa61,
					datos.Agrupa71,
					datos.Agrupa81,
					datos.Agrupa91,
					datos.Muestra1,
					datos.Muestra2,
					datos.Muestra3,
					datos.Muestra4,
					datos.Muestra5,
					datos.Muestra6,
					datos.Muestra7,
					datos.Muestra8,
					datos.Muestra9,
					datos.StrCampo1,
					datos.StrCampo2,
					datos.StrCampo3,
					datos.StrCampo4,
					datos.StrCampo5,
					datos.StrCampo6,
					datos.StrCampo7,
					datos.StrCampo8,
					datos.StrCampo9,
					datos.StrOrden1,
					datos.StrOrden2,
					datos.StrOrden3,
					datos.StrOrden4,
					datos.StrOrden5,
					datos.StrOrden6,
					datos.StrOrden7,
					datos.StrOrden8,
					datos.StrOrden9,
					datos.IntOrden1,
					datos.IntOrden2,
					datos.IntOrden3,
					datos.IntOrden4,
					datos.IntOrden5,
					datos.IntOrden6,
					datos.IntOrden7,
					datos.IntOrden8,
					datos.IntOrden9,
					datos.IntAlto1,
					datos.IntAlto2,
					datos.IntAlto3,
					datos.IntAlto4,
					datos.IntAlto5,
					datos.IntAlto6,
					datos.IntAlto7,
					datos.IntAlto8,
					datos.IntAlto9,
					datos.IntSp1,
					datos.IntSp2,
					datos.IntSp3,
					datos.IntSp4,
					datos.IntSp5,
					datos.IntSp6,
					datos.IntSp7,
					datos.IntSp8,
					datos.IntSp9,
					datos.IntBorde1,
					datos.IntBorde2,
					datos.IntBorde3,
					datos.IntBorde4,
					datos.IntBorde5,
					datos.IntBorde6,
					datos.IntBorde7,
					datos.IntBorde8,
					datos.IntBorde9,
					datos.StrTexto1,
					datos.StrTexto2,
					datos.StrTexto3,
					datos.StrTexto4,
					datos.StrTexto5,
					datos.StrTexto6,
					datos.StrTexto7,
					datos.StrTexto8,
					datos.StrTexto9,
					datos.IntRepite1,
					datos.IntRepite2,
					datos.IntRepite3,
					datos.IntRepite4,
					datos.IntRepite5,
					datos.IntRepite6,
					datos.IntRepite7,
					datos.IntRepite8,
					datos.IntRepite9,
					datos.StrCol1,
					datos.StrCol2,
					datos.StrCol3,
					datos.StrCol4,
					datos.StrCol5,
					datos.StrCol6,
					datos.StrCol7,
					datos.StrCol8,
					datos.StrCol9,
					datos.StrCol10,
					datos.IntAnchoCol1,
					datos.IntAnchoCol2,
					datos.IntAnchoCol3,
					datos.IntAnchoCol4,
					datos.IntAnchoCol5,
					datos.IntAnchoCol6,
					datos.IntAnchoCol7,
					datos.IntAnchoCol8,
					datos.IntAnchoCol9,
					datos.IntAnchoCol10,
					datos.StrTxt1,
					datos.StrTxt2,
					datos.StrTxt3,
					datos.StrTxt4,
					datos.StrTxt5,
					datos.StrTxt6,
					datos.StrTxt7,
					datos.StrTxt8,
					datos.StrTxt9,
					datos.IntChk1,
					datos.IntChk2,
					datos.IntChk3,
					datos.IntChk4,
					datos.IntChk5,
					datos.IntChk6,
					datos.IntChk7,
					datos.IntChk8,
					datos.IntChk9,
					datos.IdSeguridad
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
		[Route("api/Plantillas/Eliminar")]
		public HttpResponseMessage Eliminar(string informe, string plantilla)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Eliminar, User);

				Ctrl_Planillas ctrl_plantillas = new Ctrl_Planillas(auth);
				TblPlantillas datos = ctrl_plantillas.Eliminar(informe, plantilla);

				var resultado = new
				{
					datos.Informe,
					datos.Usuario,
					datos.Aplicacion,
					datos.Plantilla,
					datos.Titulo,
					datos.StrFuenteNom,
					datos.IntFuenteTam,
					datos.AgrupaSeccion,
					datos.Agrupa11,
					datos.Agrupa21,
					datos.Agrupa31,
					datos.Agrupa41,
					datos.Agrupa51,
					datos.Agrupa61,
					datos.Agrupa71,
					datos.Agrupa81,
					datos.Agrupa91,
					datos.Muestra1,
					datos.Muestra2,
					datos.Muestra3,
					datos.Muestra4,
					datos.Muestra5,
					datos.Muestra6,
					datos.Muestra7,
					datos.Muestra8,
					datos.Muestra9,
					datos.StrCampo1,
					datos.StrCampo2,
					datos.StrCampo3,
					datos.StrCampo4,
					datos.StrCampo5,
					datos.StrCampo6,
					datos.StrCampo7,
					datos.StrCampo8,
					datos.StrCampo9,
					datos.StrOrden1,
					datos.StrOrden2,
					datos.StrOrden3,
					datos.StrOrden4,
					datos.StrOrden5,
					datos.StrOrden6,
					datos.StrOrden7,
					datos.StrOrden8,
					datos.StrOrden9,
					datos.IntOrden1,
					datos.IntOrden2,
					datos.IntOrden3,
					datos.IntOrden4,
					datos.IntOrden5,
					datos.IntOrden6,
					datos.IntOrden7,
					datos.IntOrden8,
					datos.IntOrden9,
					datos.IntAlto1,
					datos.IntAlto2,
					datos.IntAlto3,
					datos.IntAlto4,
					datos.IntAlto5,
					datos.IntAlto6,
					datos.IntAlto7,
					datos.IntAlto8,
					datos.IntAlto9,
					datos.IntSp1,
					datos.IntSp2,
					datos.IntSp3,
					datos.IntSp4,
					datos.IntSp5,
					datos.IntSp6,
					datos.IntSp7,
					datos.IntSp8,
					datos.IntSp9,
					datos.IntBorde1,
					datos.IntBorde2,
					datos.IntBorde3,
					datos.IntBorde4,
					datos.IntBorde5,
					datos.IntBorde6,
					datos.IntBorde7,
					datos.IntBorde8,
					datos.IntBorde9,
					datos.StrTexto1,
					datos.StrTexto2,
					datos.StrTexto3,
					datos.StrTexto4,
					datos.StrTexto5,
					datos.StrTexto6,
					datos.StrTexto7,
					datos.StrTexto8,
					datos.StrTexto9,
					datos.IntRepite1,
					datos.IntRepite2,
					datos.IntRepite3,
					datos.IntRepite4,
					datos.IntRepite5,
					datos.IntRepite6,
					datos.IntRepite7,
					datos.IntRepite8,
					datos.IntRepite9,
					datos.StrCol1,
					datos.StrCol2,
					datos.StrCol3,
					datos.StrCol4,
					datos.StrCol5,
					datos.StrCol6,
					datos.StrCol7,
					datos.StrCol8,
					datos.StrCol9,
					datos.StrCol10,
					datos.IntAnchoCol1,
					datos.IntAnchoCol2,
					datos.IntAnchoCol3,
					datos.IntAnchoCol4,
					datos.IntAnchoCol5,
					datos.IntAnchoCol6,
					datos.IntAnchoCol7,
					datos.IntAnchoCol8,
					datos.IntAnchoCol9,
					datos.IntAnchoCol10,
					datos.StrTxt1,
					datos.StrTxt2,
					datos.StrTxt3,
					datos.StrTxt4,
					datos.StrTxt5,
					datos.StrTxt6,
					datos.StrTxt7,
					datos.StrTxt8,
					datos.StrTxt9,
					datos.IntChk1,
					datos.IntChk2,
					datos.IntChk3,
					datos.IntChk4,
					datos.IntChk5,
					datos.IntChk6,
					datos.IntChk7,
					datos.IntChk8,
					datos.IntChk9,
					datos.IdSeguridad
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

	}
}
