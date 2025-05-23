using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class SeguimientoGpsConsulta : SeguimientoGps
    {
        public string NitTercero { get; set; }
        public string RazonSocial { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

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
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "tbl_seguimiento_gps", "TblSeguimientoGps"));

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

                /*EJEMPLOS DE SOLUCIÓN PARA RELLENAR ESTOS DATOS
                  Api/SeguimientoGps/Obtener
                */

                //if (!string.IsNullOrWhiteSpace(objeto_bd.IntTransaccion) && !objeto_bd.IntTransaccion.Equals("0"))
                //{
                //    if (objeto_bd.IntDocumento.HasValue && objeto_bd.IntDocumento.Value > 0)
                //    {
                //        TerceroBD _tercero = new TerceroBD();
                //        _tercero.Model_db = this.Model_db;

                //        TblTerceros _tercero_documento = _tercero.ObtenerPorDocumento(this.CodigoEmpresa, objeto_bd.IntTransaccion, Convert.ToInt32(objeto_bd.IntDocumento.Value));

                //        if (_tercero_documento != null)
                //        {
                //            Tercero TerceroDatos = TerceroBD.Convertir(_tercero_documento);
                //            retorno.NitTercero = TerceroDatos.NumeroIdentificacion;
                //            retorno.RazonSocial = TerceroDatos.Nombre;
                //            retorno.Email = TerceroDatos.Email;
                //            retorno.Direccion = TerceroDatos.Direccion;
                //            retorno.Telefono = TerceroDatos.Telefono;
                //        }
                //    }
                //}

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }

}
