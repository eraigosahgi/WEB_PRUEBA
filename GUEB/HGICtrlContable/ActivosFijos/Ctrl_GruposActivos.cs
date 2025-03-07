using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.ActivosFijos
{
    public class Ctrl_GruposActivos : BaseObject<TblGrupoActivos>
    {
        public Ctrl_GruposActivos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de grupos activos o uno especifico por código
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns>Lista de TblGrupoActivos</returns>
        public List<TblGrupoActivos> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblGrupoActivos
                         where (item.StrIdGrupoActivo.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }
    }
}
