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
			Ctrl_Registro _reg = new Ctrl_Registro(authentication);

			TblRegistro registro = _reg.Consultar().FirstOrDefault();

			int Version = Convert.ToInt32(registro.IntVersionBd);

			///Cambio de version
			if (Version <= 2023110)
			{
				string sql = HGIDataMigraciones.Version2023110.GetScript_2023110();
				if (!string.IsNullOrEmpty(sql))
				{
					_reg.EjcutarMigracion(sql, "2023110");
				}
			}
			//Rev1
			if (Version <= 2023111)
			{
				string sql = HGIDataMigraciones.Version2023110.GetScript_2023111();
				if (!string.IsNullOrEmpty(sql))
				{
					_reg.EjcutarMigracion(sql, "2023111");
				}
			}

			

		}
	}
}
