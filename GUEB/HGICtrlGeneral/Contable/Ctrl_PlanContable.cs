using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGIData.Objetos;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using Newtonsoft.Json.Linq;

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

            if (modo_contable == 0)
            {
                // consultar el plan de cuentas PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar();

                foreach (var item in datos)
                {
                    PlanContable cuenta = Convertir(item, modo_contable);
                    if (cuenta_movimiento == true)
                    {
                        bool movimiento = ValidarCuenta(cuenta.IdCuenta, modo_contable, datos, null, false);
                        if (movimiento == true)
                            cuenta.CuentaMovimiento = true;
                    }
                    lista_respuesta.Add(cuenta);

                }
            }
            else
            {
                // consultar el plan de cuentas NIIF
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar();

                foreach (var item in datos)
                {
                    PlanContable cuenta = Convertir(item, modo_contable);
                    if (cuenta_movimiento == true)
                    {
                        bool movimiento = ValidarCuenta(cuenta.IdCuenta, modo_contable, null, datos, false);
                        if (movimiento == true)
                            cuenta.CuentaMovimiento = true;
                    }
                    lista_respuesta.Add(cuenta);
                }
            }

            return lista_respuesta;
        }

        public PlanContable ConsultarCuenta(string id_cuenta, int modo_contable, bool cuenta_movimiento)
        {
            PlanContable respuesta = new PlanContable();

            if (modo_contable == 0)
            {
                // consultar el plan de cuentas PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar();

                var item = _pcga.Consultar(id_cuenta);

                PlanContable cuenta = Convertir(item, modo_contable);

                bool movimiento = ValidarCuenta(id_cuenta, modo_contable, datos, null, false);
                cuenta.CuentaMovimiento = movimiento;
                respuesta = cuenta;


            }
            else
            {
                // consultar el plan de cuentas NIIF
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar();

                var item = _niif.Consultar(id_cuenta);

                PlanContable cuenta = Convertir(item, modo_contable);

                bool movimiento = ValidarCuenta(id_cuenta, modo_contable, null, datos, false);
                cuenta.CuentaMovimiento = movimiento;
                respuesta = cuenta;


            }

            return respuesta;
        }

        public PlanContable ConsultarCuentaEliminar(string id_cuenta, int modo_contable)
        {
            PlanContable respuesta = new PlanContable();

            if (modo_contable == 0)
            {
                // consultar el plan de cuentas PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar();

                var item = _pcga.Consultar(id_cuenta);

                PlanContable cuenta = Convertir(item, modo_contable);

                bool movimiento = ValidarCuentaEliminar(id_cuenta, modo_contable, datos, null);
                cuenta.CuentaMovimiento = movimiento;
                respuesta = cuenta;


            }
            else
            {
                // consultar el plan de cuentas NIIF
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar();

                var item = _niif.Consultar(id_cuenta);

                PlanContable cuenta = Convertir(item, modo_contable);

                bool movimiento = ValidarCuentaEliminar(id_cuenta, modo_contable, null, datos);
                cuenta.CuentaMovimiento = movimiento;
                respuesta = cuenta;


            }

            return respuesta;
        }

        public PlanContable ConsultarCuentaMovimiento(string id_cuenta, int modo_contable, bool cuenta_movimiento)
        {
            PlanContable respuesta = new PlanContable();

            if (modo_contable == 0)
            {
                // consultar el plan de cuentas PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar();

                var item = _pcga.Consultar(id_cuenta);

                PlanContable cuenta = Convertir(item, modo_contable);

                bool movimiento = ValidarCuenta(id_cuenta, modo_contable, datos, null, true);
                cuenta.CuentaMovimiento = movimiento;
                respuesta = cuenta;


            }
            else
            {
                // consultar el plan de cuentas NIIF
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar();

                var item = _niif.Consultar(id_cuenta);

                PlanContable cuenta = Convertir(item, modo_contable);

                bool movimiento = ValidarCuenta(id_cuenta, modo_contable, null, datos, true);
                cuenta.CuentaMovimiento = movimiento;
                respuesta = cuenta;


            }

            return respuesta;
        }

        /// <summary>
		/// Obtiene la lista de Cuentas PCGA para DevExpress.
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }
                combinedFilter.Add(customFilter);
                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblPlanContablePCGA, loadOptions);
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
                // consultar la cuenta en PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar(codigo_cuenta);

                respuesta = Convertir(datos, modo_contable);
            }
            else
            {
                // consultar la cuenta en NIIF
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar(codigo_cuenta);

                respuesta = Convertir(datos, modo_contable);
            }

            return respuesta;
        }

        /// <summary>
        /// Obtiene todos los datos de una cuenta Equivalente
        /// </summary>
        /// <param name="codigo_cuenta"></param>
        /// <param name="modo_contable">Modo contable: 0 - PCGA, 1 - NIIF</param>
        /// <returns>objetos</returns>
        public PlanContable ConsultarEQ(string codigo_cuenta, int modo_contable)
        {

            PlanContable respuesta = new PlanContable();

            if (modo_contable == 1)
            {
                // consultar la cuenta en PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar(codigo_cuenta);

                respuesta = Convertir(datos, modo_contable);
            }
            else
            {
                // consultar la cuenta en NIIF
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar(codigo_cuenta);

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
                // consultar la cuenta en PCGA
                Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                var datos = _pcga.Consultar(id_seguridad);

                respuesta = Convertir(datos, modo_contable);
            }
            else
            {
                // consultar la cuenta en NIIF por id seguridad
                Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                var datos = _niif.Consultar(id_seguridad);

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
        public bool ValidarCuenta(string codigo_cuenta, int modo_contable, List<TblPlanContablePCGA> pcga, List<TblPlanContableNIIF> niif, bool genera_excepcion)
        {
            int longitud = 0;

            try
            {
                if (codigo_cuenta == null)
                    throw new ApplicationException("No se encontraron datos");

                if (codigo_cuenta.Equals("0"))
                    return true;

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

                    if (plan_contable.Where(x => x.IdCuenta.StartsWith(codigo_cuenta)).Count() > 1)
                        throw new ApplicationException("La cuenta no está en el nivel de detalle");

                    if (plan_contable.Where(x => x.IdCuenta.StartsWith(codigo_cuenta) && x.Estado == 1).Count() > 1)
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

                        if (pcga.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta)).Count() > 1)
                            throw new ApplicationException("La cuenta no está en el nivel de detalle");

                        if (pcga.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta) && x.IntEstado == 1).Count() > 1)
                            throw new ApplicationException("La cuenta no está en el nivel de detalle");

                        string cuenta_superior = codigo_cuenta.Substring(0, (longitud - 2));

                        if (pcga.Where(x => x.StrIdCuenta.Equals(cuenta_superior) && x.IntEstado == 1).Count() == 0)
                            throw new ApplicationException("la Cuenta de nivel superior no existe");
                    }
                    else
                    {
                        if (niif.Where(x => x.StrIdCuenta.Equals(codigo_cuenta)).Count() == 0)
                            throw new ApplicationException("La cuenta no es valida");

                        if (niif.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta)).Count() > 1)
                            throw new ApplicationException("La cuenta no está en el nivel de detalle");

                        if (niif.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta) && x.IntEstado == 1).Count() > 1)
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
                    throw new ApplicationException(e.Message, e.InnerException);
                }
                else
                {
                    return false;
                }

            }

            return true;

        }

        /// <summary>
        /// Valida la cuenta segun las condiciones.
        /// </summary>
        /// <param name="codigo_cuenta"></param>
        /// <param name="modo_contable">Modo contable: 0 - PCGA, 1 - NIIF</param>
        /// <returns></returns>
        public bool ValidarCuentaEliminar(string codigo_cuenta, int modo_contable, List<TblPlanContablePCGA> pcga, List<TblPlanContableNIIF> niif)
        {
            try
            {
                if (codigo_cuenta == null)
                    throw new ApplicationException("No se encontraron datos");

                //Hace la validacion segun el modo para identificar que sea una cuenta en la que se pueda registrar movimiento
                if (modo_contable == 0)
                {
                    if (pcga.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta)).Count() > 1)
                        throw new ApplicationException("La cuenta no está en el nivel de detalle");

                    if (pcga.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta) && x.IntEstado == 1).Count() > 1)
                        throw new ApplicationException("La cuenta no está en el nivel de detalle");
                }
                else
                {
                    if (niif.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta)).Count() > 1)
                        throw new ApplicationException("La cuenta no está en el nivel de detalle");

                    if (niif.Where(x => x.StrIdCuenta.StartsWith(codigo_cuenta) && x.IntEstado == 1).Count() > 1)
                        throw new ApplicationException("La cuenta no está en el nivel de detalle");
                }
            }
            catch (Exception e)
            {
                return false;
            }

            return true;

        }
        /// <summary>
        /// Convierte TblPlanContablePCGA o TblPlanContableNIIF a objeto PlanContable
        /// </summary>
        /// <param name="plan_contable"></param>
        /// <param name="modo_operacion"></param>
        /// <returns></returns>
        public PlanContable Convertir(dynamic plan_contable, int modo_operacion)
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
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        /// <summary>
        /// Convierte TblPlanContablePCGA o TblPlanContableNIIF a objeto PlanContable
        /// </summary>
        /// <param name="plan_contable"></param>
        /// <returns></returns>
        public dynamic ConvertirTbl(PlanContable plan_contable)
        {

            var objeto = (dynamic)null;

            try
            {
                if (plan_contable == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (plan_contable.Modo == 0)
                {
                    TblPlanContablePCGA pcga = new TblPlanContablePCGA();
                    objeto = pcga;
                }
                else
                {
                    TblPlanContableNIIF niif = new TblPlanContableNIIF();
                    objeto = niif;
                }


                objeto.StrIdCuenta = plan_contable.IdCuenta;
                objeto.StrDescripcion = plan_contable.Descripcion;
                objeto.IntTercero = (short)plan_contable.Tercero;
                objeto.IntSaldoTercero = (short)plan_contable.SaldoTercero;
                objeto.IntTercero2 = (short)plan_contable.Tercero2;
                objeto.IntSaldoTercero2 = (short)plan_contable.SaldoTercero2;
                objeto.IntReferencia = (short)plan_contable.Referencia;
                objeto.IntSaldoRef = (short)plan_contable.SaldoRef;
                objeto.IntSucursal = (short)plan_contable.Sucursal;
                objeto.IntSubCCosto = (short)plan_contable.SubCCosto;
                objeto.IntCCosto = (short)plan_contable.CCosto;
                objeto.IntActivoFijo = (short)plan_contable.ActivoFijo;
                objeto.IntBase = (short)plan_contable.Base;
                objeto.IntPorcentaje = (decimal)plan_contable.Porcentaje;
                objeto.IntBase2 = (short)plan_contable.Base2;
                objeto.IntEstado = (short)plan_contable.Estado;
                objeto.StrCuentaEQ = plan_contable.CuentaEQ;
                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;


            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public PlanContable Insertar(PlanContable objeto)
        {
            PlanContable objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(objeto.IdCuenta))
                    throw new ApplicationException("Cuenta Invalida");

                if (objeto.Modo == 0)
                {
                    TblPlanContablePCGA tbl_pcga = ConvertirTbl(objeto);

                    // insertar la cuenta en PCGA
                    Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                    _pcga.Insertar(tbl_pcga);

                    objeto_retorno = objeto;
                }
                else
                {
                    TblPlanContableNIIF tbl_niif = ConvertirTbl(objeto);

                    // insertar la cuenta en NIIF
                    Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                    _niif.Insertar(tbl_niif);

                    objeto_retorno = objeto;
                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public PlanContable Eliminar(PlanContable objeto)
        {
            PlanContable objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.Modo == 0)
                {
                    TblPlanContablePCGA tbl_pcga = ConvertirTbl(objeto);

                    // insertar la cuenta en PCGA
                    Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                    _pcga.Eliminar(tbl_pcga);
                    objeto_retorno = objeto;

                }
                else
                {
                    TblPlanContableNIIF tbl_niif = ConvertirTbl(objeto);

                    // insertar la cuenta en NIIF
                    Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                    _niif.Eliminar(tbl_niif);

                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public PlanContable Actualizar(PlanContable objeto)
        {
            PlanContable objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                var modo_contable = autenticacion.App_Parametros.UsuarioModoContable;

                objeto_retorno = Consultar(objeto.IdCuenta, modo_contable);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.Descripcion = objeto.Descripcion;
                objeto_retorno.Tercero = objeto.Tercero;
                objeto_retorno.Tercero2 = objeto.Tercero2;
                objeto_retorno.Referencia = objeto.Referencia;
                objeto_retorno.SaldoTercero = objeto.SaldoTercero;
                objeto_retorno.SaldoTercero2 = objeto.SaldoTercero2;
                objeto_retorno.SaldoRef = objeto.SaldoRef;
                objeto_retorno.Base = objeto.Base;
                objeto_retorno.Porcentaje = objeto.Porcentaje;
                objeto_retorno.CuentaEQ = objeto.CuentaEQ;
                objeto_retorno.Estado = objeto.Estado;
                objeto_retorno.ActivoFijo = objeto.ActivoFijo;
                objeto_retorno.Modo = modo_contable;

                if (modo_contable == 0)
                {
                    TblPlanContablePCGA tbl_pcga = ConvertirTbl(objeto_retorno);

                    // insertar la cuenta en PCGA
                    Ctrl_PlanContable_PCGA _pcga = new Ctrl_PlanContable_PCGA(this.autenticacion);
                    _pcga.Actualizar(tbl_pcga);

                }
                else if (modo_contable == 1)
                {
                    TblPlanContableNIIF tbl_niif = ConvertirTbl(objeto_retorno);

                    // insertar la cuenta en NIIF
                    Ctrl_PlanContable_NIIF _niif = new Ctrl_PlanContable_NIIF(this.autenticacion);
                    _niif.Actualizar(tbl_niif);

                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cuenta PCGA con el código y el estado 
        /// </summary>
        /// <param name="cuentaPCGA">cuentaPCGA</param>
        /// <param name="estado">estado</param>
        /// <returns>Cuenta PCGA con el código y el estado</returns>
        TblPlanContablePCGA ConsultarPCGA(string cuentaPCGA, short estado)
        {
            try
            {
                TblPlanContablePCGA datos = (from item in context.TblPlanContablePCGA
                                             where (item.StrIdCuenta.Equals(cuentaPCGA) || cuentaPCGA.Equals("*"))
                                                     && item.IntEstado == estado                             
                                                 select item).FirstOrDefault();

                return datos;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException("Error al consultar el detalle del documento.", excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cuenta NIIF con el código y el estado 
        /// </summary>
        /// <param name="cuentaNIIF">cuentaNIIF</param>
        /// <param name="estado">estado</param>
        /// <returns>Cuenta NIIF con el código y el estado</returns>
        TblPlanContableNIIF ConsultarNIIF(string cuentaNIIF, short estado)
        {
            try
            {
                TblPlanContableNIIF datos = (from item in context.TblPlanContableNIIF
                                             where (item.StrIdCuenta.Equals(cuentaNIIF) || cuentaNIIF.Equals("*"))
                                                     && item.IntEstado == estado
                                             select item).FirstOrDefault();

                return datos;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException("Error al consultar el detalle del documento.", excepcion);
            }
        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida si la cuenta PCGA esta con el estado 1
        /// </summary>
        /// <param name="cuentaPCGA">cuentaPCGA</param>
        /// <param name="estado">estado</param>
        /// <returns>Cuenta PCGA esta con el estado 1</returns>
        public TblPlanContablePCGA ValidarExistenciaPCGA(string cuentaPCGA, short estado)
        {
            try
            {
                if (string.IsNullOrEmpty(cuentaPCGA))
                throw new ApplicationException("No se encontró la cuenta cuentaPCGA.");

            TblPlanContablePCGA validacion_cuentaPCGA = ConsultarPCGA(cuentaPCGA, estado);

            if (validacion_cuentaPCGA.IntEstado != 1)
                throw new ApplicationException("No se encontró el estado.");

            return validacion_cuentaPCGA;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException("Error al consultar el detalle del documento.", excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida si la cuenta NIIF esta con el estado 1
        /// </summary>
        /// <param name="cuentaNIIF">cuentaNIIF</param>
        /// <param name="estado">estado</param>
        /// <returns>Cuenta NIIF esta con el estado 1</returns>
        public TblPlanContableNIIF ValidarExistenciaNIIF(string cuentaNIIF, short estado)
        {
            try
            {
                if (string.IsNullOrEmpty(cuentaNIIF))
                    throw new ApplicationException("No se encontró la cuenta cuentaPCGA.");

                TblPlanContableNIIF validacion_cuentaNIIF = ConsultarNIIF(cuentaNIIF, estado);

                if (validacion_cuentaNIIF.IntEstado != 1)
                    throw new ApplicationException("No se encontró el estado.");

                return validacion_cuentaNIIF;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException("Error al consultar el detalle del documento.", excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida que la cuenta PCGA sea de nivel detalle
        /// </summary>
        /// <param name="numero_cuenta">numero_cuenta</param>
        /// <returns>Indica si es cuenta de nivel detalle (true) o no (false)</returns>
        //public bool ValidarNivelDetalle(string numero_cuenta)
        //{
        //    try
        //    {
        //        if (numero_cuenta.Equals("0") || numero_cuenta.Equals("="))
        //            return true;
        //        else if (string.IsNullOrWhiteSpace(numero_cuenta))
        //            return false;
        //        else if (numero_cuenta.Length == 1)
        //            return false;

        //        var cuenta = from pcga in this.context.QryPlanContableNDPCGA
        //                     where pcga.Cuenta.Equals(numero_cuenta)
        //                     select pcga;

        //        if (cuenta.Any())
        //            return false;
        //        else
        //            return true;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }
        //}
        
        #endregion

        #endregion
    }
}
