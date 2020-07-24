using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Funciones
{
	public class Cl_Funciones
	{
		public static string EjecutaInstruccion(string PStrSql, byte PbytMensaje, string conexion_sql)
		{
			Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(conexion_sql);
			Cl_Version.EstablecerConfiguracionRegional();
			string Ejecuta;

			try
			{
				Ejecuta = Cmd.EjecutarSql(PStrSql);

				if (Ejecuta != "OK")
				{
					if (PbytMensaje == 1)
					{
						Ejecuta = Ejecuta + Environment.NewLine + Environment.NewLine + Environment.NewLine + PStrSql;
						throw new ApplicationException(Ejecuta);
					}
				}
				return Ejecuta;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex);
			}
		}


	}

}
