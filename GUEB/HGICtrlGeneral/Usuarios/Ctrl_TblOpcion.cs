using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{

    public class Ctrl_TblOpcion : BaseObject<TblOpciones>
    {
        public Ctrl_TblOpcion(ModeloAutenticacion autenticacion) : base(autenticacion) { }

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

        public TblOpciones ObtenerOpcion(int Aplicacion, string IdOpcion)
        {

            TblOpciones opcion = context.TblOpciones.Where(x => x.IdOpcion.Equals(IdOpcion)).Where(x => x.Aplicacion == Aplicacion).FirstOrDefault();

            return opcion;
        }

        /// <summary>
        /// Actualizar opciones
        /// </summary>
        /// <param name="opcion"></param>
        public void ActualizarOpcion(TblOpciones opcion)
        {
            this.Edit(opcion);
        }
    }

}
