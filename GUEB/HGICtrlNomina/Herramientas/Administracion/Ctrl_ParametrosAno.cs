using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Herramientas
{
    public class Ctrl_ParametrosAno : BaseObject<TblAnos>
    {

        #region Constructores 

        public Ctrl_ParametrosAno(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblAnos> Consultar()
        {
            var datos = (from item in context.TblAnos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblAnos Consultar(int codigo)
        {

            var datos = (from item in context.TblAnos
                         where item.IntIdAno == codigo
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
        public TblAnos Insertar(TblAnos objeto)
        {
            TblAnos objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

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
        public TblAnos Actualizar(TblAnos objeto)
        {
            TblAnos objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdAno);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //Periodos Ano
                objeto_retorno.IntPeriodosAdm = objeto.IntPeriodosAdm;
                objeto_retorno.IntPeriodosCon = objeto.IntPeriodosCon;
                objeto_retorno.IntSalarioMinimo = objeto.IntSalarioMinimo;
                objeto_retorno.IntSubTransporte = objeto.IntSubTransporte;
                objeto_retorno.IntUvt = objeto.IntUvt;

                //Tarifas seguridad social
                objeto_retorno.IntValPension = objeto.IntValPension;
                objeto_retorno.IntValSalud = objeto.IntValSalud;
                objeto_retorno.IntValCC = objeto.IntValCC;
                objeto_retorno.IntValICBF = objeto.IntValICBF;
                objeto_retorno.IntValSena = objeto.IntValSena;
                objeto_retorno.IntValEsap = objeto.IntValEsap;
                objeto_retorno.IntValMinE = objeto.IntValMinE;

                //Empleado
                objeto_retorno.IntValPensionE = objeto.IntValPensionE;
                objeto_retorno.IntValSaludE = objeto.IntValSaludE;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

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
        public TblAnos Eliminar(TblAnos objeto)
        {
            TblAnos objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

        #region Convertir
        public TblAnos Convertir(TblAnos objeto)
        {
            TblAnos objeto_retorno = new TblAnos();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.Borrar = "0";
                objeto_retorno.IntPeriodosNom1 = 0;
                objeto_retorno.IntIpc1 = 0;
                objeto_retorno.IntDiasCalendario = 0;

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;

        }
        #endregion


    }

}


