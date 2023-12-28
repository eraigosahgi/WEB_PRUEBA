using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;


namespace HGIWebApi.ApiControllers
{
	[Route("api/DetalleMovCaja/{action}")]
    public class DetalleMovCajaApiController : ApiController
    {

		//VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
		//En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.PosMovimientosCaja;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]        
        public HttpResponseMessage Insertar(TblDetalleMovCaja Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DetalleMovCaja _ctrl = new Ctrl_DetalleMovCaja(auth);
                

                //Guardamos registro
                TblDetalleMovCaja tabla = _ctrl.Insertar(Objeto);
               
                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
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

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblDetalleMovCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblDetalleMovCaja> result)
        {

            object resultado = result.Select(res => new
            {
                res.IdDetReg,
res.IntIdRegCaja,
res.StrIdUsuario,
res.DatFecha,
res.IntDocumento,
res.IntTipo,
res.IntValor,
res.StrObs,
res.IntTurno,
res.IdSeguridad,                
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblDetalleMovCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblDetalleMovCaja res)
        {

            object resultado = new
            {
                res.IdDetReg,
res.IntIdRegCaja,
res.StrIdUsuario,
res.DatFecha,
res.IntDocumento,
res.IntTipo,
res.IntValor,
res.StrObs,
res.IntTurno,
res.IdSeguridad,               
            };

            return resultado;
        }

        #endregion
		
		

    }

}
