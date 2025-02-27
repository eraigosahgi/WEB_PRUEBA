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
using HGICtrlCrm;
using System.Data.Entity;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Terceros;

namespace HGIWebApi.ApiControllers
{


    [Route("api/GestionTerceros/{action}")]
    public class GestionTercerosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.CrmGestionTerceros;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="codigo_Tercero"></param>
        /// <param name="factura"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarDocumentosGTercero(string codigo_Tercero, short factura, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Documentos _ctrl = new Ctrl_Documentos(auth);

                List<TblDocumentos> documentos = _ctrl.ConsultarDocumentosGTercero(codigo_Tercero, factura);

                object resultado;

                //Generamos respuesta de la petición
                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = ConvertirDoc(documentos)
                };

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        private static object ConvertirDoc(List<TblDocumentos> result)
        {
            object resultado = result.Select(res => new
            {
                res.IntTransaccion,
                res.IntDocumento,
                res.IntDocRef,
                res.DatFecha,
                res.IntValor,
                res.IntIva,
                res.IntTotal,
                res.IdSeguridad
            });

            return resultado;
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/GestionTerceros/obtenerDatosHistorico")]

        public HttpResponseMessage ObtenerDatosHistorico(string PTercero, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                /// llama la s instancias
                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
                Ctrl_Terceros ctrl_Terco = new Ctrl_Terceros(autenticacion);

                /* Cartera  */
                decimal carteraSaldo = ctrl_erp.GetCarteraSaldo("*", 0, "0", PTercero, "0", 1, 1);

                /*Ventas  */
                decimal ventas = ctrl_erp.GetVentas("*", 0, PTercero);

                /* Pagos */
                decimal pagos = ctrl_erp.GetPagos("*", 0, PTercero);

                //Pagos Promedio Mes
                var pagosPromedioMes = ctrl_erp.GetPagosDias(0, PTercero, AgnoActual, PeriodoActual);

                // Pagos Promedio Año 
                var PagoPromedioAño = ctrl_erp.GetPagosDias(0, PTercero, AgnoActual, 0);

                // Pagos Promedio General 
                var PagoPromedioGeneral = ctrl_erp.GetPagosDias(0, PTercero, 0, 0);

                // Dias Mora mayor 
                var diasMoraMayor = ctrl_erp.GetCarteraEdad(1, PTercero);

                // Dias Mora Promedio
                var diasMoraPromedio = ctrl_erp.GetCarteraEdad(2, PTercero);

                // Cupo Credito  Total  //
                var cupocreditoTotal = ctrl_Terco.Consultar(PTercero);
                var cupocreditoTotal1 = cupocreditoTotal.IntCupo;


                // Cupo Credito Disponible
                var cupoCreditoDisponible = cupocreditoTotal1 - carteraSaldo;

                //Pagos Mayor Mes
                var pagosMayorMes = ctrl_erp.GetPagosDias(1, PTercero, AgnoActual, PeriodoActual);

                // Pagos Mayor Año 
                var PagoMayorAño = ctrl_erp.GetPagosDias(1, PTercero, AgnoActual, 0);

                // Pagos Mayor General 
                var PagoMayorGeneral = ctrl_erp.GetPagosDias(1, PTercero, 0, 0);




                var result = new
                {

                    CarteraSaldo = carteraSaldo,
                    Ventas = ventas,
                    Pagos = pagos,


                    PagosPromedioMes = pagosPromedioMes,
                    PagoPromedioAño = PagoPromedioAño,
                    PagoPromedioGeneral = PagoPromedioGeneral,

                    PagosMayorMes = pagosMayorMes,
                    PagoMayorAño = PagoMayorAño,
                    PagoMayorGeneral = PagoMayorGeneral,

                    DiasMoraMayor = diasMoraMayor,
                    DiasMoraPromedio = diasMoraPromedio,

                    CupocreditoTotal1 = cupocreditoTotal1,
                    CupoCreditoDisponible = cupoCreditoDisponible,



                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

    }


}


