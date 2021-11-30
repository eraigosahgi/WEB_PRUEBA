using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlNomina.Configuracion
{
    public class Ctrl_NoLiquidablesNom : BaseObject<TblNoLiquidables>
    {

        #region Constructor
        public Ctrl_NoLiquidablesNom(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar

        public List<TblNoLiquidables> Consultar()
        {
            var datos = (from item in context.TblNoLiquidables
                         select item).ToList();

            return datos;
        }


        public List<TblNoLiquidables> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblNoLiquidables
                         where item.StrConcepto.Equals(codigo)
                         select item).ToList();

            return datos;
        }


        #region IdSeguridad
        public TblNoLiquidables Consultar(Guid IdSeguridad)
        {

            var datos = (from item in context.TblNoLiquidables
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion



        #endregion

        #region Insertar

        public TblNoLiquidables Insertar(TblNoLiquidables objeto)
        {
            TblNoLiquidables objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //objeto.IdSeguridad = Guid.NewGuid();
                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}' ", objeto.StrConcepto);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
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
        public TblNoLiquidables Actualizar(TblNoLiquidables objeto, Guid IdSeguridad)
        {
            TblNoLiquidables objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.StrRegimen = "*";
                objeto_retorno.StrCargo = "*";
                objeto_retorno.StrSucursal = "*";
                objeto_retorno.StrCCosto = "*";
                objeto_retorno.StrSubCCosto = "*";
                objeto_retorno.StrEmpleado = objeto.StrEmpleado;


                //Se debe Eliminar ya que se esta intando modificar la clave primaria de la tabla.
                //objeto_retorno = Eliminar(IdSeguridad);

                //Se actualiza el nuevo valor
                //objeto_retorno.DatFecha = objeto.DatFecha;

                //Se inserta nuevamente el registro modificado, ya que EntityFramework, no permite
                //objeto_retorno = this.Add(objeto_retorno);

                objeto_retorno = this.Edit(objeto_retorno);



            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrConcepto);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Eliminar
        /// <summary>
        /// Elimina un registro de TblNoLiquidables
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblNoLiquidables Eliminar(Guid IdSeguridad)
        {
            TblNoLiquidables objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");


                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (IdSeguridad != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion


    }
}
