using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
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
		/// Obtiene todos los enlaces por Estado y fecha
		/// </summary>
		/// <param name="codigo">Cantidad de días a filtrar</param>
		/// <returns>Enlaces de ayuda que cumplan con la condición</returns>
		public List<TblOpcionesAyuda> ConsultarSonda(int dias = 30)
        {
            // Convertir número de días en negativo
            int diasNegativos = dias * (-1);

            // Agregar días a la fecha actual
            var diasPasados = DateTime.Today.AddDays(diasNegativos);

            // Devolver consulta
            return (from item in context.TblOpcionesAyuda
                    where item.DatFechaAyuda < diasPasados

                    //item.IntEstadoAyuda != 0 || item.IntEstadoAyudaHGI != 0
                    //&& item.DatFechaAyuda > diasPasados && item.DatFechaAyuda <= DateTime.Now
                    //dateTime > DateTime.Now.AddHours(-24) && dateTime <= DateTime.Now;
                    select item).ToList();
        }

        /// <summary>
        /// Obtiene los datos del menu
        /// </summary>
        /// <param name="aplicacion"></param>
        /// <returns></returns>
        public List<TblOpcionesAyuda> ConsultarJson(bool aplicacion = true)
		{
			StreamReader reader2;
			List<TblOpcionesAyuda> datos = new List<TblOpcionesAyuda>();

			string codigo_aplicacion = autenticacion.App_Codigo.ToString();

			string ruta_archivo_documentacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion");
			string archivo_ayuda = string.Empty;
			string ayuda = string.Empty;

			archivo_ayuda = string.Format(@"{0}/DocumentacionMenu/Documentacion.json", ruta_archivo_documentacion);
			//reader2 = new StreamReader(archivo_ayuda, Encoding.Default);
			//ayuda = reader2.ReadToEnd();

			WebClient client = new WebClient();
			Stream stream = client.OpenRead(archivo_ayuda);
			reader2 = new StreamReader(stream);
			ayuda = reader2.ReadToEnd();

			try
			{
				if (!string.IsNullOrEmpty(ayuda))
				{
					datos = JsonConvert.DeserializeObject<List<TblOpcionesAyuda>>(ayuda);
					datos = datos.Where(x => !string.IsNullOrEmpty(x.StrAyuda)).ToList();
				}
				try
				{
					reader2.Close();
				}
				catch (Exception)
				{
				}
				return datos;
			}
			catch (Exception)
			{
				reader2.Close();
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
