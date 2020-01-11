using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_Unidades : BaseObject<TblUnidades>
	{

		#region Constructores 
	
		public Ctrl_Unidades(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		
		#endregion

		/// <summary>
		/// Obtiene las unidades de medida
		/// </summary>
		/// <returns></returns>
		public List<TblUnidades> Obtener()
		{	var datos = (from item in context.TblUnidades
						 select item).ToList();

			return datos;
		}

		public TblUnidades Obtener(string StrIdUnidad)
		{
			var datos = (from item in context.TblUnidades
						 where item.StrIdUnidad.Equals(StrIdUnidad)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Guardar Unidades
		/// </summary>
		/// <param name="Unidad">Unidad</param>
		/// <returns>Unidad</returns>
		public TblUnidades Guardar(TblUnidades Unidad)
		{
			var datos = this.Add(Unidad);

			return datos;
		}

		/// <summary>
		/// Editar Unidades
		/// </summary>
		/// <param name="Unidad">Unidad</param>
		/// <returns>Unidad</returns>
		public TblUnidades Editar(TblUnidades TblUnidad, string Unidad)
		{

			TblUnidades unidades = Obtener(Unidad);

			unidades.StrIdUnidad = TblUnidad.StrIdUnidad;
			unidades.StrDescripcion = TblUnidad.StrDescripcion;
			unidades.StrCodigoDIAN = TblUnidad.StrCodigoDIAN;

			string sql = string.Concat("update TblUnidades set StrIdUnidad='", unidades.StrIdUnidad, "',StrDescripcion='", unidades.StrDescripcion, "',StrCodigoDIAN='", unidades.StrCodigoDIAN, "' where StrIdUnidad='", Unidad, "'");
			context.Database.ExecuteSqlCommand(sql);


			var datos = context.Database.ExecuteSqlCommand(sql);

			return unidades;
		}

		/// <summary>
		/// Eliminar Unidad
		/// </summary>
		/// <param name="Unidad">Unidad</param>
		/// <returns>Unidad</returns>
		public TblUnidades Eliminar(TblUnidades Unidad)
		{
			this.Delete(Unidad);

			return Unidad;
		}


	}
}
