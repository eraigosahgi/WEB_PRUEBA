using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
	public class Ctrl_FuncionesBD : BaseObject<TblCalendarioAdm>
	{
		#region Constructores 
		public Ctrl_FuncionesBD(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		/// <summary>
		/// Genera el texto de un monto con la moneda
		/// </summary>
		/// <param name="valor">valor</param>
		/// <param name="moneda">título de la moneda</param>
		/// <returns>texto monto escrito</returns>
		public string MontoEscrito(decimal valor, string moneda)
		{
			string monto_escrito = string.Empty;
			
			try
			{
				string sql_script = "SELECT [dbo].[MontoEscrito](@Numero, @Moneda)";

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@Numero", valor),
					new SqlParameter("@Moneda", moneda)
				};
				
				monto_escrito = context.Database.SqlQuery<string>(sql_script, sql_parametros.ToArray()).Single();
				
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Format("Error al ejecutar el script: {0}", monto_escrito);
				
				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_NO_CONTROLADO, mensaje_adicional);
			}

			return monto_escrito;
		}


	}
}
