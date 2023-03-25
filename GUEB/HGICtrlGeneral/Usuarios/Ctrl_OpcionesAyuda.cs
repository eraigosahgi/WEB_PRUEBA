using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_OpcionesAyuda : BaseObject<TblOpcionesAyuda>
	{
		public Ctrl_OpcionesAyuda(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		/// <summary>
		/// Obtiene todas las opciones del menu
		/// </summary>
		/// <param name="codigo">Si se desea que sea por aplicacion</param>
		/// <returns>datos de la opción</returns>
		public List<TblOpcionesAyuda> Consultar(bool aplicacion = true)
		{
			string codigo_aplicacion = autenticacion.App_Codigo.ToString();

			if (aplicacion)
			{
				return (from item in context.TblOpcionesAyuda
						where item.IdOpcion.StartsWith(codigo_aplicacion)
						select item).ToList();
			}
			else
			{
				return (from item in context.TblOpcionesAyuda
						select item).ToList();
			}

		}

		/// <summary>
		/// Obtiene los datos del menu
		/// </summary>
		/// <param name="aplicacion"></param>
		/// <returns></returns>
		public List<TblOpcionesAyuda> ConsultarJson(bool aplicacion = true)
		{
			string codigo_aplicacion = autenticacion.App_Codigo.ToString();

			string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
			string archivo_ayuda = string.Empty;
			string ayuda = string.Empty;

			archivo_ayuda = string.Format(@"{0}\DocumentacionMenu\Documentacion.json", raiz);
			StreamReader reader2 = new StreamReader(archivo_ayuda, Encoding.Default);
			ayuda = reader2.ReadToEnd();

			List<TblOpcionesAyuda> datos = new List<TblOpcionesAyuda>();

			if (!string.IsNullOrEmpty(ayuda))
			{
				datos = JsonConvert.DeserializeObject<List<TblOpcionesAyuda>>(ayuda);
			}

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
