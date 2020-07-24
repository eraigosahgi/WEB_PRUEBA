using Microsoft.VisualBasic;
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
			if (Dato != null)
			{
				return Dato;
			}
			return DBNull.Value;
		}

		public static void ActualizaConsulta(string PStrConsulta, string PStrSQL, string conexion_sql)
		{
			if (PStrSQL != "")
			{
				// Strsql = "Drop View " & Pstrconsulta
				// Call Cl_Funciones.EjecutaInstruccion(Strsql, 0)

				if (ReemplazarVista(PStrConsulta, PStrSQL, conexion_sql) == false)
					CrearVista(PStrConsulta, PStrSQL, conexion_sql);
			}
		}

		public static bool ReemplazarVista(string PstrTabla, string pstrSQL, string conexion_sql)
		{
			string Strsql;
			bool ReemplazarVista = false;
			if (Strings.Left(PstrTabla, 1) == "~")
				return ReemplazarVista;

			if (Strings.UCase(Strings.Left(pstrSQL, 6)) != "SELECT")
				return ReemplazarVista;
			// PstrTabla = QuitaEspacios(PstrTabla)
			// pstrSQL = ReemplazaCaracter(pstrSQL, ";", " ")

			PstrTabla = PstrTabla;
			pstrSQL = pstrSQL;

			Strsql = "Alter View " + PstrTabla + Environment.NewLine;
			Strsql += "As" + Environment.NewLine;
			Strsql += pstrSQL + Environment.NewLine;
			if (Cl_Funciones.EjecutaInstruccion(Strsql, 0, conexion_sql) == "OK")
				ReemplazarVista = true;
			else
				ReemplazarVista = false;

			return ReemplazarVista;
		}


		public static bool CrearVista(string PstrTabla, string pstrSQL, string conexion_sql)
		{
			string Strsql;
			bool CrearVista = false;
			if (Strings.Left(PstrTabla, 1) == "~")
				return CrearVista;
			if (Strings.UCase(Strings.Left(pstrSQL, 6)) != "SELECT")
				return CrearVista;
			// PstrTabla = QuitaEspacios(PstrTabla)
			// pstrSQL = ReemplazaCaracter(pstrSQL, ";", " ")

			PstrTabla = PstrTabla;
			pstrSQL = pstrSQL;

			Strsql = "Create View " + PstrTabla + Environment.NewLine;
			Strsql += "As" + Environment.NewLine;
			Strsql += pstrSQL + Environment.NewLine;
			if (Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql) == "OK")
				CrearVista = true;
			else
				throw new ApplicationException(PstrTabla);

			return CrearVista;
		}



	}
}
