using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_OpcionesAyuda : BaseObject<TblOpcionesAyuda>
	{
		public Ctrl_OpcionesAyuda(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		/// <summary>
		/// Obtiene todas las opciones del menu
		/// </summary>
		/// <param name="codigo">código de opción</param>
		/// <returns>datos de la opción</returns>
		public List<TblOpcionesAyuda> Consultar()
		{
			var datos = (from item in context.TblOpcionesAyuda
						 select item).ToList();

			return datos;

		}


		/// <summary>
		/// Obtiene una opciones especifica del menu
		/// </summary>
		/// <param name="IdOpcion"></param>
		/// <returns></returns>
		public TblOpcionesAyuda ConsultarPorId(string IdOpcion)
		{
			var datos = (from item in context.TblOpcionesAyuda
						 where item.IdOpcion.Equals(IdOpcion)
						 select item).FirstOrDefault();

			return datos;

		}



		/// <summary>
		/// Actualiza la opcion de ayuda
		/// </summary>
		/// <param name="opcion_ayuda"></param>
		/// <returns></returns>
		public TblOpcionesAyuda Actualizar(TblOpcionesAyuda opcion_ayuda)
		{
			opcion_ayuda = this.Edit(opcion_ayuda);

			return opcion_ayuda;

		}



		/// <summary>
		/// Agrega la nueva opcion de ayuda
		/// </summary>
		/// <param name="opcion_ayuda"></param>
		/// <returns></returns>
		public TblOpcionesAyuda Insertar(TblOpcionesAyuda opcion_ayuda)
		{
			opcion_ayuda = this.Add(opcion_ayuda);

			return opcion_ayuda;

		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="opcion_ayuda"></param>
		/// <returns></returns>
		public TblOpcionesAyuda Eliminar(TblOpcionesAyuda opcion_ayuda)
		{
			this.Delete(opcion_ayuda);

			return opcion_ayuda;

		}


	}
}
