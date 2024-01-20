using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlGeneral.Usuarios
{
    public class Ctrl_Opciones : BaseObject<TblOpciones>
    {
        public Ctrl_Opciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        /// <summary>
        /// Obtiene la opción por código
        /// </summary>
        /// <param name="codigo">código de opción</param>
        /// <returns>datos de la opción</returns>
        public TblOpciones Consultar(string codigo)
        {
            var datos = (from item in context.TblOpciones
                         where item.IdOpcion.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;

        }


        public List<TblOpciones> ConsultarXPadre(string padre)
        {
            var datos = (from item in context.TblOpciones
                         where item.OpcionPadre.Equals(padre)
                         select item).ToList();

            return datos;

        }
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {

                    resultado = DataSourceLoader.Load(context.TblOpciones, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
