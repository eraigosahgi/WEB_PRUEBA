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

namespace HGICtrlGeneral.BalanzaCOM
{
    public class Ctrl_BalanzaRegistros : BaseObject<TblBalanzaRegistros>
    {
        #region Constructores 
        public Ctrl_BalanzaRegistros(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBalanzaRegistros Insertar(TblBalanzaRegistros objeto)
        {
            TblBalanzaRegistros objeto_retorno = null;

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


        #region Consultar
        /// <summary>
        /// obtiene los registros de la balanza para un EANDoc específico.
        /// </summary>
        /// <returns></returns>
        public List<TblBalanzaRegistros> Consultar(string eandoc)
        {
            try
            {
                var datos = (from item in context.TblBalanzaRegistros
                             where item.StrEANDoc.Equals(eandoc)
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
