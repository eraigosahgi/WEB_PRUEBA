

using FworkHgi;
using HGICtrlNomina.Movimientos;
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
    public class DispersionFondosController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.LiquidarPeriodoNom;

        #region Varios
        //Get Api: LiquidarPeriodo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DispersionFondos/Consultar")]
        public HttpResponseMessage Consultar(ObjConsultarDispersionFondos obj_consultar_dispersion_fondos)
        {
            try
            {
                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();

                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

                obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
                //Ejecutamos el proceso de generar Consignacion del ERP
                nomina_erp.GenerarConsignacion(obj_consultar_dispersion_fondos.Origen, obj_consultar_dispersion_fondos.Banco, obj_consultar_dispersion_fondos.Entidad, obj_consultar_dispersion_fondos.Tercero, obj_consultar_dispersion_fondos.Sucursal, obj_consultar_dispersion_fondos.CCosto, obj_consultar_dispersion_fondos.SubCCosto, obj_consultar_dispersion_fondos.Transaccion, obj_consultar_dispersion_fondos.PintForPago, obj_consultar_dispersion_fondos.DatFechaI, obj_consultar_dispersion_fondos.FechaF, obj_consultar_dispersion_fondos.PintDoci, obj_consultar_dispersion_fondos.PintDocf, obj_consultar_dispersion_fondos.PGeneral, obj_consultar_dispersion_fondos.PVacaciones, obj_consultar_dispersion_fondos.PRetirados, obj_consultar_dispersion_fondos.PStrNomina, obj_consultar_dispersion_fondos.PParametro1, obj_variables_globales);
                
                Ctrl_Consignacion ctrl = new Ctrl_Consignacion(autenticacion);

                //Consultamos la tabla de consignacion del usuarios actual
                var consignacion = ctrl.ConsultarDispersionFondos(obj_consultar_dispersion_fondos.Origen);

                var Datos = consignacion.Select(fondo => new
                {
                    fondo.IdSeguridad,
                    fondo.IntDocumento,
                    fondo.IntEmpresa,
                    fondo.IntId,
                    fondo.IntOrigen,
                    fondo.IntTipoCuenta,
                    fondo.IntValor,
                    fondo.StrArchivo,
                    fondo.StrCuenta,
                    fondo.StrDocumento,
                    fondo.StrEntidad,
                    fondo.StrNombre,
                    fondo.StrObservaciones,
                    fondo.StrTercero,
                    fondo.StrTransaccion,
                    fondo.StrUsuario,
                });

                //Proceso de liquidar periodo
                return Request.CreateResponse(HttpStatusCode.OK, Datos);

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

        // "UTPagos" Origen =1
        // "UPagosElectronicos" Origen=2
        #endregion

        [JwtAuthentication]
        [HttpPost]
        [Route("api/DispersionFondos/GeneraPlano")]
        public HttpResponseMessage GeneraPlano(ObjGeneraPlano obj_generar_plano)
        {
            try
            {
                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();

                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

                obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                ///Ruta del archivo debe ser en el servidor
                ///obj_generar_plano.PArchivo
                
                //Ejecutamos el proceso de generar Consignacion del ERP
                nomina_erp.GeneraPlano(obj_generar_plano.Banco, obj_generar_plano.POrigen, obj_generar_plano.PBanco, obj_generar_plano.PbolMatricula, obj_generar_plano.PEditar, obj_generar_plano.PArchivo, obj_generar_plano.PFechaElab, obj_generar_plano.PFechaApl, obj_variables_globales);
               
                //al terminar de crear el archivo, debe retornar la url del archivo

                //Proceso de liquidar periodo
                return Request.CreateResponse(HttpStatusCode.OK, obj_generar_plano.PArchivo);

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


        /// <summary>
        /// Objeto generar el plano
        /// </summary>        
        public class ObjGeneraPlano
        {
            public string Banco { get; set; }
            public byte POrigen { get; set; }
            public string PBanco { get; set; }
            public bool PbolMatricula { get; set; }
            public bool PEditar { get; set; }
            public string PArchivo { get; set; }
            public DateTime PFechaElab { get; set; }
            public DateTime PFechaApl { get; set; }           
        }


        /// <summary>
        /// Objeto para la consulta de grid para dispersion de fondos
        /// </summary>
        public class ObjConsultarDispersionFondos
    {
            public byte Origen { get; set; }
            public string Banco { get; set; }
            public string Entidad { get; set; }
            public string Tercero { get; set; }
            public string Sucursal { get; set; }
            public string CCosto { get; set; }
            public string SubCCosto { get; set; }
            public string Transaccion { get; set; }
            public byte PintForPago { get; set; }
            public DateTime DatFechaI { get; set; }
            public DateTime FechaF { get; set; }
            public long PintDoci { get; set; }
            public long PintDocf { get; set; }
            public byte PGeneral { get; set; }
            public byte PVacaciones { get; set; }
            public byte PRetirados { get; set; }
            public string PStrNomina { get; set; }
            public string PParametro1 { get; set; }
        }


    }
}