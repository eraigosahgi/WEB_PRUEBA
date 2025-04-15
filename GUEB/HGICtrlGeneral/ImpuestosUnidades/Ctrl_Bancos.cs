using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
    public class Ctrl_Bancos : BaseObject<TblBancos>
    {
        #region Constructores 

        public Ctrl_Bancos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblBancos> Consultar()
        {
            var datos = (from item in context.TblBancos
                         select item).ToList();

            return datos;
        }

        /// <summary>
		/// Consulta Generica por devexpress de filtros y paginacion
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblBancos, loadOptions);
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
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblBancos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblBancos
                         where (item.StrIdBanco.Equals(codigo) || codigo.Equals("*"))
                         select item).FirstOrDefault();

            return datos;
        }


        public List<Resultado_Saldos> ConsultarSaldos(string id_banco)
        {

            var datos = context.Sp_SaldosBancos(id_banco);

            List<Resultado_Saldos> lista = new List<Resultado_Saldos>();
            foreach (var item in datos)
            {

                Resultado_Saldos saldo = new Resultado_Saldos();
                saldo.IdSeguridad = Guid.NewGuid();
                saldo.Ano = item.Ano;
                saldo.Periodo = item.Periodo;
                saldo.SaldoF = item.SaldoF.Value;
                saldo.SaldoI = item.SaldoI.Value;
                lista.Add(saldo);
            }

            return lista;
        }

        public class Resultado_Saldos
        {
            public Guid IdSeguridad { get; set; }
            public int Ano { get; set; }
            public int Periodo { get; set; }
            public decimal SaldoI { get; set; }
            public decimal SaldoF { get; set; }

        }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBancos Insertar(TblBancos objeto)
        {
            TblBancos objeto_retorno = null;

            objeto.StrOficina = "0";
            objeto.StrId1 = "0";
            objeto.StrSubCCosto = "0";
            objeto.StrSucursal = "0";
            objeto.StrComercioConfigId = "0";
            objeto.IntConsElectronica = 0;
            objeto.StrComercioConfigDescrip = "0";


            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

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
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblBancos Actualizar(TblBancos objeto, string codigo)
        {
            TblBancos objeto_retorno = null;

            objeto.StrOficina = "0";
            objeto.StrId1 = "0";
            objeto.StrSubCCosto = "0";
            objeto.StrSucursal = "0";
            objeto.StrComercioConfigId = "0";
            objeto.IntFormatoEgreso = 0;
            objeto.StrComercioConfigDescrip = "0";

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdBanco;

                objeto_retorno = Consultar(objeto.StrIdBanco);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdBanco", objeto.StrIdBanco),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
                    new SqlParameter("@StrCuentaNIIF", objeto.StrCuentaNIIF),
                    new SqlParameter("@StrCuentaPCGA", objeto.StrCuentaPCGA),
                    new SqlParameter("@StrNumCuenta", objeto.StrNumCuenta),
                    new SqlParameter("@IntTipoCuenta", objeto.IntTipoCuenta),
                    new SqlParameter("@StrCCosto", objeto.StrCCosto),
                    new SqlParameter("@IntConsecutivo", objeto.IntConsecutivo),
                    new SqlParameter("@IntIncrementa", objeto.IntIncrementa),
                    new SqlParameter("@IntConsElectronica", objeto.IntConsElectronica),
                    new SqlParameter("@StrEntidad", objeto.StrEntidad),
                    new SqlParameter("@StrTercero", objeto.StrTercero),
                    new SqlParameter("@IntAch", objeto.IntAch),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };

                string cambio_codigo = (codigo != objeto.StrIdBanco) ? "StrIdBanco = @codigo," : string.Empty;

                string sql_script = string.Format("UPDATE TblBancos set {0} ", cambio_codigo)
                + "StrDescripcion = @StrDescripcion, "
                + "StrCuentaNIIF = @StrCuentaNIIF, "
                + "StrCuentaPCGA = @StrCuentaPCGA, "
                + "StrNumCuenta = @StrNumCuenta, "
                + "StrCCosto = @StrCCosto, "
                + "IntConsecutivo = @IntConsecutivo, "
                + "IntIncrementa = @IntIncrementa, "
                + "IntConsElectronica = @IntConsElectronica, "
                + "IntTipoCuenta = @IntTipoCuenta, "
                + "StrEntidad = @StrEntidad, "
                + "IntAch = @IntAch, "
                + "StrTercero = @StrTercero, "
                + "IdSeguridad = @IdSeguridad "
                + "WHERE StrIdBanco = @codigo";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = this.Edit(objeto);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        #endregion 

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBancos Eliminar(TblBancos objeto)
        {
            TblBancos objeto_retorno = null;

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

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de bancos o uno especifico por código
        /// </summary>
        /// <param name="codigo">código del banco</param>
        /// <returns>Lista de tipo TblBancos</returns>
        public List<TblBancos> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblBancos
                         where (item.StrIdBanco.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia de la Forma de Pago
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Existencia de la Forma de Pago</returns>
        public bool ValidarExistenciaBanco(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var existencia_banco = Consultar(codigo);

            if (existencia_banco != null)
                return true;
            else
                throw new ApplicationException("El Banco no existe.");
        }

        #endregion
    }
}