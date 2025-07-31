using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;

namespace HGICtrlAdministrativo.BalanzaCOM
{
    public class Ctrl_BalanzaCOM : BaseObject<TblBalanzaCOM>
    {
        #region Constructores 
        public Ctrl_BalanzaCOM(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBalanzaCOM Insertar(TblBalanzaCOM objeto)
        {
            TblBalanzaCOM objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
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
        public TblBalanzaCOM Eliminar(TblBalanzaCOM objeto)
        {
            TblBalanzaCOM objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene .
        /// </summary>
        /// <returns></returns>
        public TblBalanzaCOM Consultar(string usuario)
        {
            try
            {
                var datos = (from item in context.TblBalanzaCOM
                             where item.StrUsuario.Equals(usuario)
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// Obtiene el peso de la balanza para un usuario específico y lo elimina del registro.
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        /// <exception cref="ApplicationException"></exception>
        public decimal ObtenerPeso(string usuario)
        {
            decimal peso = 0;
            try
            {
                TblBalanzaCOM datos = (from item in context.TblBalanzaCOM
                                       where item.StrUsuario.Equals(usuario)
                                       select item).FirstOrDefault();

                if (datos != null)
                {
                    peso = datos.IntPeso;
                    Eliminar(datos);
                }
                else
                {
                    return -1;
                }

                return peso;
            }
            catch (Exception)
            {
                return peso;
            }
        }
        #endregion
    }
}