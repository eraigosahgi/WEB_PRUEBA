using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class SeguimientoGps
    {
        public int Identificador { get; set; }
        public int Id { get; set; }
        public System.DateTime Fecha { get; set; }
        public short Accion { get; set; }
        public string Usuario { get; set; }
        public string Transaccion { get; set; }
        public System.Nullable<int> Documento { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string Precision { get; set; }
        public string Altura { get; set; }
        public string Velocidad { get; set; }
        public string Curso { get; set; }
        public string Observaciones { get; set; }
        public string DeviceId { get; set; }
        public string Imei { get; set; }
        public Error Error { get; set; }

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
                //retorno.Identificador = objeto_bd.IntIdentificador;
                //retorno.id = objeto_bd.IntIdMovil;
                //retorno.Fecha = objeto_bd.DatFechaHora;
                //retorno.Accion = objeto_bd.IntAccion;
                //retorno.Usuario = objeto_bd.StrUsuario;
                //retorno.Transaccion = objeto_bd.IntTransaccion;
                //retorno.Documento = objeto_bd.IntDocumento;
                //retorno.Latitud = objeto_bd.StrLatitud;
                //retorno.Longitud = objeto_bd.StrLongitud;
                //retorno.Precision = objeto_bd.StrPrecision;
                //retorno.Altura = objeto_bd.StrAltura;
                //retorno.Velocidad = objeto_bd.StrVelocidad;
                //retorno.Curso = objeto_bd.StrCurso;
                retorno.NitTercero = string.Empty;
                retorno.RazonSocial = string.Empty;
                retorno.Email = string.Empty;
                retorno.Direccion = string.Empty;
                retorno.Telefono = string.Empty;
                //retorno.Observaciones = objeto_bd.StrObservaciones;
                //retorno.DeviceId = objeto_bd.StrDeviceId;
                //retorno.Imei = retorno_bd.StrImei;

                if (!string.IsNullOrWhiteSpace(objeto_bd.IntTransaccion) && !objeto_bd.IntTransaccion.Equals("0"))
                {
                    if (objeto_bd.IntDocumento.HasValue && objeto_bd.IntDocumento.Value > 0)
                    {
                        //TerceroBD _tercero = new TerceroBD();
                        //_tercero.Model_db = this.Model_db;

                        //TblTerceros _tercero_documento = _tercero.ObtenerPorDocumento(this.CodigoEmpresa, objeto_bd.IntTransaccion, Convert.ToInt32(objeto_bd.IntDocumento.Value));

                        //if (_tercero_documento != null)
                        //{
                        //    //Tercero TerceroDatos = TerceroBD.Convertir(_tercero_documento);
                        //    retorno.NitTercero = TerceroDatos.NumeroIdentificacion;
                        //    retorno.RazonSocial = TerceroDatos.Nombre;
                        //    retorno.Email = TerceroDatos.Email;
                        //    retorno.Direccion = TerceroDatos.Direccion;
                        //    retorno.Telefono = TerceroDatos.Telefono;
                        //}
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
                //retorno.IntIdMovil = objeto_ws.id;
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


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="tbl_seguimiento_gps" type="TblSeguimientoGps">objeto de base de datos</param>
        /// <returns type="SeguimientoGps">objeto de servicios</returns>
        public SeguimientoGpsDetallado Convertir(TblSeguimientoGps objeto_bd, bool obj_completo = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "tbl_seguimiento_gps", "TblSeguimientoGps"));

                //UsuarioBD _usuario = new UsuarioBD();
                //_usuario.Model_db = this.Model_db;

                SeguimientoGpsDetallado objeto = new SeguimientoGpsDetallado();
                //objeto.Identificador = objeto_bd.IntIdentificador;
                //objeto.Fecha = objeto_bd.DatFechaHora;
                //objeto.Accion = objeto_bd.IntAccion;
                //objeto.Usuario = objeto_bd.StrUsuario;
                //objeto.Transaccion = objeto_bd.IntTransaccion;
                //objeto.Documento = objeto_bd.IntDocumento;
                //objeto.Latitud = objeto_bd.StrLatitud;
                //objeto.Longitud = objeto_bd.StrLongitud;
                //objeto.Precision = objeto_bd.StrPrecision;
                //objeto.Altura = objeto_bd.StrAltura;
                //objeto.Velocidad = objeto_bd.StrVelocidad;
                //objeto.Curso = objeto_bd.StrCurso;
                //objeto.UsuarioDatos = _usuario.ObtenerUsuarioPorCodigo(objeto_bd.StrUsuario);
                //objeto.Observaciones = objeto_bd.StrObservaciones;
                //objeto.DeviceId = objeto_bd.StrDeviceId;
                //objeto.Imei = objeto_bd.StrImei;

                if (obj_completo)
                {
                    if (!string.IsNullOrWhiteSpace(objeto_bd.IntTransaccion) && !objeto_bd.IntTransaccion.Equals("0"))
                    {
                        //TransaccionBD _transaccion = new TransaccionBD();
                        //_transaccion.Model_db = this.Model_db;
                        Transaccion transaccion = new Transaccion();
                        //objeto.TransaccionDatos = _transaccion.Convertir(_transaccion.Obtener(Convert.ToInt32(this.CodigoEmpresa), objeto_bd.IntTransaccion));

                        if (objeto_bd.IntDocumento.HasValue && objeto_bd.IntDocumento.Value > 0)
                        {
                            //DocumentoBD _documento = new DocumentoBD();
                            //_documento.Model_db = this.Model_db;
                            //objeto.DocumentoDatos = DocumentoBD.Convertir(_documento.Obtener(Convert.ToInt32(this.CodigoEmpresa), objeto_bd.IntTransaccion, Convert.ToInt32(objeto_bd.IntDocumento)));

                            //TerceroBD _tercero = new TerceroBD();
                            //_tercero.Model_db = this.Model_db;
                            //if (string.IsNullOrWhiteSpace(objeto.DocumentoDatos.Vinculado) || objeto.DocumentoDatos.Vinculado.Equals("0"))
                            //{
                            //    objeto.TerceroDatos = TerceroBD.Convertir(_tercero.ObtenerPorDocumento(Convert.ToInt32(this.CodigoEmpresa), objeto_bd.IntTransaccion, Convert.ToInt32(objeto_bd.IntDocumento)), true, objeto.DocumentoDatos.Vinculado);
                            //}
                            //else
                            //{
                            //    objeto.TerceroDatos = TerceroBD.Convertir(_tercero.ObtenerPorDocumento(Convert.ToInt32(this.CodigoEmpresa), objeto_bd.IntTransaccion, Convert.ToInt32(objeto_bd.IntDocumento)), false);

                            //}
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
    }
}
