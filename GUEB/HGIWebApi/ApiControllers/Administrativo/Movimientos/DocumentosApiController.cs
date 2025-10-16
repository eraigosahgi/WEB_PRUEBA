using DevExpress.DataAccess.ConnectionParameters;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using static HGICtrlAdministrativo.Movimientos.Ctrl_Documentos;
using static HGInetFormularios.Ctrl_OrdenCompra;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocumentosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Documentos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Documentos };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>               
        IEnumerable<string> vals;
        private string contexto = "admin"; // valor por defecto admin
        /// <summary>
        /// Método para actualizr el permiso según aplicativo
        /// </summary>
        private void ActualizarPermisoAplicacion(bool PV = false)

        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    if (PV)
                    {
                        CodigoOpcion = CodigosPermisos.PosDocumentoPV; // POS
                        break;
                    }
                    CodigoOpcion = CodigosPermisos.PosDocumentos; // POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Documentos; // Administrativo
                    break;
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/Consultar")]
        public HttpResponseMessage Consultar(string codigo_transaccion)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                List<TblDocumentos> documentos = _documento.Consultar(codigo_transaccion);

                object resultado;
                //Resultado de validación con permisos
                resultado = documentos.Select(d => new
                {
                    d.IntTransaccion,
                    d.IntDocumento,
                    d.StrTercero,
                    d.DatFecha,
                    d.IntDocRef,
                    d.DatVencimiento,
                    d.StrPlazo,
                    d.IntPorDescuento,
                    d.StrReferencia1,
                    Permiso = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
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

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultaGeneral")]
        public HttpResponseMessage ConsultaGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                Ctrl_DocumentosElectronicos _doc_elec = new Ctrl_DocumentosElectronicos(auth);

                List<TblDocumentos> documentos = _documento.ConsultarGeneral(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero);

                object resultado;
                //Resultado de validación con permisos
                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = documentos.Select(d => new
                    {
                        d.IdSeguridad,
                        IntTransaccion = string.Format("{0}-{1}", d.IntTransaccion, d.TblTransacciones.StrDescripcion),
                        StrTransaccion = d.IntTransaccion,
                        IntDocumento = string.Format("{0}{1}", (string.IsNullOrEmpty(d.TblTransacciones.StrPrefijo) ? "" : string.Format("{0} - ", d.TblTransacciones.StrPrefijo)), d.IntDocumento),
                        d.DatFecha,
                        d.DatVencimiento,
                        d.IntDocRef,
                        d.StrTercero,
                        Nombre_Tercero = (d.TblTerceros != null) ? d.TblTerceros.StrNombre : "",
                        IntValor = d.IntValor * d.TblTransacciones.IntOperacionDoc,
                        IntTotal = d.IntTotal * d.TblTransacciones.IntOperacionDoc,
                        IntValor1 = d.IntValor1 * d.TblTransacciones.IntOperacionDoc,
                        IntValor2 = d.IntValor2 * d.TblTransacciones.IntOperacionDoc,
                        IntValor3 = d.IntValor3 * d.TblTransacciones.IntOperacionDoc,
                        IntValor4 = d.IntValor4 * d.TblTransacciones.IntOperacionDoc,
                        IntSubtotal = d.IntSubtotal * d.TblTransacciones.IntOperacionDoc,
                        IntIva = d.IntIva * d.TblTransacciones.IntOperacionDoc,
                        IntRetIva = d.IntRetIva * d.TblTransacciones.IntOperacionDoc,
                        IntRetIca = d.IntRetIca * d.TblTransacciones.IntOperacionDoc,
                        IntRetFte = d.IntRetFte * d.TblTransacciones.IntOperacionDoc,
                        d.StrPlazo,
                        d.StrFormaDePagoDian,
                        d.IntPorDescuento,
                        IntDDescuento = d.IntDDescuento * d.TblTransacciones.IntOperacionDoc,
                        IntVrImpuesto1 = d.IntVrImpuesto1 * d.TblTransacciones.IntOperacionDoc,
                        IntNeto = d.IntNeto * d.TblTransacciones.IntOperacionDoc,
                        d.StrReferencia1,
                        tipo_documento = d.TblTransacciones.IntTipoDocumentoElectronico,
                        tipo_transaccion = d.TblTransacciones.IntCausacion,
                        documento = d.IntDocumento,
                        facturae = new
                        {
                            IntEstado = (d.TblFacturaE != null) ? d.TblFacturaE.IntEstado : 0,
                            descripcion_estado = (d.TblFacturaE != null) ? (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.TblFacturaE.IntEstado))) : string.Empty,
                            StrRutaXML = (d.TblFacturaE != null) ? d.TblFacturaE.StrRutaXML : string.Empty,
                            StrRutaPDF = (d.TblFacturaE != null) ? d.TblFacturaE.StrRutaPDF : string.Empty,
                            IntProcesoFinalizado = (d.TblFacturaE != null) ? d.TblFacturaE.IntProcesoFinalizado : 0,
                            IntAceptacionAdquiriente = (d.TblFacturaE != null) ? d.TblFacturaE.IntAceptacionAdquiriente : 0,
                            StrMotivoRechazo = (d.TblFacturaE != null) ? d.TblFacturaE.StrMotivoRechazo : string.Empty,
                            StrUrlAuditoria = (d.TblFacturaE != null) ? d.TblFacturaE.StrUrlAuditoria : string.Empty,
                            IdSeguridad = (d.TblFacturaE != null) ? d.TblFacturaE.IdSeguridad.ToString() : string.Empty,
                        },
                        url_compraelec = (d.TblTransacciones.IntTipoDocumentoElectronico == 6) ? "CompraElectronica" : string.Empty

                    })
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

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarPorDocumento")]
        public HttpResponseMessage ConsultarPorDocumento(Guid id_seguridad)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(id_seguridad);

                if (documento == null)
                    throw new ApplicationException("Documento no encontrado");

                //Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
                //**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
                //Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

                var resultado = Convertir(documento, string.Empty, auth, habilitar_documento);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/RecalcularValores")]
        public HttpResponseMessage RecalcularValores(Guid id_seguridad)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(id_seguridad);

                if (documento == null)
                    throw new ApplicationException("Documento no encontrado");

                var calcular = true;

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos _docFe = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos(auth);
                TblFacturaE documento_fe = _docFe.ConsultarPorCodigo(documento.IntTransaccion, documento.IntDocumento);


                if (documento_fe != null && documento_fe.IntProceso.Equals(94))
                {
                    if (calcular == true)
                    {
                        calcular = false;
                    }
                }
                else if (documento_fe != null && documento_fe.IntEstado == 300)
                {
                    calcular = false;
                    calcular = false;
                }
                else
                {
                    if (calcular == false)
                    {
                        calcular = false;
                    }
                }


                if (calcular)
                {
                    Ctrl_Documentos Ctrl = new Ctrl_Documentos(auth);
                    Ctrl.RecalcularValores(documento);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "RecalcularValores con Exito");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/TotalizarDocumento")]
        public HttpResponseMessage TotalizarDocumento(Guid id_seguridad, bool procesa_inv = true)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(id_seguridad);

                if (documento == null)
                    throw new ApplicationException("Documento no encontrado");

                var calcular = true;

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos _docFe = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos(auth);
                TblFacturaE documento_fe = _docFe.ConsultarPorCodigo(documento.IntTransaccion, documento.IntDocumento);


                if (documento_fe != null && documento_fe.IntProceso.Equals(94))
                {
                    if (calcular == true)
                    {
                        calcular = false;
                    }
                }
                else if (documento_fe != null && documento_fe.IntEstado == 300)
                {
                    calcular = false;
                    calcular = false;
                }
                else
                {
                    if (calcular == false)
                    {
                        calcular = false;
                    }
                }


                if (calcular)
                {
                    Ctrl_Documentos Ctrl = new Ctrl_Documentos(auth);
                    Ctrl.RecalcularValores(documento, procesa_inv);
                    documento = _documento.ConsultarPorCodigo(id_seguridad);
                    var resultado = Convertir(documento, "", auth, true);
                    return Request.CreateResponse(HttpStatusCode.OK, resultado);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/PausarDocumentoPOS")]
        public HttpResponseMessage PausarDocumentoPOS(string transaccion)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                int EmpresaActual = auth.App_Parametros.UsuarioCodigoEmpresa;
                string UsuarioActual = auth.App_Usuario;

                string StrSql = string.Empty;
                StrSql += "DECLARE @Empresa INT = " + EmpresaActual + ";" + Environment.NewLine;
                StrSql += "DECLARE @Usuario VARCHAR(50) = '" + UsuarioActual + "';" + Environment.NewLine;
                StrSql += "DECLARE @Transaccion VARCHAR(50) = '" + transaccion + "';" + Environment.NewLine;

                StrSql += ";WITH TemporalesUsuario AS" + Environment.NewLine;
                StrSql += "(" + Environment.NewLine;
                StrSql += "  SELECT ut.IntEmpresa, ut.StrUsuario, TRY_CAST(ut.StrTemporal AS INT) AS IntTemporal" + Environment.NewLine;
                StrSql += "  FROM dbo.TblUsuariosTemporales ut" + Environment.NewLine;
                StrSql += "  WHERE ut.IntEmpresa = @Empresa" + Environment.NewLine;
                StrSql += "    AND ut.StrUsuario = @Usuario" + Environment.NewLine;
                StrSql += "    AND TRY_CAST(ut.StrTemporal AS INT) IS NOT NULL" + Environment.NewLine;
                StrSql += ")," + Environment.NewLine;

                StrSql += "PendientesUsuario AS" + Environment.NewLine;
                StrSql += "(" + Environment.NewLine;
                StrSql += "  SELECT tu.IntEmpresa, tu.StrUsuario, tu.IntTemporal" + Environment.NewLine;
                StrSql += "  FROM TemporalesUsuario tu" + Environment.NewLine;
                StrSql += "  JOIN dbo.TblPendientes p" + Environment.NewLine;
                StrSql += "    ON p.IntEmpresa   = tu.IntEmpresa" + Environment.NewLine;
                StrSql += "   AND p.IntDocumento = tu.IntTemporal" + Environment.NewLine;
                StrSql += ")" + Environment.NewLine;

                StrSql += "SELECT TOP (1) pu.IntEmpresa, pu.StrUsuario, pu.IntTemporal AS IntDocumentoDisponible" + Environment.NewLine;
                StrSql += "FROM PendientesUsuario pu" + Environment.NewLine;
                StrSql += "WHERE NOT EXISTS (" + Environment.NewLine;
                StrSql += "  SELECT 1 FROM dbo.TblDocumentos d" + Environment.NewLine;
                StrSql += "  WHERE d.IntEmpresa   = pu.IntEmpresa" + Environment.NewLine;
                StrSql += "    AND d.IntDocumento = pu.IntTemporal" + Environment.NewLine;
                StrSql += "    AND d.IntTransaccion = @Transaccion" + Environment.NewLine;
                StrSql += ")" + Environment.NewLine;
                StrSql += "ORDER BY pu.IntTemporal DESC;" + Environment.NewLine;

                try
                {
                    DataTable dt = new DataTable();
                    var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
                    dt = CMD.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];

                    return Request.CreateResponse(HttpStatusCode.OK, dt);
                }
                catch (Exception exception)
                {
                    throw new ApplicationException(exception.Message, exception.InnerException);
                }
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarPorDocumento")]
        public HttpResponseMessage ConsultarPorDocumento(string codigo_transaccion, int codigo_documento, bool valida_permiso = true, string codigo_caja = "")
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

                Ctrl_Empresas _emp = new Ctrl_Empresas(auth);
                TblEmpresas empresa_info = _emp.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                bool nuevo_doc = false;

                if (documento == null)
                {
                    if (empresa_info.IntTempxUsuario)
                    {
                        Ctrl_UsuariosTemporales _temp = new Ctrl_UsuariosTemporales(auth);
                        List<TblUsuariosTemporales> temp_usuario = _temp.ConsultarListaxUsuario(auth.App_Usuario);

                        if (temp_usuario.Any(u => u.StrTemporal == codigo_documento.ToString()))
                        {
                            TblDocumentos new_doc = new TblDocumentos();

                            new_doc.IntDocumento = codigo_documento;
                            new_doc.IntTransaccion = codigo_transaccion;
                            new_doc.DatFecha = DateTime.Today;
                            new_doc.DatFecha1 = DateTime.Today;
                            new_doc.DatFecha2 = DateTime.Today;
                            new_doc.DatFecha3 = DateTime.Today;
                            new_doc.DatFecha4 = DateTime.Today;
                            new_doc.DatVencimiento = DateTime.Today;
                            new_doc.DatFechaGra = DateTime.Now;
                            new_doc.DatFeclDescuentoFin = DateTime.Today;
                            new_doc.IntCaja = codigo_caja;

                            documento = _documento.Insertar(new_doc, true, true);

                            nuevo_doc = true;
                        }
                        else
                        {
                            throw new ApplicationException("Documento no encontrado");
                        }
                    }
                    else
                    {
                        throw new ApplicationException("Documento no encontrado");
                    }
                }

                if (empresa_info.IntTempxUsuario)
                {
                    Ctrl_UsuariosTemporales _temp = new Ctrl_UsuariosTemporales(auth);
                    List<TblUsuariosTemporales> docs_temporales = _temp.Consultar();

                    if (docs_temporales.Any(u => u.StrTemporal == codigo_documento.ToString()))
                    {
                        List<TblUsuariosTemporales> temp_usuario = _temp.ConsultarListaxUsuario(auth.App_Usuario);

                        if (!temp_usuario.Any(u => u.StrTemporal == codigo_documento.ToString()))
                            throw new ApplicationException("Documento temporal no esta asignado a este usuario");
                    }
                }

                //Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
                //**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
                //Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

                var resultado = Convertir(documento, string.Empty, auth, habilitar_documento, nuevo_doc);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        //Consulta para obtener el concepto segun la clase del documento que se esta descargando en pagos.
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarConceptoClase")]
        public HttpResponseMessage ConsultarConceptoClase(string codigo_transaccion, int codigo_documento, bool valida_permiso = false)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

                Ctrl_ProductosClase _clase = new Ctrl_ProductosClase(auth);

                TblClases clase;

                if (documento == null)
                {
                    clase = _clase.Consultar("0");
                }
                else
                {
                    clase = _clase.Consultar(documento.StrClase);
                }

                object resultado = new
                {
                    clase.StrIdClase,
                    clase.StrConcepto,
                    documento.StrTercero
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
        [HttpPost]
        [Route("api/Documentos/Insertar")]
        public HttpResponseMessage Insertar(TblDocumentos TblDocumentos, bool valida_pv = false)
        {

            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                //Guardamos registro
                TblDocumentos documento = _documento.Insertar(TblDocumentos, valida_pv);

                var resultado = Convertir(documento, "", auth, true);

                //Respuesta correcta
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
        [Route("api/Documentos/InsertarDesdeDetallePago")]
        public HttpResponseMessage InsertarDesdeDetallePago(TblDocumentos TblDocumentos)
        {

            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                //Guardamos registro
                TblDocumentos documento = _documento.GuardarDocumentoDesdePago(TblDocumentos);

                var resultado = Convertir(documento, "", auth, true);

                //Respuesta correcta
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
        [Route("api/Documentos/Actualizar")]
        public HttpResponseMessage Actualizar(TblDocumentos TblDocumentos)
        {

            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                //Guardamos registro
                TblDocumentos documento = _documento.Actualizar(TblDocumentos);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
                //HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

                //guarda el mensaje de excepcion si genera la contabilidad
                string msg_excep = string.Empty;

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                //Proceso de Contabilizacion en Linea
                if (empresa.IntInterfazLinea == 1)
                {
                    try
                    {
                        FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(documento.IntDocumento, documento.IntTransaccion, auth, ref msg_excep, ref obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        if (e.Message.Contains("Sintaxis incorrecta"))
                        {
                            msg_excep = "Favor verifique la parametrización contable";
                        }
                        else
                        {
                            msg_excep = e.Message;
                        }
                    }
                }

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                TblTransacciones transaccion = _transaccion.Consultar(TblDocumentos.IntTransaccion);

                //Valida si genera documento Auxiliar
                if (transaccion.IntGenDocumento == 1)
                {
                    //Proceso Inventario
                    Ctrl_ProcesosAdmin procesos_adm = new Ctrl_ProcesosAdmin(auth);

                    try
                    {
                        bool IntVrUnitarioProduccion = (transaccion.IntVrUnitarioProduccion == 1) ? true : false;

                        procesos_adm.CrearDocumentoAuxiliar(TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento, documento.IntAnoCartera, documento.IntPeriodoCartera, IntVrUnitarioProduccion, obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        msg_excep = string.Format("{0} No se pudo generar el documento Auxiliar. Detalle: {1}", msg_excep, e.Message);
                    }

                    try
                    {
                        TblDocumentos documento_aux = _documento.ConsultarPorCodigo(transaccion.IntTransaccionGenDocumento, TblDocumentos.IntDocumento);

                        if (documento_aux != null)
                        {
                            //Proceso Inventario
                            Task envio = procesos_adm.ProcesosInventario("procesobtnhgi", documento_aux, obj_variables_globales);
                        }
                    }
                    catch (Exception e)
                    {
                        msg_excep = string.Format("{0} No se pudo procesar el invetario para el documento Auxiliar. Detalle: {1}", msg_excep, e.Message);
                    }
                }


                var resultado = Convertir(documento, msg_excep, auth, true);
                //Respuesta correcta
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
        [Route("api/Documentos/Eliminar")]
        public HttpResponseMessage Eliminar(Guid doc_idSeguridad)
        {

            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

                string mensaje = "";

                if (contexto == "pos")
                {
                    Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(auth);

                    var permisos_detalle = ctrl_permisos.ConsultarPorCodigo(auth.App_Usuario, "26402130").ToList();                  

                    if (permisos_detalle[0].Eliminar == true && auth.App_Opcion_Usuario.Gestion == true)
                    {
                        if (documento.IntEstado == 0)
                        {
                            _documento.Eliminar(documento, out mensaje);
                        }
                        else
                        {
                            throw new ApplicationException("No se puede eliminar el documento porque ya fue enviado a la DIAN");
                        }
                    }
                    else if (permisos_detalle[0].Eliminar == true && documento.Impresiones == 0)
                    {
                        if (documento.TblDocumentosPago.Count == 0)
                        {
                            _documento.Eliminar(documento, out mensaje);
                        }
                        else
                        {
                            throw new ApplicationException("No se puede eliminar el documento porque tiene pagos");
                        }
                    }
                    else if (permisos_detalle[0].Eliminar == false && documento.TblDetalleDocumentos.Count == 0 && documento.TblDocumentosPago.Count == 0 && documento.Impresiones == 0)
                    {
                        _documento.Eliminar(documento, out mensaje);
                    }
                    else
                    {
                        throw new ApplicationException("El usuario no cuenta con los permisos para eliminar el documento");
                    }
                }
                else
                {
                    _documento.Eliminar(documento, out mensaje);
                }

                return Request.CreateResponse(HttpStatusCode.OK, mensaje);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        /// <summary>
        /// Convertir la respuesta de documentos
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="msg_excep"></param>
        /// <param name="auth"></param>
        /// <returns></returns>
        public static object Convertir(TblDocumentos documento, string msg_excep, ModeloAutenticacion auth, bool habilitar_documento, bool nuevo_doc = false)
        {

            if (documento == null)
            {
                throw new ApplicationException("No se encontro documento");
            }
            //Se agrega validacion del documento si esta en un estado pausado por la DIAN para que no lo puedan modificar y solo se pueda enviar
            HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos _docFe = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos(auth);
            TblFacturaE documento_fe = _docFe.ConsultarPorCodigo(documento.IntTransaccion, documento.IntDocumento);

            var habilitar_btndian = true;
            if (documento_fe != null && (documento_fe.IntProceso.Equals(94) || documento_fe.IntProceso.Equals(95)))
            {
                if (habilitar_documento == true)
                {
                    habilitar_documento = false;
                }
            }
            else if (documento_fe != null && documento_fe.IntEstado == 300)
            {
                habilitar_documento = false;
                //habilitar_btndian = false;
            }
            else
            {
                if (habilitar_documento == false)
                {
                    habilitar_btndian = false;
                }
            }

            var habilitar_btnpago = false;
            var habilitar_btncuotas = false;
            var habilitar_btneliminar = false;

            if (auth.App_Opcion_Usuario.Eliminar)
            {
                habilitar_btneliminar = true;
            }


            if (documento_fe == null && (auth.App_Opcion_Usuario.Gestion == false) && (documento.Impresiones > 0 && (documento.IntNeto != 0 && documento.IntPago >= documento.IntNeto)))
            {
                habilitar_documento = false;
                habilitar_btnpago = false;
                habilitar_btneliminar = false;
            }

            HGICtrlGeneral.Configuracion.Ctrl_Transacciones _tran = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
            TblTransacciones transaccion = _tran.Consultar(documento.IntTransaccion);

            // Bloque de boton Dian si no se ha cancelado en su totalidad
            if (documento_fe != null && transaccion.IntPuntoVenta == 1)
            {
                if (documento.IntPago == 0 && documento.IntTotal == 0)
                {
                    habilitar_btndian = false;
                }

                if (documento.IntPago < documento.IntTotal)
                {
                    habilitar_btndian = false;
                }

                //Se agrega para que no active el boton de la Dian hasta que se finalice el documento
                if (documento.Impresiones == 0 && documento.IntActivacion == 0 && auth.App_Codigo == 26)
                {
					habilitar_btndian = false;
				}
            }            

            if (transaccion.IntManCuotas == 1)
            {
                habilitar_btncuotas = true;
            }

            if (transaccion.IntPuntoVenta == 1 && habilitar_documento == true)
            {
                habilitar_btnpago = true;
            }

            if (auth.App_Opcion_Usuario.Gestion == false && habilitar_documento == true && documento.Impresiones > 0)
            {
                habilitar_documento = false;
                habilitar_btnpago = false;
                habilitar_btneliminar = false;
            }

            var habilitar_btnajuste = false;
            if (transaccion.IntPermiteAjuste == 1 && habilitar_documento == true)
            {
                habilitar_btnajuste = true;
            }

            var inactivar_btnimprimir = false;
            if (transaccion.IntTipoDocumentoElectronico > 0 && transaccion.IntTipoDocumentoElectronico != 4 && transaccion.IntTipoDocumentoElectronico != 6)
            {
                if (documento_fe != null)
                {
                    if (documento_fe.IntProceso < 8 || documento_fe.IntProceso == 92 || documento_fe.IntProceso == 93 || documento_fe.IntProceso == 94)
                    {
                        inactivar_btnimprimir = true;
                    }
                }
                else
                {
                    inactivar_btnimprimir = true;
                }
            }

            Ctrl_Productos _producto = new Ctrl_Productos(auth);
            Ctrl_ProductosEnsamble _ensamble = new Ctrl_ProductosEnsamble(auth);

            object resultado = new
            {
                habilitar_documento,
                habilitar_btndian,
                habilitar_btnpago,
                habilitar_btnajuste,
                habilitar_btncuotas,
                habilitar_btneliminar,
                inactivar_btnimprimir,
                nuevo_doc,
                mensaje_contable = msg_excep,
                documento.IntTransaccion,
                documento.IntDocumento,
                documento.IntVinculado,
                documento.StrTercero,
                documento.StrTerceroAux,
                documento.DatFecha,
                documento.IntTranAux,
                documento.IntDocRef,
                documento.DatVencimiento,
                documento.StrPlazo,
                documento.StrFormaDePagoDian,
                documento.IntPorDescuento,
                documento.IntValor,
                documento.IntSubtotal,
                documento.IntDDescuento,
                documento.IntIva,
                documento.IntVrImpuesto1,
                documento.IntTotal,
                documento.IntRetFte,
                documento.IntRetIva,
                documento.IntRetCree,
                documento.IntRetIca,
                documento.IntNeto,
                documento.IdSeguridad,
                documento.StrMoneda,
                documento.IntConceptoNotasDian,
                documento.StrConceptoDocAdicional,
                documento.StrObservaciones,
                documento.intPorIntereses,
                documento.IntIntereses,
                documento.DatFecha1,
                documento.DatFecha2,
                documento.DatFecha3,
                documento.DatFecha4,
                documento.StrReferencia1,
                documento.IntBodega,
                documento.IntBodegaDes,
                documento.IntPedido,
                documento.IntCartera,
                documento.StrSucursal,
                documento.StrCCosto,
                documento.StrSubCCosto,
                documento.IntCuotas,
                documento.IntIntervaloCuotas,
                documento.IntTotalesManual,
                documento.StrDVendedor,
                documento.StrClase,
                documento.IntOtrosCobros,
                documento.StrParametroDoc,
                documento.IntPuntos,
                detalles = documento.TblDetalleDocumentos.Where(det => det.IdProductoPpal == null || transaccion.IntManEnsamble == 0).Select(det => new
                {
                    det.IntTransaccion,
                    det.IntDocumento,
                    det.StrProducto,
                    Ensamble = (transaccion.IntManEnsamble == 1) ? _ensamble.ProductoConEnsamble(det.StrProducto) : false,
                    StrDescripcion = _producto.ConsultarDescripcion(det.StrProducto),
                    det.IntGratis,
                    det.IntBienCubierto,
                    det.IntCantidad,
                    det.IntValorUnitario,
                    det.IntValorIva,
                    det.IntValorTotal,
                    IntPorDescuento = det.IntPorDescuento,
                    det.IntValorDescuento,
                    det.IntVrImpuesto1,
                    det.IntVrImpuesto2,
                    det.IntValorCosto,
                    det.IntVlrBaseImpto,
                    det.IdSeguridad,
                    det.IntId,
                    det.StrSucursal,
                    det.StrCCosto,
                    det.StrSubCCosto,
                    det.IntValorImpPlastico,
                    det.StrLote,
                    det.StrTalla,
                    det.StrColor,
                    det.IntFactor,
                    det.StrSerie,
                    det.StrSerie1,
                    det.StrSerie2,
                    det.StrSerie3,
                    det.DatFecha1,
                    det.DatFecha2,
                    det.IntDocRefD,
                    det.IdProductoPpal,
                    //ensamble = (det.TblEnsamble != null) ? true : false,
                    IntTotal = (det.IntValorTotal) + (det.IntValorIva + det.IntVrImpuesto1 + det.IntVrImpuesto2) - det.IntValorDescuento
                }).OrderBy(d => d.IntId),
                facturae = new
                {
                    IntEstado = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntEstado : 0,
                    descripcion_estado = (documento.TblFacturaE != null) ? (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)documento.TblFacturaE.IntEstado))) : string.Empty,
                    StrRutaXML = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrRutaXML : string.Empty,
                    StrRutaPDF = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrRutaPDF : string.Empty,
                    IntProcesoFinalizado = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntProcesoFinalizado : 0,
                    IntAceptacionAdquiriente = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntAceptacionAdquiriente : 0,
                    StrMotivoRechazo = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrMotivoRechazo : string.Empty,
                    StrUrlAuditoria = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrUrlAuditoria : string.Empty,
                },
                Permiso = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    auth.App_Opcion_Usuario.Gestion,
                }
            };

            return resultado;
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarQrySaldoPedidos")]
        public HttpResponseMessage ConsultarQrySaldoPedidos(string bodega, string tercero, string transaccion)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_QrySaldoPedidos _QrySaldoPedidos = new Ctrl_QrySaldoPedidos(auth);

                var documentos = _QrySaldoPedidos.Consultar(true, bodega, tercero, transaccion);

                object resultado;
                //Resultado de validación con permisos
                resultado = documentos.Select(Codigo => new
                {
                    Codigo,
                    Descripcion = Codigo.ToString()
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

        #region Pedidos        
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/CargarPedido")]
        public HttpResponseMessage CargarPedido(string transaccion_pedido, string pedido, string key_code, string transaccion, int documento, string tercero, string bodega)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin _controlador = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);

                //Se deben validar estas variables
                short transaccion_tipo_pedido = 1;
                bool transaccion_facturaE = true;
                string mensaje = string.Empty;
                string doc = documento.ToString();
                //Cargamos el pedido usando las librerias del ERP
                try
                {
                    doc = _controlador.CargarPedido_Encabezado(transaccion_pedido, Convert.ToInt32(pedido), key_code, transaccion_tipo_pedido, transaccion, ref doc, tercero, transaccion_facturaE, bodega, ref mensaje);
                }
                catch (Exception e)
                {
                    mensaje = mensaje + " | " + e.Message;
                }

                //Consultamos el documento
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                TblDocumentos tdocumento = _documento.ConsultarPorCodigo(transaccion, Convert.ToInt32(doc));

                //Proceso que hace ERP
                _documento.RecalcularValores(tdocumento);

                tdocumento = _documento.ConsultarPorCodigo(transaccion, Convert.ToInt32(doc));

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
                //HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

                //guarda el mensaje de excepcion si genera la contabilidad
                string msg_excep = string.Empty;

                //Proceso de Contabilizacion en Linea
                if (empresa.IntInterfazLinea == 1)
                {
                    try
                    {
                        HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                        ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                        obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                        FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(tdocumento.IntDocumento, tdocumento.IntTransaccion, auth, ref msg_excep, ref obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        mensaje = mensaje + " | " + e.Message;
                    }
                }

                var resultado = Convertir(tdocumento, mensaje, auth, true);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/CargarDocumentoF8")]
        public HttpResponseMessage CargarDocumentoF8(string transaccion, int documento_nuevo, string transaccion_carga, int documento_cargar)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin _controlador = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);

                string mensaje = string.Empty;

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                //Cargamos el pedido usando las librerias del ERP
                try
                {
                    var result_documento = _controlador.CargarDocumentoF8(transaccion, documento_nuevo.ToString(), transaccion_carga, documento_cargar, ref mensaje, obj_variables_globales);
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                }

                //Consultamos el documento
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                TblDocumentos tdocumento = _documento.ConsultarPorCodigo(transaccion, documento_nuevo);

                //Proceso que hace ERP
                _documento.RecalcularValores(tdocumento);

                tdocumento = _documento.ConsultarPorCodigo(transaccion, documento_nuevo);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
                //HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

                //guarda el mensaje de excepcion si genera la contabilidad
                string msg_excep = string.Empty;

                //Proceso de Contabilizacion en Linea
                if (empresa.IntInterfazLinea == 1)
                {
                    try
                    {
                        FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(tdocumento.IntDocumento, tdocumento.IntTransaccion, auth, ref msg_excep, ref obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        mensaje = mensaje + " | " + e.Message;
                    }
                }

                var resultado = Convertir(tdocumento, mensaje, auth, true);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #region Consulta
        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarPorDocumentoPagoPos")]
        public HttpResponseMessage ConsultarPorDocumentoPagoPos(string codigo_transaccion, int codigo_documento)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                //Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

                //List<TblDocumentosPago> documento = _documento.ConsultarPagosPos(codigo_transaccion, codigo_documento);

                //if (documento == null)
                //	return Request.CreateResponse(HttpStatusCode.OK, string.Empty);

                //Ctrl_Documentos doc = new Ctrl_Documentos(auth);
                //TblDocumentos objeto_doc = doc.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

                //decimal Pagado = documento.Sum(x => x.IntValor);

                //decimal Cambio = (objeto_doc.IntTotal - Pagado) * -1;

                //object resultado = new
                //{
                //	Cambio,
                //	Pagado,
                //	pago = documento.Select(pago => new
                //	{
                //		pago.IdSeguridad,
                //		FPago = pago.IntForPago.ToString(),
                //		Banco = pago.StrBanco.ToString(),
                //		DocRef = pago.StrDocref,
                //		Valor = pago.IntValor,
                //		StrObservaciones = pago.StrObservaciones

                //	})
                //};

                //Generamos respuesta de la petición
                var resultado = ConvertirDocumentoPago(codigo_transaccion, codigo_documento, auth);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Consulta lista de pagos por documento
        /// </summary>
        /// <param name="loadOptions">Opciones de carga</param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarPorDocumentoPagoPosNew")]
        public HttpResponseMessage ConsultarPorDocumentoPagoPosNew(DataSourceLoadOptions loadOptions, int skip, int take, string codigo_transaccion, string codigo_documento, bool valida_permiso = true)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

                // Consultar pagos del documento
                //List<TblDocumentosPago> documento = _documento.ConsultarPagosPos(codigo_transaccion, codigo_documento);
                var documento = _documento.ConsultarPagosPos(loadOptions, codigo_transaccion, Int32.Parse(codigo_documento));

                if (documento == null)
                    return Request.CreateResponse(HttpStatusCode.OK, "");

                //// Instanciar objeto de Ctrl_Documentos
                //Ctrl_Documentos doc = new Ctrl_Documentos(auth);
                //TblDocumentos objeto_doc = doc.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

                // Calcular valor pagado
                //decimal Pagado = documento.Sum(x => x.IntValor);

                // Calcular cambio
                //decimal Cambio = (objeto_doc.IntTotal - Pagado) * -1;

                //if (Cambio > 0)
                //{
                //    objeto_doc.IntPago = Pagado;
                //    objeto_doc.IntCambio = Cambio;
                //    doc.Actualizar(objeto_doc);
                //}

                //// Generar respuesta
                //object resultado = new
                //{
                //    Cambio,
                //    Pagado,
                //    pago = documento.Select(pago => new
                //    {
                //        IdSeguridad = pago.IdSeguridad,
                //        IdRegistro = pago.IdRegistro,
                //        IntTransaccion = pago.IntTransaccion,
                //        IntDocumento = pago.IntDocumento,
                //        IntForPago = pago.IntForPago.ToString(),
                //        StrBanco = pago.StrBanco.ToString(),
                //        StrDocref = pago.StrDocref,
                //        IntValor = pago.IntValor,
                //        StrObservaciones = pago.StrObservaciones

                //    })
                //};

                return Request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarPorDocumentoPagoPosNew")]
        public HttpResponseMessage ConsultarPorDocumentoPagoPosNew(DataSourceLoadOptions loadOptions, string codigo_transaccion, string codigo_documento, bool valida_permiso = true)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

                // Consultar pagos del documento
                var resultado = _documento.ConsultarPagosPos(loadOptions, codigo_transaccion, Int32.Parse(codigo_documento));

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ObtenerDocPendientes")]
        public HttpResponseMessage ObtenerDocPendientes(string caja_documento, bool valida_permiso = true)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                List<TblDetalleDocumentos> documentos = _documento.ConsultarDocPendientes(caja_documento);

                object resultado = new
                {
                    Datos = documentos.Select(doc => new
                    {
                        doc.IntTransaccion,
                        doc.IntDocumento

                    })
                };

                //Respuesta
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
        [Route("api/Documentos/ObtenerDocTempSinDetalle")]
        public HttpResponseMessage ObtenerDocTempSinDetalle(string caja_documento, string codigo_transaccion, int codigo_documento, bool valida_permiso = true)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                var resp = _documento.ConsultarDocTempSinDetalle(caja_documento, codigo_transaccion, codigo_documento);

                if (resp)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, true);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, false);
                }
                //Respuesta
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultarAnticiposTercero")]
        public HttpResponseMessage ConsultarCarteraTercero(string codigo_transaccion, string codigo_tercero)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DocumentosPago docPago = new Ctrl_DocumentosPago(auth);


                var datos = docPago.ConsultarResumenCarteraPago(auth, codigo_transaccion, codigo_tercero);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion Consulta

        #region Insertar
        /// <summary>
        /// Agrega pagos al documento
        /// </summary>
        /// <param name="DocumentoPago"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosPago/Insertar")]
        public HttpResponseMessage Insertar(TblDocumentosPago DocumentoPago)
        {

            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

                if (auth.App_Parametros != null)
                    DocumentoPago.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                else
                    DocumentoPago.IntEmpresa = 1;

                //Guardamos registro
                TblDocumentosPago documento = _documento.Insertar(DocumentoPago);

                //Recalcula Puntos al insertar detalle en pago
                _documento.CalcularPuntosFpago(DocumentoPago);

                //Ctrl_Documentos doc = new Ctrl_Documentos(auth);
                //TblDocumentos objeto_doc = doc.ConsultarPorCodigo(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento);

                //List<TblDocumentosPago> documentos_pago = _documento.ConsultarPagosPos(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento);

                //decimal Pagado = documentos_pago.Sum(x => x.IntValor);

                //decimal Cambio = (objeto_doc.IntTotal - Pagado) * -1;

                //if (Cambio > 0)
                //{
                //	objeto_doc.IntPago = Pagado;
                //	objeto_doc.IntCambio = Cambio;
                //	doc.Actualizar(objeto_doc);
                //}

                ////Generamos respuesta de la petición
                //var resultado = new
                //{
                //	documento.IntTransaccion,
                //	documento.IntDocumento,
                //	documento.IdSeguridad,
                //	documento.StrObservaciones,
                //	documento.IntForPago,
                //	documento.IntValor,
                //	documento.StrDocref,
                //	documento.StrBanco,
                //	Cambio,
                //	Pagado
                //};

                //Generamos respuesta de la petición
                var resultado = ConvertirDocumentoPago(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento, auth);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        /// <summary>
        /// Agrega pagos al documento
        /// </summary>
        /// <param name="DocumentoPago"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosPago/InsertarNew")]
        public HttpResponseMessage Insertar(FormDataCollection formData, string transaccion, string documento, bool valida_permiso = true)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);

                // Instanciar objeto del controlador
                Ctrl_DocumentosPago _pagos = new Ctrl_DocumentosPago(auth);

                // Obtener datos del pago desde el formulario
                var datos = formData.Get("values");

                if (String.IsNullOrEmpty(datos) || datos == "{}")
                {
                    return Request.CreateResponse(HttpStatusCode.OK);
                }

                // Instanciar objeto de TblDocumentosPago
                var newRegistro = new TblDocumentosPago();

                // AGREGAR DATOS AL PAGO
                // Agregar empresa
                if (auth.App_Parametros != null)
                    newRegistro.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                else
                    newRegistro.IntEmpresa = 1;
                // Agregar transacción
                newRegistro.IntTransaccion = transaccion;
                // Agregar documento
                newRegistro.IntDocumento = Int32.Parse(documento);
                // Agregar documento
                newRegistro.StrTransref = "0";

                // Actualizar pago con los nuevos datos
                JsonConvert.PopulateObject(datos, newRegistro);

                // Guardar registro
                _pagos.Insertar(newRegistro);

                //Recalcula Puntos al insertar detalle en pago
                _pagos.CalcularPuntosFpago(newRegistro);

                // Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PRIMARY KEY"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Ya existe un registro con la misma forma de pago y documento de referencia.");
                    }

                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Agrega pagos al documento
        /// </summary>
        /// <param name="DocumentoPago"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosPago/InsertarPagoPuntos")]
        public HttpResponseMessage InsertarPagoPuntos(TblDocumentosPago registro_pago, bool valida_permiso = false)
        {
            try
            {
                // Actualizar permiso de la aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);

                // Instanciar objeto del controlador
                Ctrl_DocumentosPago _pagos = new Ctrl_DocumentosPago(auth);

                // Instanciar objeto de TblDocumentosPago
                TblDocumentosPago docPago = new TblDocumentosPago();

                docPago = _pagos.InsertarPagoPuntos(registro_pago);

                var resultado = ConvertirDocumentoPago(registro_pago.IntTransaccion, registro_pago.IntDocumento, auth);

                // Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PRIMARY KEY"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Ya existe un registro con la misma forma de pago y documento de referencia.");
                    }

                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        /// <summary>
        /// Agrega múltiples pagos al documento
        /// </summary>
        /// <param name="lista_pagos"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosPago/InsertarPagosAnticipo")]
        public HttpResponseMessage InsertarPagosAnticipo(List<TblDocumentosPago> lista_pagos, bool valida_permiso = true)
        {
            try
            {
                // Actualizar permiso de la aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);

                // Instanciar el controlador de lógica
                Ctrl_DocumentosPago _pagos = new Ctrl_DocumentosPago(auth);

                // Acá le pasás la lista completa al método que se encarga de procesarla
                var pagos_anticipos = _pagos.InsertarPagosAnticipos(lista_pagos, auth);

                var resultado = ConvertirDocumentoPago(pagos_anticipos[0].IntTransaccion, pagos_anticipos[0].IntDocumento, auth);

                // Devolver el resultado de ese proceso
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion Insertar

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosPago/Actualizar")]
        public HttpResponseMessage Actualizar(TblDocumentosPago DocumentoPago)
        {

            try
            {
                // Actualizar permiso de la aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

                if (auth.App_Parametros != null)
                    DocumentoPago.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                else
                    DocumentoPago.IntEmpresa = 1;

                //Guardamos registro
                TblDocumentosPago documento = _documento.Actualizar(DocumentoPago);

                //Ctrl_Documentos doc = new Ctrl_Documentos(auth);
                //TblDocumentos objeto_doc = doc.ConsultarPorCodigo(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento);

                //decimal Pagado = _documento.ConsultarPagosPos(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento).Sum(x => x.IntValor);

                //decimal Cambio = (objeto_doc.IntTotal - Pagado) * -1;

                //if (Cambio > 0)
                //{
                //	objeto_doc.IntPago = Pagado;
                //	objeto_doc.IntCambio = Cambio;
                //	doc.Actualizar(objeto_doc);
                //}

                ////Generamos respuesta de la petición
                //var resultado = new
                //{
                //	documento.IntTransaccion,
                //	documento.IntDocumento,
                //	documento.IdSeguridad,
                //	documento.StrObservaciones,
                //	documento.IntForPago,
                //	documento.IntValor,
                //	documento.StrDocref,
                //	documento.StrBanco,
                //	Cambio,
                //	Pagado
                //};

                //Generamos respuesta de la petición
                var resultado = ConvertirDocumentoPago(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento, auth);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        /// <summary>
        /// Actualiza pagos
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosPago/ActualizarNew")]
        public HttpResponseMessage Actualizar(FormDataCollection formData)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                // Obtener ID de seguridad
                Guid key = Guid.Parse(formData.Get("key"));

                // Obtener datos del pago desde el formulario
                var datos = formData.Get("values");

                // Instanciar objeto del controlador
                //Ctrl_ProductosPresentacion _ctrl = new Ctrl_ProductosPresentacion(auth);
                Ctrl_DocumentosPago _registro = new Ctrl_DocumentosPago(auth);

                // Consultar registro
                var registro = _registro.ConsultarPorCodigo(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                _registro.Delete(registro);

                // Actualizar registro con los nuevos datos
                JsonConvert.PopulateObject(datos, registro);

                // Actualizar registro
                _registro.Insertar(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion Actualizar

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DocumentosPago/EliminarPagoPos")]
        public HttpResponseMessage EliminarPagoPos(Guid IdSeguridad)
        {

            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);
                TblDocumentosPago DocumentoPago = _documento.ConsultarPorCodigo(IdSeguridad);

                if (DocumentoPago == null)
                {
                    throw new ApplicationException("Este registro no se encuentra guardado");
                }
                //Eliminamos registro
                _documento.Eliminar(DocumentoPago);

                //Recalcula los puntos al eliminar un detalle del pago
                _documento.CalcularPuntosFpago(DocumentoPago, true);

                //Generamos respuesta de la petición
                var resultado = ConvertirDocumentoPago(DocumentoPago.IntTransaccion, DocumentoPago.IntDocumento, auth);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Elimina pagos del documento
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DocumentosPago/EliminarPagoPosNew")]
        public HttpResponseMessage EliminarPagoPos(FormDataCollection form)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                // Instanciar objeto del controlador
                Ctrl_DocumentosPago _pagoDocumento = new Ctrl_DocumentosPago(auth);

                // Obtener ID de seguridad
                var key = Guid.Parse(form.Get("key"));

                // Eliminar registro
                _pagoDocumento.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("conflict"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el registro, es posible que ya este asociado.");
                    }

                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion Eliminar

        #region Convertir
        public static object ConvertirDocumentoPago(string codigo_transaccion, int codigo_documento, ModeloAutenticacion auth)
        {

            Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

            List<TblDocumentosPago> documento = _documento.ConsultarPagosPos(codigo_transaccion, codigo_documento);

            if (documento == null)
                return string.Empty;

            Ctrl_Documentos doc = new Ctrl_Documentos(auth);
            TblDocumentos objeto_doc = doc.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

            decimal Pagado = documento.Sum(x => x.IntValor);

            decimal Cambio = (objeto_doc.IntTotal - Pagado) * -1;

            //if (Cambio >= 0)
            //{
            objeto_doc.IntPago = Pagado;
            objeto_doc.IntCambio = Cambio;
            doc.Actualizar(objeto_doc);
            //}

            //Generamos respuesta de la petición
            object resultado = new
            {
                Cambio,
                Pagado,
                pago = documento.Select(pago => new
                {
                    IdSeguridad = pago.IdSeguridad,
                    IdRegistro = pago.IdRegistro,
                    IntTransaccion = pago.IntTransaccion,
                    IntDocumento = pago.IntDocumento,
                    IntForPago = pago.IntForPago.ToString(),
                    StrBanco = pago.StrBanco.ToString(),
                    StrDocref = pago.StrDocref,
                    IntValor = pago.IntValor,
                    StrObservaciones = pago.StrObservaciones

                })
            };

            return resultado;
        }
        #endregion Convertir

        #region validar documento

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ValidarDocRef")]
        public HttpResponseMessage ValidarDocRef(string transaccion_ref, int documento_ref, string transaccion, int tipoDoc, bool reversaCartera, string tercero, bool valida_permiso = true)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);
                string resultado = _documento.ValidaDocRef(transaccion_ref, documento_ref, transaccion, tipoDoc, reversaCartera, tercero);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/AjusteDocumento")]
        public HttpResponseMessage AjusteDocumento(Guid doc_idSeguridad)
        {

            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

                _documento.AjusteDocumento(documento);

                documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

                var resultado = Convertir(documento, string.Empty, auth, true);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        #region Causaciones
        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ConsultaCausacionesGeneral")]
        public HttpResponseMessage ConsultaCausacionesGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                List<TblDocumentos> documentos = _documento.ConsultarCausacionesGeneral(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero);

                object resultado;
                //Resultado de validación con permisos
                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = documentos.Select(d => new
                    {
                        d.IdSeguridad,
                        IntTransaccion = string.Format("{0}-{1}", d.IntTransaccion, d.TblTransacciones.StrDescripcion),
                        StrTransaccion = d.IntTransaccion,
                        IntDocumento = string.Format("{0}{1}", (string.IsNullOrEmpty(d.TblTransacciones.StrPrefijo) ? "" : string.Format("{0} - ", d.TblTransacciones.StrPrefijo)), d.IntDocumento),
                        d.DatFecha,
                        d.DatVencimiento,
                        d.IntDocRef,
                        d.StrTercero,
                        Nombre_Tercero = (d.TblTerceros != null) ? d.TblTerceros.StrNombre : "",
                        IntValor = d.IntValor * d.TblTransacciones.IntOperacionDoc,
                        IntTotal = d.IntTotal * d.TblTransacciones.IntOperacionDoc,
                        IntValor1 = d.IntValor1 * d.TblTransacciones.IntOperacionDoc,
                        IntValor2 = d.IntValor2 * d.TblTransacciones.IntOperacionDoc,
                        IntValor3 = d.IntValor3 * d.TblTransacciones.IntOperacionDoc,
                        IntValor4 = d.IntValor4 * d.TblTransacciones.IntOperacionDoc,
                        IntSubtotal = d.IntSubtotal * d.TblTransacciones.IntOperacionDoc,
                        IntIva = d.IntIva * d.TblTransacciones.IntOperacionDoc,
                        IntRetIva = d.IntRetIva * d.TblTransacciones.IntOperacionDoc,
                        IntRetIca = d.IntRetIca * d.TblTransacciones.IntOperacionDoc,
                        IntRetFte = d.IntRetFte * d.TblTransacciones.IntOperacionDoc,
                        d.StrPlazo,
                        d.StrFormaDePagoDian,
                        d.IntPorDescuento,
                        IntDDescuento = d.IntDDescuento * d.TblTransacciones.IntOperacionDoc,
                        IntVrImpuesto1 = d.IntVrImpuesto1 * d.TblTransacciones.IntOperacionDoc,
                        IntNeto = d.IntNeto * d.TblTransacciones.IntOperacionDoc,
                        d.StrReferencia1,
                        tipo_documento = d.TblTransacciones.IntTipoDocumentoElectronico,
                        tipo_transaccion = d.TblTransacciones.IntCausacion,
                        documento = d.IntDocumento,
                        facturae = new
                        {
                            IntEstado = (d.TblFacturaE != null) ? d.TblFacturaE.IntEstado : 0,
                            descripcion_estado = (d.TblFacturaE != null) ? (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.TblFacturaE.IntEstado))) : string.Empty,
                            StrRutaXML = (d.TblFacturaE != null) ? d.TblFacturaE.StrRutaXML : string.Empty,
                            StrRutaPDF = (d.TblFacturaE != null) ? d.TblFacturaE.StrRutaPDF : string.Empty,
                            IntProcesoFinalizado = (d.TblFacturaE != null) ? d.TblFacturaE.IntProcesoFinalizado : 0,
                            IntAceptacionAdquiriente = (d.TblFacturaE != null) ? d.TblFacturaE.IntAceptacionAdquiriente : 0,
                            StrMotivoRechazo = (d.TblFacturaE != null) ? d.TblFacturaE.StrMotivoRechazo : string.Empty,
                            StrUrlAuditoria = (d.TblFacturaE != null) ? d.TblFacturaE.StrUrlAuditoria : string.Empty,
                        }

                    })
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
        [Route("api/DocumentosCausacion/ConsultarPorDocumentoCausacion")]
        public HttpResponseMessage ConsultarPorDocumentoCausacion(Guid id_seguridad)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(id_seguridad);

                if (documento == null)
                    throw new ApplicationException("Documento no encontrado");

                //Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
                //**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
                //Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;



                var resultado = ConvertirCausacion(documento, string.Empty, auth, habilitar_documento);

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
        [Route("api/DocumentosCausacion/ConsultarPorDocumentoCausacion")]
        public HttpResponseMessage ConsultarPorDocumentoCausacion(string codigo_transaccion, int codigo_documento)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(codigo_transaccion, codigo_documento);


                if (documento == null)
                    throw new ApplicationException("Documento no encontrado");

                //Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
                //**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
                //Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

                var resultado = ConvertirCausacion(documento, string.Empty, auth, habilitar_documento);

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
        [Route("api/DocumentosCausacion/InsertarCausacion")]
        public HttpResponseMessage InsertarCausacion(TblDocumentos TblDocumentos)
        {

            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                //Guardamos registro
                TblDocumentos documento = _documento.InsertarCausacion(TblDocumentos);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
                //HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

                //guarda el mensaje de excepcion si genera la contabilidad
                string msg_excep = string.Empty;

                //Proceso de Contabilizacion en Linea
                if (empresa.IntInterfazLinea == 1)
                {
                    try
                    {
                        HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                        ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                        obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                        FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(documento.IntDocumento, documento.IntTransaccion, auth, ref msg_excep, ref obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        msg_excep = e.Message;
                    }
                }

                var resultado = ConvertirCausacion(documento, msg_excep, auth, true);

                //Respuesta correcta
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
        [Route("api/DocumentosCausacion/ActualizarCausacion")]
        public HttpResponseMessage ActualizarCausacion(TblDocumentos TblDocumentos)
        {

            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                //Guardamos registro
                TblDocumentos documento = _documento.ActualizarCausacion(TblDocumentos);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
                //HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

                //guarda el mensaje de excepcion si genera la contabilidad
                string msg_excep = string.Empty;

                //Proceso de Contabilizacion en Linea
                if (empresa.IntInterfazLinea == 1)
                {
                    try
                    {
                        HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                        ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                        obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                        FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(documento.IntDocumento, documento.IntTransaccion, auth, ref msg_excep, ref obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        msg_excep = e.Message;
                    }
                }
                //HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
                //TblTransacciones transaccion = _transaccion.Consultar(TblDocumentos.IntTransaccion);
                ////Valida si genera documento Auxiliar
                //if (transaccion.IntGenDocumento == 1)
                //{
                //	//Proceso Inventario
                //	Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(auth);
                //	try
                //	{
                //		bool IntVrUnitarioProduccion = (transaccion.IntVrUnitarioProduccion == 1) ? true : false;
                //		proceso_admin.CrearDocumentoAuxiliar(TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento, documento.IntAnoCartera, documento.IntPeriodoCartera, IntVrUnitarioProduccion);
                //	}
                //	catch (Exception e)
                //	{
                //		msg_excep = string.Format("{0} No se pudo generar el documento Auxiliar. Detalle: {1}", msg_excep, e.Message);
                //	}
                //	try
                //	{
                //		TblDocumentos documento_aux = _documento.ConsultarPorCodigo(transaccion.IntTransaccionGenDocumento, TblDocumentos.IntDocumento);
                //		if (documento_aux != null)
                //		{
                //			//Proceso Inventario
                //			Task envio = proceso_admin.ProcesosInventario("1", documento_aux);
                //		}
                //	}
                //	catch (Exception e)
                //	{
                //		msg_excep = string.Format("{0} No se pudo procesar el invetario para el documento Auxiliar. Detalle: {1}", msg_excep, e.Message);
                //	}
                //}
                //try
                //{
                //	if (transaccion.IntTipoDocumentoElectronico != 0)
                //	{
                //		Ctrl_DocumentosElectronicos _facturae = new Ctrl_DocumentosElectronicos(auth);
                //		TblFacturaE doc_facturae = _facturae.Insertar(documento);
                //	}
                //}
                //catch (Exception)
                //{
                //}

                var resultado = ConvertirCausacion(documento, msg_excep, auth, true);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        /// <summary>
        /// Convertir la respuesta de una causacion
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="msg_excep"></param>
        /// <param name="auth"></param>
        /// <param name="habilitar_documento"></param>
        /// <returns></returns>
        private static object ConvertirCausacion(TblDocumentos documento, string msg_excep, ModeloAutenticacion auth, bool habilitar_documento)
        {

            if (documento == null)
            {
                throw new ApplicationException("No se encontro documento");
            }

            HGICtrlGeneral.Configuracion.Ctrl_Transacciones _tran = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
            TblTransacciones transaccion = _tran.Consultar(documento.IntTransaccion);


            object resultado = new
            {
                habilitar_documento = habilitar_documento,
                mensaje_contable = msg_excep,
                documento.IntTransaccion,
                documento.IntDocumento,
                documento.StrTercero,
                documento.StrClase,
                documento.DatFecha,
                documento.IntTranAux,
                documento.IntDocRef,
                documento.DatVencimiento,
                documento.StrPlazo,
                documento.StrFormaDePagoDian,
                documento.IntPorDescuento,
                documento.IntValor,
                documento.IntSubtotal,
                documento.IntDDescuento,
                documento.IntIva,
                documento.IntVrImpuesto1,
                documento.IntTotal,
                documento.IntRetFte,
                documento.IntRetIva,
                documento.IntRetCree,
                documento.IntRetIca,
                documento.IntNeto,
                documento.IdSeguridad,
                documento.StrMoneda,
                documento.IntConceptoNotasDian,
                documento.StrConceptoDocAdicional,
                documento.StrObservaciones,
                documento.intPorIntereses,
                documento.IntIntereses,
                documento.DatFecha1,
                documento.DatFecha2,
                documento.DatFecha3,
                documento.DatFecha4,
                documento.StrReferencia1,
                documento.IntBodega,
                documento.IntBodegaDes,
                documento.IntPedido,
                documento.IntCartera,
                documento.StrSucursal,
                documento.StrCCosto,
                documento.StrSubCCosto,
                documento.IntTotalesManual,
                documento.StrDVendedor,
                documento.IntOtrosCobros,
                documento.IntPuntos,
                detalles = documento.TblDetalleDocumentosGastos.Select(det => new
                {
                    det.IntTransaccion,
                    det.IntDocumento,
                    det.IntRegistro,
                    det.IntBase,
                    det.IntBase2,
                    det.IntEmpresa,
                    det.IntNaturaleza,
                    det.IntTIva,
                    det.IntTRet,
                    det.IntTRIva,
                    det.IntValor,
                    det.IntVrRIva,
                    det.IntVrIva,
                    det.IntVrRet,
                    det.StrActivo,
                    det.StrCcosto,
                    det.IdSeguridad,
                    det.StrCuentaNIIF,
                    det.StrCuentaPCGA,
                    det.StrDetalle,
                    det.StrReferencia,
                    det.StrSubCcosto,
                    det.StrSucursal,
                    det.StrTercero,
                    det.StrTercero2
                }).OrderBy(d => d.IntRegistro),
                Permiso = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    auth.App_Opcion_Usuario.Gestion,
                }
            };

            return resultado;
        }

        #endregion

        #region WMS
        //WMS Alistamiento Pedidos
        [JwtAuthentication]
        [HttpPost]
        [Route("api/WMS/ObtenerPedidosPendientes")]
        public HttpResponseMessage ObtenerPedidosPendientes(ObjFiltrosPedidosHappgi filtros)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(23, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                ObjFiltrosPedidos obj = new ObjFiltrosPedidos();

                obj.transaccion = filtros.transaccion;
                obj.bodega = filtros.bodega;
                obj.parametrodoc1 = filtros.parametrodoc1;
                obj.tercero = filtros.tercero;
                obj.proceso = filtros.proceso;

                DataTable datos = proceso_admin.ObtenerPedidos(obj, ref obj_variables_globales);

                List<string> documentos = new List<string>();

                foreach (DataRow registro in datos.Rows)
                {
                    try
                    {
                        documentos.Add(registro["Enviar"].ToString());
                    }
                    catch (Exception ex)
                    { }
                }

                ////Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, datos);
                //return Request.CreateResponse(HttpStatusCode.OK, "");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }


        //WMS Alistamiento Picking
        [JwtAuthentication]
        [HttpPost]
        [Route("api/WMS/ObtenerPedidosPendientesParaDescargar")]
        public HttpResponseMessage ObtenerPedidosPendientesParaDescargar(ObjFiltrosPedidosHappgi filtros)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Documentos _ctrl = new Ctrl_Documentos(auth);

                ObjFiltrosPedidos obj = new ObjFiltrosPedidos();

                obj.transaccion = filtros.transaccion;
                obj.bodega = filtros.bodega;
                obj.parametrodoc1 = filtros.parametrodoc1;
                obj.tercero = filtros.tercero;
                obj.proceso = filtros.proceso;


                DataTable dt = _ctrl.ObtenerPedidosPendientesParaDescargar(filtros);

                ////Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, dt);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        //Consulta de productos agrupados de todos los pedidos consultados
        [JwtAuthentication]
        [HttpPost]
        [Route("api/WMS/ConsultarProductosAgrupados")]
        public HttpResponseMessage ConsultarProductosAgrupados([FromBody] List<Lista_Documentos> documentos)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                string where = string.Empty;

                foreach (var item in documentos)
                {
                    if (string.IsNullOrEmpty(where))
                    {
                        where = string.Format(" (IntTransaccion='{0}' and IntDocumento='{1}') ", item.Transaccion, item.Documento);
                    }
                    else
                    {
                        where += string.Format(" or (IntTransaccion='{0}' and IntDocumento='{1}') ", item.Transaccion, item.Documento);
                    }
                }

                string sql = string.Format("select StrProducto,IntBodega,sum(IntCantidad) cantidad  from TblDetalleDocumentos where {0} group by StrProducto,IntBodega", where);


                string connectionString = string.Format("Data Source={0};Initial Catalog={1};Integrated Security=False;User ID={2};Password={3};MultipleActiveResultSets=True;Connect Timeout=30;App='HgiAdmin-{4}';", auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, auth.App_Usuario); // Ajusta esto según tu configuración

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(auth);

                List<ProductoAgrupado> resultado = new List<ProductoAgrupado>();
                ProductoAgrupado result = new ProductoAgrupado();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result = new ProductoAgrupado();
                                result.Producto = reader["StrProducto"].ToString();
                                result.Bodega = reader["IntBodega"].ToString();
                                result.Cantidad = Convert.ToDecimal(reader["cantidad"].ToString());
                                result.Saldo = ctrl_inventarios.ConsultarXProducto(result.Producto, result.Bodega, "*", "*", "*");
                                resultado.Add(result);
                            }
                        }
                    }
                }


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        //Actualizar las rutas de las listas de documentos seleccionados
        [JwtAuthentication]
        [HttpPut]
        [Route("api/WMS/ActualizarRutaDocumento")]
        public HttpResponseMessage ActualizarRutaDocumento(List<TblDocumentos> TblDocumentos)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                foreach (var item in TblDocumentos)
                {
                    TblDocumentos doc = _documento.ConsultarPorCodigo(item.IntTransaccion, item.IntDocumento);
                    if (!string.IsNullOrEmpty(item.StrParametroDoc))
                    {
                        doc.StrParametroDoc = item.StrParametroDoc;
                    }
                    if (!string.IsNullOrEmpty(item.StrTransportador))
                    {
                        doc.StrTransportador = item.StrTransportador;
                    }

                    //Guardamos registro
                    TblDocumentos documento = _documento.Edit(doc);
                }

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        public class ProductoAgrupado
        {
            public string Producto { get; set; }
            public string Bodega { get; set; }
            public decimal Cantidad { get; set; }
            public decimal Saldo { get; set; }
        }

        public class Lista_Documentos
        {
            public string Transaccion { get; set; }
            public string Documento { get; set; }
        }




        [JwtAuthentication]
        [HttpPost]
        [Route("api/WMS/AprobarPedidos")]
        public HttpResponseMessage AprobarPedidos([FromBody] List<Documentos_Aprobar> Documentos)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                foreach (var item in Documentos)
                {
                    TblDocumentos doc = _documento.ConsultarPorCodigo(item.IntTransaccion, item.IntDocumento);
                    doc.IntGestion = 2;
                    _documento.Edit(doc);
                }

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/WMS/DescargarPedidos")]
        public HttpResponseMessage DescargarPedidos([FromBody] List<Documentos_Descargar_Pedido> Documentos)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);
                HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin _controlador = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                List<Respuesta_Descarga_Pedidos> respuesta = new List<Respuesta_Descarga_Pedidos>();

                Ctrl_Transacciones _transc = new Ctrl_Transacciones(auth);
                TblTransacciones transaccion = _transc.Consultar(Documentos.First().IntTransaccion_Descargar);
                TblDocumentos tdocumento = new TblDocumentos();
                foreach (var item in Documentos)
                {
                    //************************************************************************************************************************
                    //Se deben validar estas variables
                    short transaccion_tipo_pedido = 1;
                    string mensaje = string.Empty;
                    string doc = "0";
                    //Cargamos el pedido usando las librerias del ERP

                    bool doc_electtronico = (transaccion.IntTipoDocumentoElectronico > 0) ? true : false;
                    try
                    {
                        item.IntBodega_Descargar = (string.IsNullOrEmpty(item.IntBodega_Descargar)) ? "0" : item.IntBodega_Descargar;

                        doc = _controlador.CargarPedido_Encabezado(item.IntTransaccion_Pedido, item.IntDocumento_Pedido, "13", transaccion_tipo_pedido, item.IntTransaccion_Descargar, ref doc, item.Tercero_Descargar, doc_electtronico, item.IntBodega_Descargar, ref mensaje);

                        //Consultamos el documento                    
                        tdocumento = _documento.ConsultarPorCodigo(item.IntTransaccion_Descargar, Convert.ToInt32(doc));

                        //Proceso que hace ERP
                        _documento.RecalcularValores(tdocumento);

                        //Se consultar luego de hacer proceso de recalculo del ERP
                        tdocumento = _documento.ConsultarPorCodigo(item.IntTransaccion_Descargar, Convert.ToInt32(doc));

                        //guarda el mensaje de excepcion si genera la contabilidad
                        string msg_excep = string.Empty;

                        //Proceso de Contabilizacion en Linea
                        if (empresa.IntInterfazLinea == 1)
                        {
                            try
                            {
                                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                                FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(tdocumento.IntDocumento, tdocumento.IntTransaccion, auth, ref msg_excep, ref obj_variables_globales);
                            }
                            catch (Exception e)
                            {
                                mensaje = mensaje + " | " + e.Message;
                            }
                        }


                    }
                    catch (Exception e)
                    {
                        mensaje = mensaje + " | " + e.Message;
                    }
                    Respuesta_Descarga_Pedidos resp = new Respuesta_Descarga_Pedidos();
                    resp.doc = tdocumento;
                    resp.mensaje = mensaje;
                    respuesta.Add(resp);

                    //************************************************************************************************************************
                }

                var result = respuesta.Select(d => new
                {
                    d.mensaje,
                    d.doc.IntDocumento
                });

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        public class Respuesta_Descarga_Pedidos
        {
            public TblDocumentos doc { get; set; }
            public string mensaje { get; set; }
        }

        public class Documentos_Aprobar
        {
            public string IntTransaccion { get; set; }
            public int IntDocumento { get; set; }

        }

        public class Documentos_Descargar_Pedido
        {
            public string IntTransaccion_Pedido { get; set; }
            public int IntDocumento_Pedido { get; set; }
            public string IntTransaccion_Descargar { get; set; }
            public string IntBodega_Descargar { get; set; }
            public string Tercero_Descargar { get; set; }
        }
        #endregion

        #region Puntos

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Documentos/ObtenerPuntosAcum")]
        public HttpResponseMessage ObtenerPuntosAcum(string tercero, bool valida_permiso = true)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                List<TblDocumentos> documentos = _documento.ConsultarPuntosAcum(tercero);

                object resultado = new
                {
                    Datos = documentos.Select(doc => new
                    {
                        doc.IntTransaccion,
                        doc.IntDocumento,
                        doc.DatFecha,
                        doc.IntPuntos,
                        doc.IdSeguridad
                    })
                };
                //Respuesta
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
        [Route("api/Documentos/ObtenerPuntosRedim")]
        public HttpResponseMessage ObtenerPuntosRedim(string tercero, bool valida_permiso = true)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(auth);

                object documentos = _documento.ConsultarPuntosRedim(tercero);

                object resultado = documentos;
                //Respuesta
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
        [Route("api/Documentos/ObtenerPuntosDoc")]
        public HttpResponseMessage ObtenerPuntosDoc(string transaccion, int documento, bool valida_permiso = true)
        {
            try
            {
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                decimal resultado = _documento.ConsultarPuntosDoc(transaccion, documento);

                //Respuesta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        #region Servicios Web 
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Documentos/Crear")]
        public HttpResponseMessage Crear(List<Documento> listado_documentos)
        {
            try
            {
                if (listado_documentos == null)
                    throw new ArgumentException("La petición se encuentra vacía.");
                if (listado_documentos.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<Documento> lista_registros = ctrl_Documentos.Agregar(listado_documentos);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Documentos/CrearDetalle")]
        public HttpResponseMessage CrearDetalle(List<DocumentoDetalle> documentos_detalle)
        {
            try
            {
                if (documentos_detalle == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_detalle.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_DocumentosDetalle ctrl_DocumentoDetalle = new Ctrl_DocumentosDetalle(auth);
                List<DocumentoDetalle> documentos_detalle_procesados = ctrl_DocumentoDetalle.Agregar(documentos_detalle);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_detalle_procesados);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosDetallePago/Crear")]
        public HttpResponseMessage Crear(List<DocumentoDetallePago> forma_pago)
        {
            try
            {
                if (forma_pago == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (forma_pago.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                // agrega los documentos
                Ctrl_DocumentoDetallePago ctrl_DocumentoDetallePago = new Ctrl_DocumentoDetallePago(auth);
                List<DocumentoDetallePago> documentos_procesados = ctrl_DocumentoDetallePago.Agregar(forma_pago);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/DocumentosDetallePago/Actualizar")]
        public HttpResponseMessage Actualizar(List<DocumentoDetallePago> forma_pago)
        {
            try
            {
                if (forma_pago == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (forma_pago.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_DocumentoDetallePago ctrl_DocumentoDetallePago = new Ctrl_DocumentoDetallePago(auth);
                List<DocumentoDetallePago> documentos_procesados = ctrl_DocumentoDetallePago.Actualizar(forma_pago);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        //[JwtAuthentication]
        //[HttpPut]
        //[Route("Api/Documentos/Actualizar")]
        //public HttpResponseMessage Actualizar(List<Documento> documentos)
        //{
        //    try
        //    {
        //        if (documentos == null)
        //            throw new ArgumentException(string.Format("La petición se encuentra vacía."));
        //        if (documentos.Count() == 0)
        //            throw new ArgumentException(string.Format("La petición se encuentra vacía."));

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

        //        Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
        //        List<Documento> documentos_procesados = ctrl_Documentos.Actualizar(documentos);

        //        return Request.CreateResponse(HttpStatusCode.OK, documentos_procesados);
        //    }
        //    catch (Exception excepcion)
        //    {
        //        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
        //    }
        //}

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Documentos/ActualizarDetalle")]
        public HttpResponseMessage ActualizarDetalle(List<DocumentoDetalle> documentos_detalle)
        {
            try
            {
                var datos = JsonConvert.SerializeObject(documentos_detalle);

                if (documentos_detalle == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_detalle.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                // actualiza el Detalle del documento
                Ctrl_DocumentosDetalle ctrl_DocumentoDetalle = new Ctrl_DocumentosDetalle(auth);
                List<DocumentoDetalle> documentos_detalle_procesados = ctrl_DocumentoDetalle.ActualizarDetalle(documentos_detalle);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_detalle_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Documentos/ActualizarIdPago")]
        public HttpResponseMessage ActualizarIdPago(List<Documento> documentos)
        {
            try
            {
                if (documentos == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<Documento> documentos_procesados = ctrl_Documentos.ActualizarIdPago(documentos);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("Api/Documentos/EliminarDetallePorId")]
        public HttpResponseMessage EliminarDetallePorId(int id)
        {
            try
            {
                if (id < 0)
                    throw new ArgumentException(string.Format("La Empresa es obligatoria."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Eliminar, User);

                Ctrl_DocumentosDetalle ctrl_DocumentoDetalle = new Ctrl_DocumentosDetalle(auth);
                bool documentos_detalle_procesados = ctrl_DocumentoDetalle.EliminarPorId(id);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_detalle_procesados);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.eliminacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpDelete]
        [Route("Api/DocumentosDetallePago/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_transaccion, int numero_documento, int forma_pago, string documento_referencia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (numero_documento < 0)
                    throw new Exception("El Número de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Eliminar, User);

                Ctrl_DocumentosPago ctrl_DocumentosPago = new Ctrl_DocumentosPago(auth);
                List<TblDocumentosPago> documentos_procesados = ctrl_DocumentosPago.Eliminar(codigo_transaccion, numero_documento, forma_pago, documento_referencia);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.eliminacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Documentos/Sincronizar")]
        public HttpResponseMessage Sincronizar(List<TblDocumentos> lista_documentos)
        {
            try
            {
                if (lista_documentos == null)
                    throw new ArgumentException("La petición es obligatoria.");
                if (lista_documentos.Count() == 0)
                    throw new ArgumentException("La petición es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<TblDocumentos> documentos_sincronizados = ctrl_Documentos.Sincronizar(lista_documentos);

                object response = documentos_sincronizados.Select(item => new
                {
                    item.IntEmpresa,
                    item.IntTransaccion,
                    item.IntDocumento,
                    item.IntAno,
                    item.IntPeriodo,
                    item.IntSincronizado,
                    item.StrMsjSincronizado
                });

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_transaccion, string numero_documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("La Código Transacción es obligatoria.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Numero Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código Local es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<TblDocumentos> documentos = ctrl_Documentos.Obtener(codigo_transaccion, numero_documento, codigo_tercero, codigo_vendedor, codigo_local, fecha_inicial, fecha_final);

                List<Documento> Datos = (from documento in documentos select ctrl_Documentos.ConvertirWS(documento)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, Datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerPorIdPago")]
        public HttpResponseMessage ObtenerPorIdPago(string id_pago)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id_pago))
                    throw new Exception("Id de Pago de búsqueda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<TblDocumentos> documentos = ctrl_Documentos.ObtenerPorIdPago(id_pago);

                var Datos = (from documento in documentos select ctrl_Documentos.ConvertirWS(documento)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, Datos);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerDetalleReporte")]
        public HttpResponseMessage ObtenerDetalleReporte(string codigo_transaccion, string documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final, string codigo_producto, string tipo_documento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (string.IsNullOrWhiteSpace(documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_documento))
                    throw new Exception("El Tipo de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<DocumentoDetalleReporte> informe = ctrl_Documentos.ConsultarListaReporte(auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_transaccion, documento, codigo_tercero, codigo_vendedor, codigo_local, fecha_inicial, fecha_final, codigo_producto, tipo_documento);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerPedidoPendienteReporte")]
        public HttpResponseMessage ObtenerPedidoPendienteReporte(string codigo_transaccion, string documento, string codigo_tercero, string codigo_vendedor, DateTime fecha_inicial)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (string.IsNullOrWhiteSpace(documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<PedidoPendienteReporte> informe = ctrl_Documentos.ObtenerPedidosPendientesReporte(auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_transaccion, documento, codigo_tercero, codigo_vendedor, fecha_inicial);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerDetalles")]
        public HttpResponseMessage ObtenerDetalles(string codigo_transaccion, string documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final, string codigo_producto, string tipo_documento, string ruta_WS = "", string nit = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (string.IsNullOrWhiteSpace(documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_documento))
                    throw new Exception("El Tipo de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<DocumentoDetalleReporte> informe = ctrl_Documentos.ObtenerDetalles(auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_transaccion, documento, codigo_tercero, codigo_vendedor, codigo_local, fecha_inicial, fecha_final, codigo_producto, tipo_documento, ruta_WS, nit);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerDocumentos")]
        public HttpResponseMessage ObtenerDocumentos(string tercero, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<Documento> retorno = ctrl_Documentos.ObtenerDocumentos(tercero, fecha_inicial, fecha_final);

                return Request.CreateResponse(HttpStatusCode.OK, retorno);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        //[JwtAuthentication]
        //[HttpGet]
        //[Route("Api/Documentos/ObtenerPorPermisos")]
        //public HttpResponseMessage ObtenerPorPermisos(string tercero, DateTime fecha_inicial, DateTime fecha_final)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(tercero))
        //            throw new Exception("El Código del Tercero es obligatorio.");
        //        if (fecha_inicial == null)
        //            throw new Exception("La Fecha Inicial es obligatoria.");
        //        if (fecha_final == null)
        //            throw new Exception("La Fecha Final es obligatoria.");
        //        if (fecha_final < fecha_inicial)
        //            throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

        //        Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
        //        List<Documento> retorno = ctrl_Documentos.ObtenerPorPermisos(tercero, fecha_inicial, fecha_final);

        //        return Request.CreateResponse(HttpStatusCode.OK, retorno);
        //    }
        //    catch (Exception excepcion)
        //    {
        //        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
        //    }
        //}

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerVentasVendedor")]
        public HttpResponseMessage ObtenerVentasVendedor(string codigo_vendedor, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<ResumenVentasVendedor> resumen_ventas = ctrl_Documentos.ObtenerVentasVendedor(codigo_vendedor, fecha_inicial, fecha_final);

                return Request.CreateResponse(HttpStatusCode.OK, resumen_ventas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerDocumentosPedido")]
        public HttpResponseMessage ObtenerDocumentosPedido(string codigo_transaccion, string numero_documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<TblDocumentos> documentos = ctrl_Documentos.ObtenerDocumentosPedido(codigo_transaccion, numero_documento, codigo_tercero, codigo_vendedor, codigo_local, fecha_inicial, fecha_final);

                var Datos = (from documento in documentos select ctrl_Documentos.ConvertirWS(documento)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, Datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerCuotasDocumento")]
        public HttpResponseMessage ObtenerCuotasDocumento(string codigo_transaccion, int numero_documento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (numero_documento <= 0)
                    throw new Exception("El Número de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DocumentosCuotas ctrl_DocumentosCuotas = new Ctrl_DocumentosCuotas(auth);
                List<TblDocumentosCuotas> cuotas = ctrl_DocumentosCuotas.ObtenerCuotas(auth.App_Parametros.UsuarioCodigoEmpresa, codigo_transaccion, numero_documento);

                Cuotas new_cuotas = new Cuotas();
                var Datos = (from cuota in cuotas select new_cuotas.Convertir(cuota)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, Datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerDocumentosPendientePago")]
        public HttpResponseMessage ObtenerDocumentosPendientePago(string tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<Documento> documentos_pendientes = ctrl_Documentos.ObtenerDocumentosPendientePago(tercero);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_pendientes);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/ObtenerDocumento")]
        public HttpResponseMessage ObtenerDocumento(string codigo_transaccion, int numero_documento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (numero_documento <= 0)
                    throw new Exception("El Número de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                TblDocumentos datos_documento = ctrl_Documentos.ObtenerDocumentos(auth.App_Parametros.UsuarioCodigoEmpresa, codigo_transaccion, numero_documento).FirstOrDefault();

                Documento retorno = (datos_documento != null) ? ctrl_Documentos.ConvertirWS(datos_documento) : null;

                return Request.CreateResponse(HttpStatusCode.OK, retorno);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Documentos/EnviarMailDocumento")]
        public HttpResponseMessage EnviarMailDocumento(string codigo_transaccion, int numero_documento, string correo_destino)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (numero_documento <= 0)
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(correo_destino))
                    throw new Exception("El Correo de Destino es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                string respuesta = ctrl_Documentos.EnviarMailDocumento(codigo_transaccion, numero_documento, correo_destino);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentosDetallePago/Obtener")]
        public HttpResponseMessage Obtener(string codigo_transaccion, string numero_documento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DocumentoDetallePago ctrl_DocumentoDetallePago = new Ctrl_DocumentoDetallePago(auth);
                List<DocumentoDetallePago> documentos = ctrl_DocumentoDetallePago.ObtenerDocumentos(codigo_transaccion, numero_documento);

                return Request.CreateResponse(HttpStatusCode.OK, documentos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

    }
}