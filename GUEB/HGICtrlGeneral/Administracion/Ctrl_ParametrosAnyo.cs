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
	public class Ctrl_ParametrosAnyo : BaseObject<TblAnos>
	{
		public Ctrl_ParametrosAnyo(ModeloAutenticacion autenticacion) : base(autenticacion) { }


		#region Consultar

		/// <summary>
		/// Obtiene la lista de registros de año.
		/// </summary>
		/// <returns></returns>
		public List<TblAnos> Consultar()
		{
			try
			{
				var datos = (from item in context.TblAnos
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblAnos Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblAnos
						 where item.IntIdAno.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion


		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblAnos Insertar(TblAnos objeto)
		{
			TblAnos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion


		#region Actualizar

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblAnos Actualizar(TblAnos objeto, string codigo)
		{
			TblAnos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.IntIdAno.ToString();

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@Borrar", objeto.Borrar),
					new SqlParameter("@IntDiasCalendario",objeto.IntDiasCalendario),
					new SqlParameter("@IntIdAno", objeto.IntIdAno),
					new SqlParameter("@IntIpc1", objeto.IntIpc1),
					new SqlParameter("@IntPeriodosAdm", objeto.IntPeriodosAdm),
					new SqlParameter("@IntPeriodosCon", objeto.IntPeriodosCon),
					new SqlParameter("@IntPeriodosNom1", objeto.IntPeriodosNom1),
					new SqlParameter("@IntSalarioMinimo", objeto.IntSalarioMinimo),
					new SqlParameter("@IntSubTransporte", objeto.IntSubTransporte),
					new SqlParameter("@IntUvt", objeto.IntUvt),
					new SqlParameter("@IntValCC", objeto.IntValCC),
					new SqlParameter("@IntValEsap", objeto.IntValEsap),
					new SqlParameter("@IntValICBF", objeto.IntValICBF),
					new SqlParameter("@IntValMinE", objeto.IntValMinE),
					new SqlParameter("@IntValPension", objeto.IntValPension),
					new SqlParameter("@IntValPensionE", objeto.IntValPensionE),
					new SqlParameter("@IntValSalud", objeto.IntValSalud),
					new SqlParameter("@IntValSaludE", objeto.IntValSaludE),
					new SqlParameter("@IntValSena", objeto.IntValSena),
				};

				string cambio_codigo = (codigo != objeto.IntIdAno.ToString()) ? "IntIdAno = @IntIdAno, " : string.Empty;

				string sql_script = string.Format("UPDATE TblUnidades set {0}  Borrar = @Borrar, IntDiasCalendario = @IntDiasCalendario,IntIdAno = @IntIdAno,IntIpc1 = @IntIpc1,IntPeriodosAdm = @IntPeriodosAdm,	IntPeriodosCon = @IntPeriodosCon,	IntPeriodosNom1 = @IntPeriodosNom1,	IntSalarioMinimo = @IntSalarioMinimo,	IntSubTransporte = @IntSubTransporte,	IntUvt = @IntUvt,	IntValCC = @IntValCC,	IntValEsap = @IntValEsap,	IntValICBF = @IntValICBF,	IntValMinE = @IntValMinE,	IntValPension = @IntValPension,	IntValPensionE = @IntValPensionE,IntValSalud = @IntValSalud,	IntValSaludE = @IntValSaludE,	IntValSena = @IntValSena,	WHERE StrIdUnidad = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.IntIdAno.ToString());

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		#endregion


		#region Eliminar

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblAnos Eliminar(TblAnos objeto)
		{
			TblAnos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdAno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

	}
}
