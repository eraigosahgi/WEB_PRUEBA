using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Funciones
{
	
	public static class Cl_FuncionesBD
	{
		/// <summary>
		/// Validar Dato de Null
		/// </summary>
		/// <param name="Dato">Dato</param>
		/// <returns>Dato del Objeto o DBNull</returns>
		public static object ValidarDato(object Dato)
		{
			if (Dato != null) {
				return Dato;
			}
			return DBNull.Value;
		}
	}
}
