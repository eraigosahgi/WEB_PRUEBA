using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class SeguimientoGpsDetallado : SeguimientoGps
    {
        public Tercero TerceroDatos { get; set; }
        public Documento DocumentoDatos { get; set; }
        public Transaccion TransaccionDatos { get; set; }
        public Usuario UsuarioDatos { get; set; }


        public SeguimientoGpsDetallado Convertir(TblSeguimientoGps tbl_seguimiento_gps, bool obj_completo = false)
        {
            try
            {
                if (tbl_seguimiento_gps == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "tbl_seguimiento_gps", "TblSeguimientoGps"));

                //UsuarioBD _usuario = new UsuarioBD();
                //_usuario.Model_db = this.Model_db;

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
                //objeto.UsuarioDatos = _usuario.ObtenerUsuarioPorCodigo(tbl_seguimiento_gps.StrUsuario);
                objeto.Observaciones = tbl_seguimiento_gps.StrObservaciones;
                objeto.DeviceId = tbl_seguimiento_gps.StrDeviceId;
                objeto.Imei = tbl_seguimiento_gps.StrImei;

                //if (obj_completo)
                //{
                //	if (!string.IsNullOrWhiteSpace(tbl_seguimiento_gps.IntTransaccion) && !tbl_seguimiento_gps.IntTransaccion.Equals("0"))
                //	{
                //		TransaccionBD _transaccion = new TransaccionBD();
                //		_transaccion.Model_db = this.Model_db;
                //		Transaccion transaccion = new Transaccion();
                //		objeto.TransaccionDatos = _transaccion.Convertir(_transaccion.Obtener(Convert.ToInt32(this.CodigoEmpresa), tbl_seguimiento_gps.IntTransaccion));

                //		if (tbl_seguimiento_gps.IntDocumento.HasValue && tbl_seguimiento_gps.IntDocumento.Value > 0)
                //		{
                //			DocumentoBD _documento = new DocumentoBD();
                //			_documento.Model_db = this.Model_db;
                //			objeto.DocumentoDatos = DocumentoBD.Convertir(_documento.Obtener(Convert.ToInt32(this.CodigoEmpresa), tbl_seguimiento_gps.IntTransaccion, Convert.ToInt32(tbl_seguimiento_gps.IntDocumento)));

                //			TerceroBD _tercero = new TerceroBD();
                //			_tercero.Model_db = this.Model_db;
                //			if (string.IsNullOrWhiteSpace(objeto.DocumentoDatos.Vinculado) || objeto.DocumentoDatos.Vinculado.Equals("0"))
                //			{
                //				objeto.TerceroDatos = TerceroBD.Convertir(_tercero.ObtenerPorDocumento(Convert.ToInt32(this.CodigoEmpresa), tbl_seguimiento_gps.IntTransaccion, Convert.ToInt32(tbl_seguimiento_gps.IntDocumento)), true, objeto.DocumentoDatos.Vinculado);
                //			}
                //			else
                //			{
                //				objeto.TerceroDatos = TerceroBD.Convertir(_tercero.ObtenerPorDocumento(Convert.ToInt32(this.CodigoEmpresa), tbl_seguimiento_gps.IntTransaccion, Convert.ToInt32(tbl_seguimiento_gps.IntDocumento)), false);
                //			}
                //		}
                //	}
                //}

                return objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
