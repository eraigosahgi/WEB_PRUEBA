using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.SeguimientoGPS
{
    public class Ctrl_SeguimientoGps : BaseObject<TblSeguimientoGps>
    {
        #region Constructores 

        public Ctrl_SeguimientoGps(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Se crea la lista seguimientos gps
        /// </summary>
        /// <param name="seguimientos">seguimientos</param>
        /// <returns>Lista seguimientos gps</returns>
        public List<SeguimientoGps> Crear(List<SeguimientoGps> seguimientos)
        {
            try
            {
                foreach (var item in seguimientos)
                {
                    try
                    {
                        TblSeguimientoGps tmp_seguimiento = Crear(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return seguimientos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Se valid y crea el objeto en la base de datos 
        /// </summary>
        /// <param name="seguimiento"></param>
        /// <returns>TblSeguimientoGp</returns>
        public TblSeguimientoGps Crear(SeguimientoGps seguimiento)
        {
            try
            {
                SeguimientoGps clase_gps = new SeguimientoGps();

                //Valida que el objeto no contenga error
                if (seguimiento.Error != null)
                    return Convertir(seguimiento);

                //Valida los datos del seguimiento
                seguimiento = Validar(seguimiento);

                //Convertir el objeto a base de datos
                TblSeguimientoGps seg = Convertir(seguimiento);

                //Inserta el seguimiento en la base de datos
                this.Add(seg);

                return seg;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina el seguimiento
        /// </summary>
        /// <param name="numero_seguimiento">numero_seguimiento</param>
        /// <param name="usuario">usuario</param>
        /// <param name="transaccion">transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>lista_seguimiento</returns>
        public List<SeguimientoGps> Eliminar(string numero_seguimiento, string usuario, string transaccion, string numero_documento, string nit_tercero, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                int id_seguimiento = 0;
                int.TryParse(numero_seguimiento, out id_seguimiento);

                int id_documento = 0;
                int.TryParse(numero_documento, out id_documento);

                if (!string.IsNullOrWhiteSpace(numero_documento) && !numero_documento.Equals("0"))
                {
                    if (transaccion.Equals("*") || transaccion.Equals("0") || string.IsNullOrWhiteSpace(transaccion))
                        throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Transaccion", transaccion));
                }

                List<SeguimientoGps> lista_seguimiento = new List<SeguimientoGps>();

                var _seguimiento = (from seguimiento in context.TblSeguimientoGps
                                    join documento in context.TblDocumentos on seguimiento.IntDocumento equals documento.IntDocumento
                                    where (seguimiento.StrUsuario.Equals(usuario) || usuario.Equals("*"))
                                       && (seguimiento.IntTransaccion.Equals(transaccion) || transaccion.Equals("*"))
                                       && (seguimiento.IntDocumento == id_documento || numero_documento.Equals("*"))
                                       && (documento.StrTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                       && (seguimiento.DatFechaHora >= fecha_inicio && seguimiento.DatFechaHora <= fecha_fin)
                                       && (seguimiento.IntIdentificador == id_seguimiento || numero_seguimiento.Equals("*"))
                                    select seguimiento).ToList().Distinct();

                if (_seguimiento.Any())
                {
                    foreach (var item in _seguimiento)
                    {
                        SeguimientoGps obj = new SeguimientoGps();
                        obj = Convertir(item);
                        try
                        {
                            context.TblSeguimientoGps.Remove(item);
                            context.SaveChanges();         
                        }
                            catch (Exception excepcion)
                        {
                            Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                            obj.Error = error;
                            throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                        }
                        finally
                        {
                            lista_seguimiento.Add(obj);
                        }
                    }
                }

                return lista_seguimiento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de tablas TblSeguimientoGps con los datos
        /// para ConsultarListaGps y poder hacer las consultas y validación de los controladores 
        /// que no se pueden hacer en los objetos de SeguimientoGpsConsulta
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="transaccion">transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <param name="accion">accion</param>
        /// <returns>Lista de tipo TblSeguimientoGps</returns>
        public List<TblSeguimientoGps> ConsultarLista(string usuario, string transaccion, string numero_documento, string nit_tercero, DateTime fecha_inicio, DateTime fecha_fin, string accion)
        {
            try
            {
                char separador = ',';
                List<string> usuarios = Cl_Coleccion.ConvertirLista(usuario, separador);

                short accion_gps = -1;
                short.TryParse(accion, out accion_gps);

                int new_documento = -1;
                int.TryParse(numero_documento, out new_documento);

                List<TblSeguimientoGps> datos = (from item in context.TblSeguimientoGps
                                                 join documento in context.TblDocumentos
                                                     on item.IntDocumento equals documento.IntDocumento

                                                 where (usuarios.Contains(item.StrUsuario) || usuario.Equals("*"))
                                                    && (item.IntTransaccion.Equals(transaccion) || transaccion.Equals("*"))
                                                    && (item.IntDocumento == new_documento || numero_documento.Equals("*"))
                                                    && (documento.StrTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                                    && (item.IntAccion == accion_gps || accion.Equals("*"))
                                                    && (item.DatFechaHora >= fecha_inicio && item.DatFechaHora <= fecha_fin)
                                                 select item)
                                                .GroupBy(x => x.IntIdentificador)
                                                .Select(g => g.FirstOrDefault())
                                                .OrderBy(x => x.DatFechaHora)
                                                .ToList();

                return datos;
            }
            catch (Exception exec)
            {
                throw new ApplicationException(exec.Message);
            }
        }

        #endregion

        #region Convertir HGI Servicios web 

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd">objeto_bd</param>
        /// <returns>SeguimientoGps</returns>
        public SeguimientoGps ConvertirWS(TblSeguimientoGps objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblSeguimientoGps"));

                SeguimientoGps retorno = new SeguimientoGps();
                retorno.Identificador = objeto_bd.IntIdentificador;
                retorno.Id = objeto_bd.IntIdMovil;
                retorno.Fecha = objeto_bd.DatFechaHora;
                retorno.Accion = objeto_bd.IntAccion;
                retorno.Usuario = objeto_bd.StrUsuario;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Latitud = objeto_bd.StrLatitud;
                retorno.Longitud = objeto_bd.StrLongitud;
                retorno.Precision = objeto_bd.StrPrecision;
                retorno.Altura = objeto_bd.StrAltura;
                retorno.Velocidad = objeto_bd.StrVelocidad;
                retorno.Curso = objeto_bd.StrCurso;
                retorno.Observaciones = objeto_bd.StrObservaciones;
                retorno.DeviceId = objeto_bd.StrDeviceId;
                retorno.Imei = objeto_bd.StrImei;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblSeguimientoGps">objeto de base de datos</param>
        /// <returns type="SeguimientoGps">objeto de servicios</returns>
        public SeguimientoGpsConsulta Convertir(TblSeguimientoGps objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblSeguimientoGps"));

                SeguimientoGpsConsulta retorno = new SeguimientoGpsConsulta();
                retorno.Identificador = objeto_bd.IntIdentificador;
                retorno.Id = objeto_bd.IntIdMovil;
                retorno.Fecha = objeto_bd.DatFechaHora;
                retorno.Accion = objeto_bd.IntAccion;
                retorno.Usuario = objeto_bd.StrUsuario;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Latitud = objeto_bd.StrLatitud;
                retorno.Longitud = objeto_bd.StrLongitud;
                retorno.Precision = objeto_bd.StrPrecision;
                retorno.Altura = objeto_bd.StrAltura;
                retorno.Velocidad = objeto_bd.StrVelocidad;
                retorno.Curso = objeto_bd.StrCurso;
                retorno.NitTercero = string.Empty;
                retorno.RazonSocial = string.Empty;
                retorno.Email = string.Empty;
                retorno.Direccion = string.Empty;
                retorno.Telefono = string.Empty;
                retorno.Observaciones = objeto_bd.StrObservaciones;
                retorno.DeviceId = objeto_bd.StrDeviceId;
                retorno.Imei = objeto_bd.StrImei;

                if (!string.IsNullOrWhiteSpace(objeto_bd.IntTransaccion) && !objeto_bd.IntTransaccion.Equals("0"))
                {
                    if (objeto_bd.IntDocumento.HasValue && objeto_bd.IntDocumento.Value > 0)
                    {
                        Ctrl_Terceros ctrl_Tercero = new Ctrl_Terceros(autenticacion);
                        Tercero _tercero = new Tercero();

                        TblTerceros _tercero_documento = ctrl_Tercero.ConsultarPorDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, objeto_bd.IntTransaccion, Convert.ToInt32(objeto_bd.IntDocumento.Value));

                        if (_tercero_documento != null)
                        {
                            Tercero TerceroDatos = ctrl_Tercero.ConvertirWS(_tercero_documento);
                            retorno.NitTercero = TerceroDatos.NumeroIdentificacion;
                            retorno.RazonSocial = TerceroDatos.Nombre;
                            retorno.Email = TerceroDatos.Email;
                            retorno.Direccion = TerceroDatos.Direccion;
                            retorno.Telefono = TerceroDatos.Telefono;
                        }
                    }
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="tbl_seguimiento_gps" type="TblSeguimientoGps">objeto de base de datos</param>
        /// <returns type="SeguimientoGps">objeto de servicios</returns>
        public SeguimientoGpsDetallado Convertir(TblSeguimientoGps tbl_seguimiento_gps, bool obj_completo = false)
        {
            try
            {
                if (tbl_seguimiento_gps == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "tbl_seguimiento_gps", "TblSeguimientoGps"));

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(autenticacion);

                SeguimientoGpsDetallado objeto = new SeguimientoGpsDetallado();
                objeto.Identificador = tbl_seguimiento_gps.IntIdentificador;
                objeto.Fecha = tbl_seguimiento_gps.DatFechaHora;
                objeto.Accion = tbl_seguimiento_gps.IntAccion;
                objeto.Usuario = tbl_seguimiento_gps.StrUsuario;
                objeto.Transaccion = tbl_seguimiento_gps.IntTransaccion;
                objeto.Documento = tbl_seguimiento_gps.IntDocumento;
                objeto.Latitud = tbl_seguimiento_gps.StrLatitud;
                objeto.Longitud = tbl_seguimiento_gps.StrLongitud;
                objeto.Precision = tbl_seguimiento_gps.StrPrecision;
                objeto.Altura = tbl_seguimiento_gps.StrAltura;
                objeto.Velocidad = tbl_seguimiento_gps.StrVelocidad;
                objeto.Curso = tbl_seguimiento_gps.StrCurso;
                objeto.UsuarioDatos = _usuario.ObtenerUsuarioPorCodigo(tbl_seguimiento_gps.StrUsuario);
                objeto.Observaciones = tbl_seguimiento_gps.StrObservaciones;
                objeto.DeviceId = tbl_seguimiento_gps.StrDeviceId;
                objeto.Imei = tbl_seguimiento_gps.StrImei;

                if (obj_completo)
                {
                    if (!string.IsNullOrWhiteSpace(tbl_seguimiento_gps.IntTransaccion) && !tbl_seguimiento_gps.IntTransaccion.Equals("0"))
                    {
                        Ctrl_Transacciones ctrl_Transaccion = new Ctrl_Transacciones(autenticacion);
                        Transaccion _transaccion = new Transaccion();

                        objeto.TransaccionDatos = _transaccion.Convertir(ctrl_Transaccion.ConsultarTransaccion(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_seguimiento_gps.IntTransaccion));

                        if (tbl_seguimiento_gps.IntDocumento.HasValue && tbl_seguimiento_gps.IntDocumento.Value > 0)
                        {
                            Ctrl_Documentos ctrl_Documento = new Ctrl_Documentos(autenticacion);

                            objeto.DocumentoDatos = ctrl_Documento.ConvertirWS(ctrl_Documento.ObtenerDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_seguimiento_gps.IntTransaccion, Convert.ToInt32(tbl_seguimiento_gps.IntDocumento)));

                            Ctrl_Terceros ctrl_Tercero = new Ctrl_Terceros(autenticacion);
                            Tercero _tercero = new Tercero();

                            if (string.IsNullOrWhiteSpace(objeto.DocumentoDatos.Vinculado) || objeto.DocumentoDatos.Vinculado.Equals("0"))
                            {
                                objeto.TerceroDatos = ctrl_Tercero.ConvertirWS(ctrl_Tercero.ConsultarPorDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_seguimiento_gps.IntTransaccion, Convert.ToInt32(tbl_seguimiento_gps.IntDocumento)), true, objeto.DocumentoDatos.Vinculado);
                            }
                            else
                            {
                                objeto.TerceroDatos = ctrl_Tercero.ConvertirWS(ctrl_Tercero.ConsultarPorDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_seguimiento_gps.IntTransaccion, Convert.ToInt32(tbl_seguimiento_gps.IntDocumento)), false);
                            }
                        }
                    }
                }

                return objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="SeguimientoGps">objeto de servicios</param>
        /// <returns type="TblSeguimientoGps">objeto de base de datos</returns>
        public TblSeguimientoGps Convertir(SeguimientoGps objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "SeguimientoGps"));

                TblSeguimientoGps retorno = new TblSeguimientoGps();
                retorno.IntIdentificador = objeto_ws.Identificador;
                retorno.IntIdMovil = objeto_ws.Id;
                retorno.DatFechaHora = objeto_ws.Fecha;
                retorno.IntAccion = objeto_ws.Accion;
                retorno.StrUsuario = objeto_ws.Usuario;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.StrLatitud = objeto_ws.Latitud;
                retorno.StrLongitud = objeto_ws.Longitud;
                retorno.StrPrecision = objeto_ws.Precision;
                retorno.StrAltura = objeto_ws.Altura;
                retorno.StrVelocidad = objeto_ws.Velocidad;
                retorno.StrCurso = objeto_ws.Curso;
                retorno.StrObservaciones = objeto_ws.Observaciones;
                retorno.StrDeviceId = objeto_ws.DeviceId;
                retorno.StrImei = objeto_ws.Imei;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #endregion

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la información de Seguimeintos Gps
        /// </summary>
        /// <param name="seguimientoGps">seguimientoGps</param>
        /// <returns>Seguimeintos Gps validado</returns>
        public SeguimientoGps Validar(SeguimientoGps seguimientoGps)
        {
            if (seguimientoGps == null)// valida objeto recibido
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "seguimientoGps", "SeguimientoGps"));

            ValidarDatosCero(seguimientoGps);//valida que el objeto no tenga datos 0

            Ctrl_Usuarios _usuario = new Ctrl_Usuarios(autenticacion);
            TblUsuarios tbl_usuario = _usuario.ObtenerUsuario(seguimientoGps.Usuario);

            if (tbl_usuario == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Usuario ", seguimientoGps.Usuario));

            if (string.IsNullOrWhiteSpace(seguimientoGps.Transaccion) || seguimientoGps.Transaccion.Equals("0"))
            {
                seguimientoGps.Transaccion = "0";
                seguimientoGps.Documento = 0;
            }
            else
            {
                //validar la existencia del documento
                Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);

                TblDocumentos datos_documento = _documento.ObtenerDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, seguimientoGps.Transaccion, seguimientoGps.Documento.Value);

                if (datos_documento == null)
                {
                    seguimientoGps.Transaccion = "0";
                    seguimientoGps.Documento = 0;
                }

            }

            return seguimientoGps;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida que los datos no tengan valor 0
        /// </summary>
        /// <param name="seguimientoGps">objeto seguimientoGps</param>
        public void ValidarDatosCero(SeguimientoGps seguimientoGps)
        {
            if (seguimientoGps.Accion < 0 || seguimientoGps.Accion > 1)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Accion", seguimientoGps.Accion));

            if (seguimientoGps.Longitud.Equals("0") || string.IsNullOrWhiteSpace(seguimientoGps.Longitud))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Longitud", seguimientoGps.Longitud));

            if (seguimientoGps.Latitud.Equals("0") || string.IsNullOrWhiteSpace(seguimientoGps.Latitud))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Latitud", seguimientoGps.Latitud));

            if (seguimientoGps.Usuario.Equals("0") || string.IsNullOrWhiteSpace(seguimientoGps.Usuario))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Usuario", seguimientoGps.Usuario));

        }

        #endregion

    }
}
