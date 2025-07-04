using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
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
	public class Ctrl_Conceptos : BaseObject<TblConceptosNom>
	{
		public class LiqConcepto
		{
			public string CodigoConceptoPpal { get; set; }
			public string CodigoConcepto { get; set; }
			public string DescripcionConcepto { get; set; }
		}


		#region Constructores

		public Ctrl_Conceptos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar

		public TblConceptosNom Insertar(TblConceptosNom objeto)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Completar(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdConcepto);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Actualiza un registro en base de datos
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblConceptosNom Actualizar(TblConceptosNom objeto)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdConcepto);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				//Pestaña General
				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.StrCodigoDian = objeto.StrCodigoDian;
				objeto_retorno.IntFormaLiquida = objeto.IntFormaLiquida;
				objeto_retorno.IntTipoConcepto = objeto.IntTipoConcepto;
				objeto_retorno.IntEstado = objeto.IntEstado;
				objeto_retorno.IntPeriodicidad = objeto.IntPeriodicidad;
				objeto_retorno.IntPrioridad = objeto.IntPrioridad;
				objeto_retorno.IntOperacionHoras = objeto.IntOperacionHoras;
				objeto_retorno.StrPeriodicidad = objeto.StrPeriodicidad;
				objeto_retorno.IntGrupo = objeto.IntGrupo;
				objeto_retorno.IntTipoAusentismo = objeto.IntTipoAusentismo;
				objeto_retorno.IntRestaHorasBase = objeto.IntRestaHorasBase;
				objeto_retorno.IntValor = objeto.IntValor;
				objeto_retorno.IntBase = objeto.IntBase;
				objeto_retorno.IntPorcentajeBase = objeto.IntPorcentajeBase;
				objeto_retorno.IntRecargo = objeto.IntRecargo;
				objeto_retorno.IntValorBase = objeto.IntValorBase;

				//Pestaña Base Acumulados
				objeto_retorno.IntOperacion = objeto.IntOperacion;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdConcepto);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		/// <summary>
		/// Elimina un registro de TblConceptosNom
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblConceptosNom Eliminar(Guid IdSeguridad)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_LiqConceptos ctrl_liq_conceptos = new Ctrl_LiqConceptos(autenticacion);
				List<TblLiqConceptos> lista_actual = ctrl_liq_conceptos.ConsultarPorConcepto(objeto_retorno.StrIdConcepto);

				foreach (var item in lista_actual)
				{
					try
					{
						ctrl_liq_conceptos.Eliminar(item);
					}
					catch (Exception)
					{
					}
				}

				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (IdSeguridad != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene la lista de conceptos
		/// </summary>
		/// <returns></returns>
		public List<TblConceptosNom> Consultar()
		{
			try
			{
				var datos = (from item in context.TblConceptosNom
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNom Consultar(string StrIdConcepto)
		{
			try
			{
				var datos = (from item in context.TblConceptosNom
							 where item.StrIdConcepto.Equals(StrIdConcepto)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNom Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblConceptosNom
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public List<List<LiqConcepto>> ConsultarListas(string StrConceptoPPal)
		{
			try
			{
				List<List<LiqConcepto>> listas_retorno = new List<List<LiqConcepto>>();

				//Obtener Lista Destino
				List<LiqConcepto> lista_destino = (from item in context.TblLiqConceptos
												   join concepto_ppal in context.TblConceptosNom on item.StrConceptoLiq equals concepto_ppal.StrIdConcepto
												   where item.StrConceptoPPal.Equals(StrConceptoPPal)
												   select new LiqConcepto
												   {
													   CodigoConceptoPpal = item.StrConceptoPPal,
													   CodigoConcepto = item.StrConceptoLiq,
													   DescripcionConcepto = concepto_ppal.StrDescripcion,
												   }).ToList();

				if (lista_destino != null)
					listas_retorno.Add(lista_destino);

				List<LiqConcepto> lista_conceptos = (from item in context.TblConceptosNom
													 select new LiqConcepto
													 {
														 CodigoConceptoPpal = StrConceptoPPal,
														 CodigoConcepto = item.StrIdConcepto,
														 DescripcionConcepto = item.StrDescripcion,
													 }).ToList();

				List<LiqConcepto> lista_origen = lista_conceptos.Where(p => lista_destino.All(p2 => p2.CodigoConcepto != p.CodigoConcepto)).ToList();


				if (lista_origen != null)
					listas_retorno.Add(lista_origen);

				return listas_retorno;

			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene la lista de conceptos de nómina
		/// </summary>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
		{
			try
			{
				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;
				try
				{
					resultado = DataSourceLoader.Load(context.TblConceptosNom, loadOptions);

					return resultado;
				}
				catch (Exception ex)
				{
					throw new ApplicationException(ex.Message);
				}
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

		#region Completar

		private TblConceptosNom Completar(TblConceptosNom objeto)
		{
			//Pestaña General
			objeto.StrGrupoUGPP = "0";
			objeto.StrUnidad = "Und";
			objeto.StrConceptoDed = "0";
			objeto.StrProducto = (string.IsNullOrEmpty(objeto.StrProducto)) ? "0" : objeto.StrProducto;

			//Pestaña Base Acumulados
			objeto.IntPorBaseParaFiscales = 100;

			return objeto;
		}

		#endregion

		/// <summary>
		/// Carga los conceptos por defecto
		/// </summary>
		public void CargarDefecto()
		{

			try
			{

				string sql_script = "";

				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'0', N'GENERAL', CAST(0.00000 AS Numeric(17, 5)), 1, 0, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(0.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'0bd21089-5ef3-46cb-98b9-708918fa9c42', N'Anticipo')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}

				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'01', N'Salario Básico', CAST(0.00000 AS Numeric(17, 5)), 1, 1, 1, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 1, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'91efee23-801f-4afd-9690-7dfcccb51cbd', N'Basico')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}

				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'02', N'Auxilio de Transporte', CAST(0.00000 AS Numeric(17, 5)), 1, 1, 10, 0, CAST(106454.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 1817052, 0, 0, 0, N'0', 0, 2, N'Und', N'0', 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Mensual', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'9150765f-172c-4d64-a6f9-08937895712e', N'AuxilioTransporte')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'03', N'Apoyo de Sostenimiento', CAST(0.00000 AS Numeric(17, 5)), 1, 1, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'519c151f-9a18-4448-8a93-f4986647c6c1', N'ApoyoSost')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'04', N'Aporte Salud', CAST(0.04000 AS Numeric(17, 5)), 2, 0, 3, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 11, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'26d5c18f-7d9b-493f-865f-f7298ba800b3', N'Salud')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'05', N'Aporte Pensión', CAST(0.04000 AS Numeric(17, 5)), 2, 0, 3, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 12, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'13c34f4e-2f85-4ff1-91fb-2afc1fa2f8a5', N'FondoPension')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'06', N'Hora extra diurna', CAST(0.25000 AS Numeric(17, 5)), 1, 1, 4, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 2, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'e4a77f5d-8ba5-4557-9f3a-a0b09c760a2f', N'HED')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'07', N'Hora extra nocturna', CAST(0.75000 AS Numeric(17, 5)), 1, 1, 4, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 2, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'2666c3eb-2680-4b06-af98-3ab712e2028a', N'HEN')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'08', N'Horas extras dominicales y festivas diurnas', CAST(1.00000 AS Numeric(17, 5)), 1, 1, 4, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 2, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'9909bd92-3955-4499-bed1-1fca3c339aa3', N'HEDDF')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'09', N'Horas extras dominicales y festivas nocturas', CAST(1.50000 AS Numeric(17, 5)), 1, 1, 4, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 2, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'b20abe64-b752-4990-8df6-555f903750bc', N'HENDF')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'11', N'Incapacidad general', CAST(0.00000 AS Numeric(17, 5)), 1, 1, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 1, N'0', 0, 0, N'Und', N'0', 0, 1, 0, -1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'46cebc47-f89b-4b4e-85eb-24aef7f00657', N'IncapacidadC')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'12', N'Préstamo', CAST(0.00000 AS Numeric(17, 5)), 2, 0, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 19, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'e1b570f6-5277-4cc8-a20a-6c07e37fadd7', N'Deuda')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'13', N'Vacaciones', CAST(0.00000 AS Numeric(17, 5)), 1, 1, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 1, N'0', 0, 0, N'Und', N'0', 0, 1, 0, -1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'fdab9c66-eaa9-478e-962b-844f3459e9b3', N'VacacionesComunes')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'14', N'Vacaciones compensadas', CAST(0.00000 AS Numeric(17, 5)), 1, 1, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'bfea9c5f-e2c9-4adb-9639-6119cfb87f4e', N'VacacionesCompensadas')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'15', N'Prima', CAST(0.00000 AS Numeric(17, 5)), 1, 0, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 6, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'effb9a50-667e-484c-80b3-ce74941cf4fa', N'Prima')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT [dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'16', N'Cesantías', CAST(0.00000 AS Numeric(17, 5)), 1, 0, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 6, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'59011c28-65fb-4a8a-b5ea-b3ab6755dcab', N'Cesantias')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}
				try
				{
					sql_script = @"INSERT[dbo].[TblConceptosNom] ([StrIdConcepto], [StrDescripcion], [IntRecargo], [IntTipoConcepto], [IntOperacion], [IntFormaLiquida], [IntValorBase], [IntValor], [IntRecargoFestivo], [IntBase], [IntCtaCte], [IntControlSaldo], [IntRestaHorasBase], [StrConceptoDed], [IntPrioridad], [IntPeriodicidad], [StrUnidad], [StrGrupoUGPP], [IntLiquidaPorEmpleado], [IntGrupo], [IntTipoAusentismo], [IntOperacionHoras], [IntEstado], [IntHaceBase1], [IntHaceBase2], [IntHaceBase3], [IntHaceBase4], [IntHaceBase5], [IntHaceBase6], [IntHaceBase7], [IntHaceBase8], [IntHaceBase9], [IntHaceBase10], [IntHaceBase11], [IntHaceBaseH1], [IntHaceBaseH2], [IntHaceBaseH3], [IntHaceBaseH4], [IntHaceBaseH5], [IntHaceBaseH6], [IntHaceBaseH7], [IntHaceBaseH8], [IntHaceBaseH9], [IntHaceBaseH10], [IntHaceBaseH11], [IntHaceBaseFestivos], [IntHaceBaseOtrosIBC], [StrPeriodicidad], [StrDescripcionPago], [StrBeneficiarioPago], [IntPorcentajeBase], [IntPorBaseParaFiscales], [IdSeguridad], [StrCodigoDian]) VALUES (N'17', N'Intereses de cesantías', CAST(0.00000 AS Numeric(17, 5)), 1, 0, 5, 0, CAST(0.00000 AS Numeric(17, 5)), CAST(0.00000 AS Numeric(17, 5)), 0, 0, 0, 0, N'0', 0, 0, N'Und', N'0', 0, 6, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, N'Quincenal', NULL, NULL, CAST(1.00000 AS Numeric(17, 5)), CAST(1.00000 AS Numeric(17, 5)), N'ec789a2e-e617-4e63-ab94-d75986fabc0b', N'PagoIntereses')";
					context.Database.ExecuteSqlCommand(sql_script);
				}
				catch (Exception)
				{
				}



			}
			catch (Exception e)
			{

			}


		}


        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los conceptos de nónima según filtros
        /// </summary>
        /// <param name="codigo_concepto">codigo_concepto</param>
        /// <param name="codigo_grupo">codigo_grupo</param>
        /// <param name="tipo">tipo</param>
        /// <returns>Los conceptos de nónima según filtros</returns>
        public List<TblConceptosNom> ObtenerConceptos(string codigo_concepto, string codigo_grupo, string tipo)
        {
            try
            {
                short new_codigo_grupo = 0;
                short new_tipo= 0;

                short.TryParse(codigo_grupo, out new_codigo_grupo);
                short.TryParse(tipo, out new_tipo);

                var _conceptos = (from concepto in context.TblConceptosNom
                                 where (concepto.StrIdConcepto.Equals(codigo_concepto) || codigo_concepto.Equals("*"))
                                    && (concepto.IntGrupo == new_codigo_grupo || codigo_grupo.Equals("*"))
                                    && (concepto.IntTipoConcepto == new_tipo || tipo.Equals("*"))
                                 select concepto).ToList();

                return _conceptos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia de un concepto
        /// </summary>
        /// <param name="StrIdConcepto">StrIdConcepto</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaConcepto(string StrIdConcepto)
        {
            if (string.IsNullOrEmpty(StrIdConcepto))
                throw new ApplicationException("No se encontró el código del tercero.");

            var sucursales_empleados = Consultar(StrIdConcepto);

            if (sucursales_empleados != null)
                return true;
            else
                throw new ApplicationException("El Concepto no existe o no está activo.");
        }

        #endregion

        #endregion

    }
}
