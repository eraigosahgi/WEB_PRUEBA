using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_DetalleMovCaja : BaseObject<TblDetalleMovCaja>
    {

        #region Constructores 

        public Ctrl_DetalleMovCaja(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblDetalleMovCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDetalleMovCaja Insertar(TblDetalleMovCaja objeto)
        {
            TblDetalleMovCaja objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IdDetReg = ObtenerUltimo() + 1;
                objeto.DatFecha = DateTime.ParseExact(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "yyyy-MM-dd HH:mm:ss", null);


				objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        //Captura el ultimo IdDetReg de TblDetalleMovCaja
        public int ObtenerUltimo()
        {
            try
            {

                var ultimo_detalle = (from item in context.TblDetalleMovCaja
                                            select item).OrderByDescending(X => X.IdDetReg).FirstOrDefault();

                if (ultimo_detalle == null)
                {
                    return 0;
                }
                else
                {
                    return ultimo_detalle.IdDetReg;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }
    }
}

