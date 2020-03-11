using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_Opciones : BaseObject<TblOpcXUsuario>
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
	}
}
