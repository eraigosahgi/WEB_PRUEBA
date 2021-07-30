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

namespace HGIWebApi.ApiControllers.Nomina.Procesos
{
    public class LiquidarPeriodoApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.LiquidarPeriodoNom;

        #region Liquidar
        //Get Api: LiquidarPeriodo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/LiquidarPeriodo/Liquidar")]
        public HttpResponseMessage LiquidarPeriodo(string banco, string forma_pago, string empleado)
        {
            if (string.IsNullOrEmpty(empleado))
            {
                empleado = "*";
            }

            string respuesta = string.Empty;

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
			   
                HGICtrlNomina.Procesos.Ctrl_LiquidarPeriodo liquida = new HGICtrlNomina.Procesos.Ctrl_LiquidarPeriodo(auth);

                liquida.LiquidarPeriodo(banco, forma_pago, empleado);
                respuesta = "Proceso Finalizado";

                //Proceso de liquidar periodo
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);

            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {

				string datos = e.Message.Replace("\r\n", "<br>");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
            }



        }

        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/LiquidarPeriodo/Eliminar")]
        public HttpResponseMessage Eliminar(string banco, string forma_pago, string empleado)
        {
            if (string.IsNullOrEmpty(empleado))
            {
                empleado = "*";
            }
			string respuesta = string.Empty;

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlNomina.Procesos.Ctrl_LiquidarPeriodo liquida = new HGICtrlNomina.Procesos.Ctrl_LiquidarPeriodo(auth);

				liquida.EliminarLiquidacion(banco, forma_pago, empleado);
				respuesta = "Liquidación Eliminada";

				//Proceso de liquidar periodo
				return Request.CreateResponse(HttpStatusCode.OK, respuesta);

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