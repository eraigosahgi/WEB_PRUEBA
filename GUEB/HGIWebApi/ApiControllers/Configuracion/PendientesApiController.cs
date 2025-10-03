using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{
    [Route("api/Pendientes/{action}")]
    public class PendientesApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Parametros;
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConParametrosGenerales; //Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.ParametrosGeneralesNom; // Permiso de Nómina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosParametros;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmParametros;//Permiso CRM
					break;
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsParametros;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.Parametros; //Permiso administrativo
                    break;
            }
        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Pendientes _ctrl = new Ctrl_Pendientes(auth);

                var values = form.Get("values");

                var newRegistro = new TblPendientes();

                newRegistro.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage InsertarMasivo(int cantidad)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);
                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);
                string StrSql = string.Empty;

                StrSql += "/*Se Inahiblitan todos los trigger de la tabla*/";
                StrSql += "ALTER TABLE TblPendientes DISABLE TRIGGER ALL;";

                StrSql += "SET NOCOUNT ON;" + Environment.NewLine;
                StrSql += "SET XACT_ABORT ON;" + Environment.NewLine;

                StrSql += "BEGIN TRY" + Environment.NewLine;
                StrSql += "    BEGIN TRAN;" + Environment.NewLine;
                StrSql += $"    DECLARE @Cantidad INT = {cantidad};" + Environment.NewLine;
                StrSql += $"    DECLARE @Empresa  INT = {auth.App_Parametros.UsuarioCodigoEmpresa};" + Environment.NewLine;
                StrSql += "    IF (@Cantidad IS NULL OR @Cantidad <= 0) BEGIN COMMIT; RETURN; END;" + Environment.NewLine;

                StrSql += "    -- Tomar el más negativo (último real) y bloquear rango durante la inserción" + Environment.NewLine;
                StrSql += "    DECLARE @minNeg INT =" + Environment.NewLine;
                StrSql += "    (" + Environment.NewLine;
                StrSql += "        SELECT MIN(IntDocumento)" + Environment.NewLine;
                StrSql += "        FROM dbo.TblPendientes WITH (UPDLOCK, HOLDLOCK)" + Environment.NewLine;
                StrSql += "        WHERE IntEmpresa = @Empresa AND IntDocumento < 0" + Environment.NewLine;
                StrSql += "    );" + Environment.NewLine;
                StrSql += "    IF @minNeg IS NULL SET @minNeg = 0; -- si no hay negativos, arrancamos en -1" + Environment.NewLine;

                StrSql += "    ;WITH Tally AS" + Environment.NewLine;
                StrSql += "    (" + Environment.NewLine;
                StrSql += "        SELECT TOP (@Cantidad) ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS n" + Environment.NewLine;
                StrSql += "        FROM sys.all_objects" + Environment.NewLine;
                StrSql += "    ), Valores AS" + Environment.NewLine;
                StrSql += "    (" + Environment.NewLine;
                StrSql += "        SELECT" + Environment.NewLine;
                StrSql += "            @Empresa                                           AS IntEmpresa," + Environment.NewLine;
                StrSql += "            CASE WHEN @minNeg < 0 THEN @minNeg - n ELSE -n END AS IntDocumento," + Environment.NewLine;
                StrSql += "            NEWID()                                             AS IdSeguridad," + Environment.NewLine;
                StrSql += "            0                                                   AS IntAsignado" + Environment.NewLine;
                StrSql += "        FROM Tally" + Environment.NewLine;
                StrSql += "    )" + Environment.NewLine;

                StrSql += "    INSERT dbo.TblPendientes (IntEmpresa, IntDocumento, IdSeguridad, IntAsignado)" + Environment.NewLine;
                StrSql += "    SELECT v.IntEmpresa, v.IntDocumento, v.IdSeguridad, v.IntAsignado" + Environment.NewLine;
                StrSql += "    FROM Valores v" + Environment.NewLine;
                StrSql += "    WHERE NOT EXISTS (" + Environment.NewLine;
                StrSql += "        SELECT 1 FROM dbo.TblPendientes p" + Environment.NewLine;
                StrSql += "        WHERE p.IntEmpresa = v.IntEmpresa AND p.IntDocumento = v.IntDocumento" + Environment.NewLine;
                StrSql += "    );" + Environment.NewLine;

                StrSql += "    COMMIT;" + Environment.NewLine;
                StrSql += "END TRY" + Environment.NewLine;
                StrSql += "BEGIN CATCH" + Environment.NewLine;
                StrSql += "    IF @@TRANCOUNT > 0 ROLLBACK;" + Environment.NewLine;
                StrSql += "    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();" + Environment.NewLine;
                StrSql += "    RAISERROR(@ErrMsg, 16, 1);" + Environment.NewLine;
                StrSql += "END CATCH;" + Environment.NewLine;

                StrSql += "/*Se Deshabilitan todos los trigger de la tabla*/";
                StrSql += "ALTER TABLE TblPendientes ENABLE TRIGGER ALL;";

                Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);

                return Request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblPendientes Objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Pendientes _ctrl = new Ctrl_Pendientes(auth);

                TblPendientes tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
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
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_Pendientes _ctrl = new Ctrl_Pendientes(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro: " + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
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
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Pendientes _ctrl = new Ctrl_Pendientes(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Pendientes _ctrl = new Ctrl_Pendientes(auth);

                List<TblPendientes> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
                };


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
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Pendientes _objeto = new Ctrl_Pendientes(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Pendientes _objeto = new Ctrl_Pendientes(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(string Usuario, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Pendientes _objeto = new Ctrl_Pendientes(auth);
                var resultado = _objeto.ConsultarLista(Usuario);

                List<ObjTemporales> temp = new List<ObjTemporales>();

                foreach (var item in resultado)
                {
                    var temporal = new ObjTemporales();
                    temporal.temporal = item;
                    temp.Add(temporal);
                }

                return Request.CreateResponse(HttpStatusCode.OK, temp);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public class ObjTemporales
        {
            public int temporal { get; set; }

        }

        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblPendientes</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblPendientes> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
                res.IntDocumento,
                res.IntAsignado,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblPendientes</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblPendientes res)
        {

            object resultado = new
            {
                res.IntEmpresa,
                res.IntDocumento,
                res.IntAsignado,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

    }
}