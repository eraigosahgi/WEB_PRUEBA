using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Configuracion
{
	public class Ctrl_LiqConceptos : BaseObject<TblLiqConceptos>
	{

		#region Constructores
		public Ctrl_LiqConceptos(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		public TblLiqConceptos Insertar(TblLiqConceptos objeto)
		{
			TblLiqConceptos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();
				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}' - '{1}'", objeto.StrConceptoPPal, objeto.StrConceptoLiq);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Actualizar

		public List<TblLiqConceptos> Actualizar(string codigo_concepto_ppal, List<TblLiqConceptos> lista_liq_conceptos)
		{
			List<TblLiqConceptos> objeto_retorno = null;

			try
			{
				if (lista_liq_conceptos == null)
					throw new ApplicationException("No se encontraron datos.");

				List<TblLiqConceptos> lista_actual = ConsultarPorConcepto(codigo_concepto_ppal);

				context.Database.BeginTransaction();

				foreach (var item in lista_actual)
				{
					try
					{
						Eliminar(item);
					}
					catch (Exception)
					{
					}
				}

				foreach (var item in lista_liq_conceptos)
				{
					try
					{
						Insertar(item);
					}
					catch (Exception e)
					{
						context.Database.CurrentTransaction.Rollback();
						throw new ApplicationException("Impuesto Duplicado");
					}
				}

				context.Database.CurrentTransaction.Commit();
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				var error = e.Message;

				if (error == "Impuesto Duplicado")
				{
					throw new ApplicationException("Impuesto Duplicado");
				}
				else
				{
					if (lista_liq_conceptos != null)
						mensaje_adicional = string.Format("Código '{0}'", codigo_concepto_ppal);

					throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
				}
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		public TblLiqConceptos Eliminar(TblLiqConceptos objeto)
		{
			TblLiqConceptos objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}' - '{1}'", objeto.StrConceptoPPal, objeto.StrConceptoLiq);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		public List<TblLiqConceptos> ConsultarPorConcepto(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblLiqConceptos
						 where item.StrConceptoPPal.Equals(codigo)
						 select item).ToList();

			return datos;
		}

		#endregion

	}
}
