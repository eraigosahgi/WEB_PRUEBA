using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ParametrosCia
    {
        public int Compania { get; set; }
        public string RutaPublica { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }
        public int TPProductos { get; set; }
        public int TPImgProductos { get; set; }
        public int TPDocumentos { get; set; }
        public int ListaPreciosDefecto { get; set; }
        public int EmpresaDocumento { get; set; }
        public string TransaccionDocumento { get; set; }
        public string TerceroDocumento { get; set; }
        public string VendedorDocumento { get; set; }
        public string BodegaDocumento { get; set; }
        public string UsuarioHgi { get; set; }
        public Transaccion Transaccion { get; set; }


        public ParametrosCia Convertir(TblParametrosCia objeto_bd)
        {
            try
            {
                //TransaccionBD _transaccion = new TransaccionBD();
                //_transaccion.Model_db = this.Model_db;

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblParametrosCia", "ParametrosCia"));

                ParametrosCia retorno = new ParametrosCia();

                retorno.Compania = objeto_bd.IntCompania;
                retorno.RutaPublica = objeto_bd.StrRutaPublica;
                retorno.Usuario = objeto_bd.StrUsuario;
                retorno.Clave = objeto_bd.StrClave;
                retorno.TPProductos = objeto_bd.IntTPProductos;
                retorno.TPImgProductos = objeto_bd.IntTPImgProductos;
                retorno.TPDocumentos = objeto_bd.IntTPDocumentos;
                retorno.ListaPreciosDefecto = objeto_bd.IntListaPreciosDef;
                retorno.UsuarioHgi = objeto_bd.StrUsuarioHgi;

                //if (_objeto_completo)
                //    retorno.Transaccion = _transaccion.Convertir(_transaccion.Obtener(retorno.Compania, retorno.TransaccionDocumento));

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objeto_ws" type="Linea">objeto de servicios</param>
        /// <returns type="TblLineas">objeto de base de datos</returns>
        public TblParametrosCia Convertir(ParametrosCia objeto_ws)
        {
            try
            {
                TblParametrosCia retorno = new TblParametrosCia();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblParametrosCia", "ParametrosCia"));

                retorno.IntCompania = objeto_ws.Compania;
                retorno.StrRutaPublica = objeto_ws.RutaPublica;
                retorno.StrUsuario = objeto_ws.Usuario;
                retorno.StrClave = objeto_ws.Clave;
                retorno.IntTPProductos = objeto_ws.TPProductos;
                retorno.IntTPImgProductos = objeto_ws.TPImgProductos;
                retorno.IntTPDocumentos = objeto_ws.TPDocumentos;
                retorno.IntListaPreciosDef = objeto_ws.ListaPreciosDefecto;
                retorno.StrUsuarioHgi = objeto_ws.UsuarioHgi;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
