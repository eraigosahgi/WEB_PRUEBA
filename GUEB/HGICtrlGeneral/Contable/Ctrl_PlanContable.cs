using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGIData.Objetos;

namespace HGICtrlGeneral.Contable
{
	public class Ctrl_PlanContable : BaseObject<TblPlanContablePCGA>
	{

		#region Constructores 

		public Ctrl_PlanContable(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// <param name="modo_contable">Modo contable: 0 - PCGA, 1 - NIIF</param>
		/// <returns>objetos</returns>
		public List<PlanContable> Consultar(int modo_contable, bool cuenta_movimiento)
		{
			List<PlanContable> lista_respuesta = new List<PlanContable>();
			bool movimiento = false;

			if (modo_contable == 0)
			{
				var datos = (from item in context.TblPlanContablePCGA
							 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 select item).ToList();

				foreach (var item in datos)
				{
					PlanContable cuenta = Convertir(item, modo_contable,cuenta_movimiento);
					if (cuenta_movimiento == true)
					{
						movimiento = Validar_cuenta(cuenta.IdCuenta, modo_contable, datos, null, false);
						if (movimiento == true)
							lista_respuesta.Add(cuenta);
					}
					else
					{
						lista_respuesta.Add(cuenta);
					}
					
				}
			}
			else
			{
				var datos = (from item in context.TblPlanContableNIIF
							 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 select item).ToList();

				foreach (var item in datos)
				{
					PlanContable cuenta = Convertir(item, modo_contable,cuenta_movimiento);
					if (cuenta_movimiento == true)
					{
						movimiento = Validar_cuenta(cuenta.IdCuenta, modo_contable, null, datos, false);
						if (movimiento == true)
							lista_respuesta.Add(cuenta);
					}
					else
					{
						lista_respuesta.Add(cuenta);
					}
				}
			}

			return lista_respuesta;
		}

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <param name="codigo_cuenta"></param>
		/// <param name="modo_contable">Modo contable: 0 - PCGA, 1 - NIIF</param>
		/// <returns>objetos</returns>
		public PlanContable Consultar(string codigo_cuenta, int modo_contable)
		{

			PlanContable respuesta = new PlanContable();

			if (modo_contable == 0)
			{
				var datos = (from item in context.TblPlanContablePCGA
							 where item.StrIdCuenta.Equals(codigo_cuenta)
							 select item).FirstOrDefault();
				respuesta = Convertir(datos, modo_contable);
			}
			else
			{
				var datos = (from item in context.TblPlanContableNIIF
							 where item.StrIdCuenta.Equals(codigo_cuenta)
							 select item).FirstOrDefault();
				respuesta = Convertir(datos, modo_contable);
			}



			return respuesta;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <param name="modo_contable">Modo contable: 0 - PCGA, 1 - NIIF</param>
		/// <returns>objetos</returns>
		public PlanContable ConsultarPorCodigo(Guid id_seguridad, int modo_contable)
		{

			PlanContable respuesta = new PlanContable();

			if (modo_contable == 0)
			{
				var datos = (from item in context.TblPlanContablePCGA
							 where item.IdSeguridad == id_seguridad
							 select item).FirstOrDefault();
				respuesta = Convertir(datos, modo_contable);
			}
			else
			{
				var datos = (from item in context.TblPlanContableNIIF
							 where item.IdSeguridad == id_seguridad
							 select item).FirstOrDefault();
				respuesta = Convertir(datos, modo_contable);
			}

			return respuesta;
		}


		/// <summary>
		/// Valida la cuenta segun las condiciones.
		/// </summary>
		/// <param name="codigo_cuenta"></param>
		/// <param name="modo_contable">Modo contable: 0 - PCGA, 1 - NIIF</param>
		/// <returns></returns>
		public bool Validar_cuenta(string codigo_cuenta, int modo_contable, List<TblPlanContablePCGA> pcga, List<TblPlanContableNIIF> niif, bool genera_excepcion)
		{
			int longitud = 0;
			
			try
			{
				if (codigo_cuenta == null)
					throw new ApplicationException("No se encontraron datos");

				if (codigo_cuenta.Equals("0"))
					throw new ApplicationException("No se encontraron datos");

				longitud = codigo_cuenta.Length;

				if (Cl_Generales.NumeroPar(longitud) == false)
					throw new ApplicationException("El Número de Dígitos de la cuenta no es Válido");

				if (longitud < 2)
					throw new ApplicationException("El Número de Dígitos de la cuenta no es Válido");

				//Si no envian la lista de los planes de cuenta lo obtiene segun el modo
				if (pcga == null && niif == null)
				{
					List<PlanContable> plan_contable = Consultar(modo_contable, false);

					if (plan_contable.Where(x => x.IdCuenta.Equals(codigo_cuenta)).Count() == 0)
						throw new ApplicationException("La cuenta no es valida");

					if (plan_contable.Where(x => x.IdCuenta.Contains(codigo_cuenta)).Count() > 1)
						throw new ApplicationException("La cuenta no está en el nivel de detalle");

					if (plan_contable.Where(x => x.IdCuenta.Contains(codigo_cuenta) && x.Estado == 1).Count() > 1)
						throw new ApplicationException("La cuenta no está en el nivel de detalle");

					string cuenta_superior = codigo_cuenta.Substring(0, (longitud - 2));

					if (plan_contable.Where(x => x.IdCuenta.Equals(cuenta_superior) && x.Estado == 1).Count() == 0)
						throw new ApplicationException("la Cuenta de nivel superior no existe");
				}
				else
				{
					//Hace la validacion segun el modo para identificar que sea una cuenta en la que se pueda registrar movimiento
					if (modo_contable == 0)
					{
						if (pcga.Where(x => x.StrIdCuenta.Equals(codigo_cuenta)).Count() == 0)
							throw new ApplicationException("La cuenta no es valida");

						if (pcga.Where(x => x.StrIdCuenta.Contains(codigo_cuenta)).Count() > 1)
							throw new ApplicationException("La cuenta no está en el nivel de detalle");

						if (pcga.Where(x => x.StrIdCuenta.Contains(codigo_cuenta) && x.IntEstado == 1).Count() > 1)
							throw new ApplicationException("La cuenta no está en el nivel de detalle");

						string cuenta_superior = codigo_cuenta.Substring(0, (longitud - 2));

						if (pcga.Where(x => x.StrIdCuenta.Equals(cuenta_superior) && x.IntEstado == 1).Count() == 0)
							throw new ApplicationException("la Cuenta de nivel superior no existe");
					}
					else
					{
						if (niif.Where(x => x.StrIdCuenta.Equals(codigo_cuenta)).Count() == 0)
							throw new ApplicationException("La cuenta no es valida");

						if (niif.Where(x => x.StrIdCuenta.Contains(codigo_cuenta)).Count() > 1)
							throw new ApplicationException("La cuenta no está en el nivel de detalle");

						if (niif.Where(x => x.StrIdCuenta.Contains(codigo_cuenta) && x.IntEstado == 1).Count() > 1)
							throw new ApplicationException("La cuenta no está en el nivel de detalle");

						string cuenta_superior = codigo_cuenta.Substring(0, (longitud - 2));

						if (niif.Where(x => x.StrIdCuenta.Equals(cuenta_superior) && x.IntEstado == 1).Count() == 0)
							throw new ApplicationException("la Cuenta de nivel superior no existe");
					}

				}

				
			}
			catch (Exception e)
			{
				if (genera_excepcion == true)
				{
					ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, e.Message);
				}
				else
				{
					return false;
				}
				
			}

			return true;

		}

		/// <summary>
		/// Convierte TblPlanContablePCGA o TblPlanContableNIIF a objeto PlanContable
		/// </summary>
		/// <param name="plan_contable"></param>
		/// <param name="modo_operacion"></param>
		/// <returns></returns>
		public PlanContable Convertir(dynamic plan_contable, int modo_operacion, bool cuenta_movimiento = false)
		{

			PlanContable objeto = new PlanContable();

			try
			{
				if (plan_contable == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdCuenta = plan_contable.StrIdCuenta;
				objeto.Descripcion = plan_contable.StrDescripcion;
				objeto.Tercero = plan_contable.IntTercero;
				objeto.SaldoTercero = plan_contable.IntSaldoTercero;
				objeto.Tercero2 = plan_contable.IntTercero2;
				objeto.SaldoTercero2 = plan_contable.IntSaldoTercero2;
				objeto.Referencia = plan_contable.IntReferencia;
				objeto.SaldoRef = plan_contable.IntSaldoRef;
				objeto.Sucursal = plan_contable.IntSucursal;
				objeto.SubCCosto = plan_contable.IntSubCCosto;
				objeto.CCosto = plan_contable.IntCCosto;
				objeto.ActivoFijo = plan_contable.IntActivoFijo;
				objeto.Base = plan_contable.IntBase;
				objeto.Porcentaje = plan_contable.IntPorcentaje;
				objeto.Base2 = plan_contable.IntBase2;
				objeto.Estado = plan_contable.IntEstado;
				objeto.CuentaEQ = plan_contable.StrCuentaEQ;
				objeto.Modo = modo_operacion;

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Format("Se presentó inconsistencia convirtiendo el Plan contable. Detalle {0}", e.Message);

				if (objeto != null)
					mensaje_adicional = string.Format("Se presentó inconsistencia convirtiendo el Plan contable. Detalle con la cuenta {0} - {1}", objeto.IdCuenta, e.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}


	}
}
