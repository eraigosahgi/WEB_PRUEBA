using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Dms
{
	public class Cl_Archivo
	{
		/// <summary>
		/// valida si exite o no el archivo
		/// </summary>
		public static bool ValidarExistencia(string ruta)
		{
			if (File.Exists(ruta))
				return true;
			else
				return false;
		}

		/// <summary>
		/// crea el archivo en la ruta indicada
		/// </summary>
		public static bool Crear(string ruta)
		{
			if (!File.Exists(ruta))
			{
				FileStream fs = File.Create(ruta);
				fs.Close();
			}
			return true;
		}


		/// <summary>
		/// mueve un archivo existente
		/// </summary>
		public static bool Mover(string ruta, string ruta_destino, string archivo_destino)
		{
			if (ValidarExistencia(ruta))
			{
				ruta_destino = Cl_Directorio.CrearDirectorio(ruta_destino) + archivo_destino;

				//mueve el archivo de ubicaciòn
				FileInfo file = new FileInfo(ruta);
				file.MoveTo(ruta_destino);
				return true;
			}
			else
				return false;
		}


		/// <summary>
		/// borra un archivo existente
		/// </summary>
		public static bool Borrar(string ruta)
		{
			if (ValidarExistencia(ruta))
			{
				//borra el archivo indicado
				FileInfo file = new FileInfo(ruta);
				file.Delete();
				return true;
			}
			else
				return false;
		}


	}
}
