using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIDataMigraciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public static class Migracion
	{
		/// <summary>
		/// Valida la version actual del cliente y hace las validaciones de los script para dejar al cliente en la ultima version
		/// </summary>
		/// <param name="authentication">ModeloAutenticacion</param>
		public static void ValidarCambios(ModeloAutenticacion authentication)
		{
			Ctrl_Registro ctrl_registro = new Ctrl_Registro(authentication);
			TblRegistro registro = ctrl_registro.Consultar().FirstOrDefault();

			int Version = Convert.ToInt32(registro.IntVersionBd);

			//Versión 2023.1 Rev1 (2023111)
			if (Version < 2023111)
			{
				string sql = Version2023110.GetScript_2023111();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023111");
				}
			}

			//Versión 2023.1 Rev2 (2023112)
			if (Version < 2023112)
			{
				string sql = Version2023110.GetScript_2023112();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023112");
				}
			}

			//Versión 2023.1 Rev6 (2023116)
			if (Version < 2023116)
			{
				string sql = Version2023110.GetScript_2023116();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023116");
				}
			}

			//Versión 2023.1 Rev7 (2023117)
			if (Version < 2023117)
			{
				string sql = Version2023110.GetScript_2023117();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023117");
				}
			}

			//Versión 2023.2 (2023210)
			if (Version < 2023210)
			{
				string sql = Version2023210.GetScript_2023210();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023210");
				}
			}

			//Versión 2023.2 Rev1(2023211)
			if (Version <= 2023211)
			{
				string sql = Version2023210.GetScript_2023211();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023211");
				}
			}

			//Versión 2023.2 Rev3(2023213)
			if (Version < 2023213)
			{
				string sql = Version2023210.GetScript_2023213();
				if (!string.IsNullOrEmpty(sql))
				{
					ctrl_registro.EjcutarMigracion(sql, "2023213");
				}
			}


		}
	}
}
