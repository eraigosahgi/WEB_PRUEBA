using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
    public class Ctrl_Compania : BaseObject<TblParametrosCia>
    {
        #region Constructores 
        public Ctrl_Compania(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene los datos de la compañía por código
        /// </summary>
        /// <param name="IntCompania"></param>
        /// <returns></returns>
        public TblParametrosCia Consultar(int IntCompania)
        {
            try
            {
                var datos_empresas = (from item in context.TblParametrosCia
                                      where item.IntCompania == IntCompania
                                      select item).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene todos los datos del objeto indicado desde la base de datos
        /// </summary>
        /// <returns></returns>
        public TblParametrosCia Consultar()
        {
            try
            {
                var datos_empresas = (from item in context.TblParametrosCia
                                      select item).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion


        #region Actualizar

        /// <summary>
        /// Actualiza los datos en TblParametrosCia
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblParametrosCia Actualizar(TblParametrosCia objeto)
        {
            try
            {
                objeto = this.Edit(objeto);
                return objeto;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        #region Servicios Web 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los datos de la compañía por código
        /// </summary>
        /// <returns>Lista de los datos de la compañía por código</returns>
        public List<TblParametrosCia> ConsultarLista()
        {
            try
            {
                var datos_empresas = (from item in context.TblParametrosCia
                                      select item).ToList();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion 

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd">objeto_bd</param>
        /// <returns>Objeto de servicios</returns>
        public ParametrosCia Convertir(TblParametrosCia objeto_bd, bool objeto_completo= false)
        {
            try
            {
                Transaccion _transaccion = new Transaccion();

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblParametrosCia", "ParametrosCia"));

                ParametrosCia retorno = new ParametrosCia();
                Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion); 

                retorno.Compania = objeto_bd.IntCompania;
                retorno.RutaPublica = objeto_bd.StrRutaPublica;
                retorno.Usuario = objeto_bd.StrUsuario;
                retorno.Clave = objeto_bd.StrClave;
                retorno.TPProductos = objeto_bd.IntTPProductos;
                retorno.TPImgProductos = objeto_bd.IntTPImgProductos;
                retorno.TPDocumentos = objeto_bd.IntTPDocumentos;
                retorno.ListaPreciosDefecto = objeto_bd.IntListaPreciosDef;
                retorno.UsuarioHgi = objeto_bd.StrUsuarioHgi;

                if (objeto_completo)
                    retorno.Transaccion = _transaccion.Convertir(ctrl_Transacciones.ConsultarTransaccion(retorno.Compania, retorno.TransaccionDocumento));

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

        #endregion

    }
}
