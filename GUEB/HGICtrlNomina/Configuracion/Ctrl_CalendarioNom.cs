using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Configuracion
{
    public class Ctrl_CalendarioNom : BaseObject<TblCalendarioNom>
    {

        #region Constructores 

        public Ctrl_CalendarioNom(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblCalendarioNom> Consultar()
        {
            var datos = (from item in context.TblCalendarioNom
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblCalendarioNom Consultar(int codigo)
        {

            var datos = (from item in context.TblCalendarioNom
                         where item.IntPeriodo == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCalendarioNom Insertar(TblCalendarioNom objeto)
        {
            TblCalendarioNom objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntEmpresa);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblCalendarioNom Actualizar(TblCalendarioNom objeto)
        {
            TblCalendarioNom objeto_retorno = null;
            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntPeriodo);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.IntFestivos = objeto.IntFestivos;
                objeto_retorno.DatFechaInicial = objeto.DatFechaInicial;
                objeto_retorno.DatFechaFinal = objeto.DatFechaFinal;
                objeto_retorno.IntDias = objeto.IntDias;
                objeto_retorno.IntHoras = objeto.IntHoras;
                objeto_retorno.IntMes = objeto.IntMes;
                objeto_retorno.IntEvento = objeto.IntEvento;
                objeto_retorno.StrTexto1 = objeto.StrTexto1;
                objeto_retorno.IntNovedadesP = objeto.IntNovedadesP;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntEmpresa);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCalendarioNom Eliminar(TblCalendarioNom objeto)
        {
            TblCalendarioNom objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntEmpresa);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

        #region Convertir
        public TblCalendarioNom Convertir(TblCalendarioNom objeto)
        {
            TblCalendarioNom objeto_retorno = new TblCalendarioNom();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.IntHorasBaseTL = 0;
                objeto_retorno.IntFestivosTL = 0;
                objeto_retorno.StrTexto2 = "0";
                objeto_retorno.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;



            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntEmpresa);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;

        }
        #endregion

    }
}
