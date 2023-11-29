using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
    public class Ctrl_EmpresasFormato : BaseObject<TblEmpresasCamposFormato>
    {
        #region Constructor
        public Ctrl_EmpresasFormato(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene los datos de la compañía por código
        /// </summary>
        /// <param name="IntEmpresa">identificación de la empresa</param>
        /// <returns></returns>
        public TblEmpresasCamposFormato Consultar(int IntEmpresa)
        {
            try
            {
                var datos_empresas = (from item in context.TblEmpresasCamposFormato
                                      where item.IntEmpresa == IntEmpresa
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
        public TblEmpresasCamposFormato Actualizar( TblEmpresasCamposFormato objeto)
        {
            TblEmpresasCamposFormato objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntEmpresa);


                if (objeto_retorno == null)
                {
                    objeto_retorno = Insertar(objeto);
                }



                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //objeto_retorno.IntEmpresa = objeto.IntEmpresa;
                objeto_retorno.StrCampo1 = objeto.StrCampo1;
                objeto_retorno.StrCampo2 = objeto.StrCampo2;


                objeto = this.Edit(objeto_retorno);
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

        #region Insertar
        public TblEmpresasCamposFormato Insertar(TblEmpresasCamposFormato objeto)
        {
            TblEmpresasCamposFormato objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}' '{1}'", objeto.StrCampo1, objeto.StrCampo2);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }
        #endregion

    }
}
