using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General
{

	public class MenuController : ApiController
	{

		//[JwtAuthentication]
		//[HttpGet]
		//[Route("api/ObtenerMenu")]
		//public IHttpActionResult ObtenerMenu(string Usuario)
		//{
		//	Ctrl_Menu Menu = new Ctrl_Menu();

		//	string Resultado = Menu.ActivarMenu(Usuario);
		//	return Ok(Resultado);
		//}

	}
}