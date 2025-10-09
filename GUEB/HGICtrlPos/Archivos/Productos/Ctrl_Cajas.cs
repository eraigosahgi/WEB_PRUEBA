using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlPos
{
    public class Ctrl_Cajas : BaseObject<TblCajas>
    {

        #region Constructores 

        public Ctrl_Cajas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblCajas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas Insertar(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.Intturno = 0;

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblCajas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas Actualizar(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno.IntEstado == false)
                {
                    objeto.IntEstado = false;
                }
                else
                {
                    objeto.IntEstado = true;
                }

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntActiva = objeto.IntActiva;
                objeto_retorno.IntTopeRetiro = objeto.IntTopeRetiro;
                objeto_retorno.IntValorTope = objeto.IntValorTope;
                objeto_retorno.IntPermiteCierreSaldo = objeto.IntPermiteCierreSaldo;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.StrPlacaCaja = objeto.StrPlacaCaja;
                objeto_retorno.StrUbicacionCaja = objeto.StrUbicacionCaja;
                objeto_retorno.StrTipoCaja = objeto.StrTipoCaja;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Actualiza registro existente en TblCajas al abrir caja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstado(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.IntEstado == true)
                    throw new ApplicationException("Caja ya se encuentra abierta");

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.DatFechaA = DateTime.Now;
                objeto_retorno.StrIdUsuarioA = objeto.StrIdUsuarioA;
                objeto_retorno.DatFechaC = objeto.DatFechaC;
                objeto_retorno.StrIdUsuarioC = objeto.StrIdUsuarioC;
                objeto_retorno.IntBase = objeto.IntBase;
                objeto_retorno.IntVentas = objeto.IntVentas;
                objeto_retorno.IntRecaudos = objeto.IntRecaudos;
                objeto_retorno.IntRetiros = objeto.IntRetiros;
                objeto_retorno.IntSaldo = objeto.IntSaldo;
                objeto_retorno.Intturno = objeto.Intturno;


                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualiza registro existente en TblCajas al cerrar caja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstadoC(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.IntEstado == false)
                    throw new ApplicationException("Caja ya se encuentra cerrada");

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.DatFechaC = DateTime.Now;
                objeto_retorno.StrIdUsuarioC = objeto.StrIdUsuarioC;
                objeto_retorno.IntBase = objeto.IntBase;
                objeto_retorno.IntVentas = objeto.IntVentas;
                objeto_retorno.IntRecaudos = objeto.IntRecaudos;
                objeto_retorno.IntRetiros = objeto.IntRetiros;
                objeto_retorno.IntSaldo = objeto.IntSaldo;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualiza registro existente en TblCajas al hacer un retiro parcial
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstadoR(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.IntBase = objeto.IntBase;
                objeto_retorno.IntVentas = objeto.IntVentas;
                objeto_retorno.IntRecaudos = objeto.IntRecaudos;
                objeto_retorno.IntRetiros = objeto.IntRetiros;
                objeto_retorno.IntSaldo = objeto.IntSaldo;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualiza registro existente en TblCajas al hacer una venta
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstadoV(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //objeto_retorno = Consultar(objeto.StrIdCaja);

                //if (objeto_retorno == null)
                //    throw new ApplicationException("Registro No encontrado.");

                //objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                //objeto_retorno.IntVentas = objeto.IntVentas;
                //objeto_retorno.IntSaldo = objeto_retorno.IntSaldo + objeto.IntVentas;

                objeto_retorno = this.Edit(objeto);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Eliminar
        /// <summary>
		/// Elimina un registro en TblCajas
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblCajas Eliminar(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblCajas> Consultar()
        {
            var datos = (from item in context.TblCajas
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblCajas, loadOptions);
                    return resultado;
                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>datos</returns>
        public TblCajas Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCajas
                         where item.StrIdCaja == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de cajas por usuario.
        /// </summary>
        /// <param name="Usuario">ID del usuario</param>
        /// <returns>Lista de cajas asignadas al usuario</returns>
        public List<TblCajas> ObtenerAsignado(string Usuario)
        {
            if (Usuario == null)
                throw new ApplicationException("Usuario no encontrado");

            var datos = (from item in context.TblCajas
                         join asignado in context.TblUsuariosCaja on item.StrIdCaja equals asignado.StrIdCaja
                         where asignado.strIdUsuario == Usuario
                         select item).ToList();

            return datos;
        }
        #endregion

        #region EstadoDeCaja
        public class VentaDto
        {
            public string Transaccion { get; set; }
            public int Documento { get; set; }
            public string Tercero { get; set; }
            public decimal Valor { get; set; }
        }

        public class RecaudoDto
        {
            public string TipoRecibo { get; set; }
            public string Recibo { get; set; }
            public string Tercero { get; set; }
            public decimal Valor { get; set; }
        }

        public class EgresoDto
        {
            public string TipoRecibo { get; set; }
            public string Recibo { get; set; }
            public string Tercero { get; set; }
            public decimal Valor { get; set; }
            public string TipoMovimiento { get; set; }
        }

        public class DevolucionDto
        {
            public string Transaccion { get; set; }
            public string Documento { get; set; }
            public string Tercero { get; set; }
            public decimal Valor { get; set; }
        }
        public class MovimientosDto
        {
            public decimal totalVentasGrupo { get; set; }
            public decimal totalBasesGrupo { get; set; }
            public decimal totalRecaudosGrupo { get; set; }
            public decimal totalEgresosGrupo { get; set; }
            public decimal totalDevolucionesGrupo { get; set; }
            public decimal totalesGrupo { get; set; }
            public List<VentaDto> Ventas { get; set; }
            public List<RecaudoDto> Recaudos { get; set; }
            public List<EgresoDto> Egresos { get; set; }
            public List<DevolucionDto> Devoluciones { get; set; }

			public void Reset()
			{
				Ventas = new List<VentaDto>(); ;
                Recaudos = new List<RecaudoDto>();
				Egresos = new List<EgresoDto>();
				Devoluciones = new List<DevolucionDto>();

				totalBasesGrupo = 0m;
				totalDevolucionesGrupo = 0m;
				totalEgresosGrupo = 0m;
				totalRecaudosGrupo = 0m;
				totalVentasGrupo = 0m;
				totalesGrupo = 0m;
			}

		}

        public Dictionary<string, decimal> GetTotalesxGrupo(string caja)
        {
            decimal baseTotal = 0;
            decimal recuadosTotal = 0;
            decimal ventasTotal = 0;
            decimal retirosTotal = 0;
            decimal devolucionesTotal = 0;
            decimal retirosEfectivoTotal = 0;
            decimal VentasTotalCierre = 0;
            decimal notasDebitoTotal = 0;
            decimal notascreditoTotal = 0;

            Cl_FuncionesBDErp _bdErp = new Cl_FuncionesBDErp(autenticacion);

            //Se obtienen datatables con los valores de cada grupo
            DataTable ventas = _bdErp.GetVentasxGrupo(caja);
            DataTable bases = _bdErp.GetBasesxGrupo(caja);
            DataTable recaudos = _bdErp.GetRecaudosxGrupo(caja, 1);
            DataTable egresos = _bdErp.GetRecaudosxGrupo(caja, -1);
            DataTable devoluciones = _bdErp.GetDevolucionesxGrupo(caja, 0);

            DataTable notasCredito = _bdErp.GetDevolucionesxGrupo(caja, -1);
            DataTable notasDebito = _bdErp.GetDevolucionesxGrupo(caja, 1);
            DataTable ventasCierre = _bdErp.GetVentasxGrupo(caja, -1);

            //Se obtienen las formas de pago del enumerable
            Array grupos_FPago = Enum.GetValues(typeof(FormaPago));

            //Se obtiene la suma del valor de cada tipo de movimiento y se asigna un dicccionario (Grupo, Valor)
            var venPorGrupo = ToGroupSumDict(ventas);
            var basePorGrupo = ToGroupSumDict(bases);
            var recPorGrupo = ToGroupSumDict(recaudos);
            var egresoPorGrupo = ToGroupSumDict(egresos);
            var devolucionesPorGrupo = ToGroupSumDict(devoluciones);
            var notasDebitoPorGrupo = ToGroupSumDict(notasDebito);
            var notasCreditoPorGrupo = ToGroupSumDict(notasCredito);

            var ventasTotalCierre = ToGroupSumDict(ventasCierre);
            decimal totalGrupoCierre = 0;

            //Se crea un diccionario donde se guardaran los totales de cada grupo
            var totalesPorForma = new Dictionary<string, decimal>();

            //Se recorren todos los grupos para calcular el respectivo valor
            foreach (FormaPago forma in grupos_FPago)
            {
                int cod_FPago = (int)forma;
                string nombre = forma.ToString();

                //Se obtiene el valor para cada tipo de movimiento por grupo
                decimal valventas = GetOrZero(venPorGrupo, cod_FPago);
                decimal valBase = GetOrZero(basePorGrupo, cod_FPago);
                decimal valRec = GetOrZero(recPorGrupo, cod_FPago);
                decimal valEgreso = GetOrZero(egresoPorGrupo, cod_FPago);
                decimal valDevoluciones = GetOrZero(devolucionesPorGrupo, cod_FPago);
                decimal valnotasDebito = GetOrZero(notasDebitoPorGrupo, cod_FPago);
                decimal valnotasCredito = GetOrZero(notasCreditoPorGrupo, cod_FPago);
                decimal valVentasCierre = GetOrZero(ventasTotalCierre, cod_FPago);

                //las devoluciones se suman o se restan dependiendo si son positivas o negativas
                decimal total = 0;
                if (valDevoluciones < 0)
                {
					totalGrupoCierre = (valventas) - (valDevoluciones);
					total = (valventas + valRec + valBase) - (valEgreso - valDevoluciones);
                }
                else
                {
					totalGrupoCierre = (valventas + valDevoluciones);
					total = (valventas + valRec + valBase + valDevoluciones) - (valEgreso);
                }

                //Se obtiene el valor total de retiros para efectivo
                if (cod_FPago == 1)
                {
                    retirosEfectivoTotal += valEgreso;
                }

                //Se van acumulando los totales de cada tipo de movimiento
                baseTotal += valBase;
                ventasTotal += valventas;
                recuadosTotal += valRec;
                retirosTotal += valEgreso;
                devolucionesTotal += valDevoluciones;
                VentasTotalCierre += valVentasCierre;
                notasDebitoTotal += valnotasDebito;
                notascreditoTotal += valnotasCredito;

				//Se agrega el total a un diccionario (NombreGrupo, ValorTotal)
				totalesPorForma[nombre] = total;

                nombre = nombre + "TotalCierre";

				totalesPorForma[nombre] = totalGrupoCierre;

            }

            //totalesPorForma["egresos"] = egresos.AsEnumerable()
            //.Where(r => r.Field<string>("TipoMovimiento") == "Egreso")
            //.Sum(r => r.Field<decimal>("Valor"));

            //Se agregan los totales al diccionario
            totalesPorForma["baseTotal"] = baseTotal;
            totalesPorForma["ventasTotal"] = ventasTotal;
            totalesPorForma["recuadosTotal"] = recuadosTotal;
            totalesPorForma["retirosTotal"] = retirosTotal;
            totalesPorForma["devolucionesTotal"] = devolucionesTotal;
            totalesPorForma["retirosEfectivo"] = retirosEfectivoTotal;
            totalesPorForma["notasDebitoTotal"] = notasDebitoTotal;
            totalesPorForma["notasCreditoTotal"] = notascreditoTotal;
            totalesPorForma["VentasTotalCierre"] = VentasTotalCierre;

            return totalesPorForma;
        }
        public MovimientosDto GetMovimientosxGrupo(string caja, int Grupo)
        {
            Cl_FuncionesBDErp _bdErp = new Cl_FuncionesBDErp(autenticacion);

            DataTable ventas = _bdErp.GetVentasxGrupo(caja, Grupo);
            DataTable bases = _bdErp.GetBasesxGrupo(caja, Grupo);
            DataTable recaudos = _bdErp.GetRecaudosxGrupo(caja, 1, Grupo);
            DataTable egresos = _bdErp.GetRecaudosxGrupo(caja, -1, Grupo);
            DataTable devoluciones = _bdErp.GetDevolucionesxGrupo(caja, -1, Grupo);

            decimal totalVentasGrupo = SumValorGrupo(ventas);
            decimal totalBasesGrupo = SumValorGrupo(bases);
            decimal totalRecaudosGrupo = SumValorGrupo(recaudos);
            decimal totalEgresosGrupo = SumValorGrupo(egresos);
            decimal totalDevolucionesGrupo = SumValorGrupo(devoluciones);


            if(Grupo != 1)
            {
                totalBasesGrupo = 0;
            }

            decimal totalGrupo = 0;

            if(totalDevolucionesGrupo < 0)
            {
                totalGrupo = (totalBasesGrupo + totalVentasGrupo + totalRecaudosGrupo) - (totalEgresosGrupo - totalDevolucionesGrupo);
            }
            else
            {
                totalGrupo = (totalBasesGrupo + totalVentasGrupo + totalRecaudosGrupo + totalDevolucionesGrupo) - (totalEgresosGrupo);
            }


            return new MovimientosDto
            {
                totalBasesGrupo = totalBasesGrupo,
                totalVentasGrupo = totalVentasGrupo,
                totalRecaudosGrupo = totalRecaudosGrupo,
                totalEgresosGrupo = totalEgresosGrupo,
                totalDevolucionesGrupo = totalDevolucionesGrupo,
                totalesGrupo = totalGrupo,
                Ventas = MapDataTableToList<VentaDto>(ventas),
                Recaudos = MapDataTableToList<RecaudoDto>(recaudos),
                Egresos = MapDataTableToList<EgresoDto>(egresos),
                Devoluciones = MapDataTableToList<DevolucionDto>(devoluciones)
            };
        }


        static Dictionary<int, decimal> ToGroupSumDict(DataTable dt, string colGrupo = "Grupo", string colValor = "Valor")
        {
            if (dt == null || dt.Rows.Count == 0)
                return new Dictionary<int, decimal>();

            return dt.AsEnumerable()
                     .Where(r => r[colGrupo] != DBNull.Value && r[colValor] != DBNull.Value)
                     .GroupBy(r => Convert.ToInt32(r[colGrupo]))
                     .ToDictionary(
                         g => g.Key,
                         g => g.Sum(r => Convert.ToDecimal(r[colValor]))
                     );
        }
        static decimal GetOrZero(Dictionary<int, decimal> dict, int key)
        {
            decimal v;
            return (dict != null && dict.TryGetValue(key, out v)) ? v : 0m;
        }

        public static List<T> MapDataTableToList<T>(DataTable dt) where T : new()
        {
            var props = typeof(T).GetProperties();
            var list = new List<T>();

            foreach (DataRow row in dt.Rows)
            {
                T obj = new T();
                foreach (var prop in props)
                {
                    if (dt.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                    {
                        prop.SetValue(obj, Convert.ChangeType(row[prop.Name], prop.PropertyType));
                    }
                }
                list.Add(obj);
            }
            return list;
        }
        static decimal SumValorGrupo(DataTable dt, string col = "Valor")
        {
            if (dt == null || dt.Rows.Count == 0 || !dt.Columns.Contains(col))
                return 0m;

            object obj = dt.Compute($"SUM([{col}])", ""); // el filtro queda vacío porque ya pasas Grupo al método
            return obj == DBNull.Value ? 0m : Convert.ToDecimal(obj);
        }

        #endregion
    }
}

