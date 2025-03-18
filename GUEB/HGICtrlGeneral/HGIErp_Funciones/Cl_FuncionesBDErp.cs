using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIDataMigraciones;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGICtrlGeneral.HGIErp_Funciones
{
    public class Cl_FuncionesBDErp : BaseObject<TblEmpresas>
    {
        #region Constructores 
        public Cl_FuncionesBDErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        public class ResumenCartera
        {
            public int Empresa { get; set; }
            public string Tr { get; set; }
            public string Des { get; set; }
            public int Doc { get; set; }
            public int Cuota { get; set; }
            public string Grupo { get; set; }
            public string Tc { get; set; }
            public string Inmueble { get; set; }
            public string DocRef { get; set; }
            public string Referencia { get; set; }
            public DateTime Fecha { get; set; }
            public int Edad { get; set; }
            public decimal Valor { get; set; }
            public decimal Aplicar { get; set; }
        }

        public class DetallePago
        {
            public Guid IdSeguridad { get; set; }
            public string transaccion { get; set; }
            public string descripcion { get; set; }
            public int documento { get; set; }
            public DateTime fecha { get; set; }
            public string concepto { get; set; }
            public decimal valor { get; set; }
        }

        public class DetalleDoc
        {
            public Guid IdSeguridad { get; set; }
            public string producto { get; set; }
            public string descripcion { get; set; }
            public decimal cantidad { get; set; }
            public decimal valor { get; set; }
            public decimal costo { get; set; }

        }

        public class MovTercero
        {
            public Guid IdSeguridad { get; set; }
            public string Transaccion { get; set; }
            public string Descripcion { get; set; }
            public int Documento { get; set; }
            public string DocRef { get; set; }
            public DateTime Fecha { get; set; }
            public decimal Valor { get; set; }
            public decimal Iva { get; set; }
            public decimal Total { get; set; }

        }


        public bool ValidaModificarDocumento(string PStrTransaccion, int PintDocumento)
        {
            try
            {
                TblFacturaE TransaccionG = context.TblFacturaE.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntTransaccion.Equals(PStrTransaccion) && t.IntDocumento == PintDocumento).FirstOrDefault();

                if (TransaccionG != null)
                {
                    if (TransaccionG.IntProceso < 3 | TransaccionG.IntProceso == 92 | TransaccionG.IntProceso == 93)
                        return true;
                    else
                        return false;
                }
                else
                    return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public int GetAnoPeriodosAno(int PintAno, byte PbytApl)
        {
            try
            {
                int Periodo = 0;
                switch (PbytApl)
                {
                    case 1:
                    case 4:
                    case 23:
                    case 26:
                    case 27:
                        {
                            TblAnos Anyo = context.TblAnos.Where(t => t.IntIdAno == PintAno).FirstOrDefault();
                            Periodo = Anyo.IntPeriodosAdm;
                            break;
                        }

                    case 2:
                    case 24:
                        {
                            TblAnos Anyo = context.TblAnos.Where(t => t.IntIdAno == PintAno).FirstOrDefault();
                            Periodo = Anyo.IntPeriodosCon;
                            break;
                        }

                    case 3:
                    case 25:
                        {
                            TblEmpresas Empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();
                            Periodo = Empresa.IntPeriodosNom;
                            break;
                        }
                }

                return Periodo;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public void GeneraSaldosPedido(string PstrTercero, int PintAno, int PintPeriodo, long PintDocumento, byte PbytSinSaldoIni, bool PBarra)
        {
            string Strsql;
            string StrCond1;
            string StrCond2;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int IdAplicativo = autenticacion.App_Codigo;
            try
            {
                int PeriodosAno1 = GetAnoPeriodosAno(AgnoActual, Convert.ToByte(IdAplicativo));

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                if (GetPeriodoAbierto(AgnoActual, PeriodoActual, false, true) == false)
                    return;

                Strsql = "DELETE FROM  TblSaldoPedidos " + Environment.NewLine;
                Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND IntAno = " + PintAno + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + PintPeriodo + Environment.NewLine;

                if (PstrTercero != "0")
                    Strsql += "AND StrTercero = '" + PstrTercero + "'" + Environment.NewLine;

                if (PintDocumento != 0)
                    Strsql += "AND IntDocumento = " + PintDocumento + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                TblEmpresas Empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();

                if (Empresa.IntPedidoIniciaEnPeriodo == 0 & PbytSinSaldoIni == 0)
                {
                    Strsql = " INSERT INTO TblSaldoPedidos( IntEmpresa, IntAno, IntPeriodo, IntTransaccion, IntDocumento,StrTercero,IntBodega,StrVinculado,StrProducto,IntId,StrLote,StrTalla,StrColor,StrSerie1, IntDocumentoRef, IntValor, IntPedidoInicial, IntSaldoAnterior,IntPorDescuento)" + Environment.NewLine;
                    Strsql += "SELECT TblSaldoPedidos.IntEmpresa" + Environment.NewLine;
                    Strsql += "," + PintAno + Environment.NewLine;
                    Strsql += "," + PintPeriodo + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntTransaccion" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntDocumento" + Environment.NewLine;
                    Strsql += ",'" + PstrTercero + "'" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntBodega" + Environment.NewLine;
                    Strsql += ",StrVinculado" + Environment.NewLine;
                    Strsql += ",StrProducto" + Environment.NewLine;
                    Strsql += ",IntId" + Environment.NewLine;
                    Strsql += ",StrLote" + Environment.NewLine;
                    Strsql += ",StrTalla" + Environment.NewLine;
                    Strsql += ",StrColor" + Environment.NewLine;
                    Strsql += ",StrSerie" + Environment.NewLine;
                    Strsql += ",IntDocumentoRef" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntValor" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntPedidoInicial" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntSaldoFinal" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntPorDescuento" + Environment.NewLine;
                    Strsql += "From QrySaldoPedidos as TblSaldoPedidos" + Environment.NewLine;
                    Strsql += "inner join TblDocumentos on TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                    Strsql += "inner join TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                    Strsql += "Where TblSaldoPedidos.IntEmpresa = " + EmpresaActual + Environment.NewLine;

                    if (PintPeriodo == 1)
                    {
                        Strsql += "And TblSaldoPedidos.IntAno = " + (PintAno - 1) + Environment.NewLine;
                        Strsql += "AND TblSaldoPedidos.IntPeriodo = " + PeriodosAno1 + Environment.NewLine;
                    }
                    else
                    {
                        Strsql += "AND TblSaldoPedidos.IntAno = " + PintAno + Environment.NewLine;
                        Strsql += "AND TblSaldoPedidos.IntPeriodo = " + (PintPeriodo - 1) + Environment.NewLine;
                    }

                    Strsql += "AND TblSaldoPedidos.IntSaldoFinal <>0" + Environment.NewLine;

                    if (Empresa.IntPedidoIgnoraNegativos == 1)
                        Strsql += "AND TblSaldoPedidos.IntSaldoFinal >0" + Environment.NewLine;

                    if (!PstrTercero.Equals("0"))
                        Strsql += "AND TblSaldoPedidos.StrTercero = '" + PstrTercero + "'" + Environment.NewLine;

                    if (PintDocumento != 0)
                        Strsql += "AND TblSaldoPedidos.IntDocumento = " + PintDocumento + Environment.NewLine;

                    StrCond1 = "AND TblTransacciones.IntGestionPedidos = 0" + Environment.NewLine;
                    StrCond2 = "AND TblTransacciones.IntGestionPedidos = 1" + Environment.NewLine;
                    StrCond2 += "AND TblDocumentos.IntGestion >= 1" + Environment.NewLine;

                    Cl_Funciones.EjecutaInstruccion(Strsql + StrCond1, 1, conexion_sql);
                    Cl_Funciones.EjecutaInstruccion(Strsql + StrCond2, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetInventarioSaldo(string PProducto, string PLote, string PTalla, string PColor, string PBodega, string PUbicacion, short PXLote, short PXTalla, short PXColor, bool PXBodega)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == EmpresaActual).FirstOrDefault();

                short SaldoXLote = datos_empresa.IntInventarioLote;
                short SaldoXTalla = datos_empresa.IntInvTalla;
                short SaldoXColor = datos_empresa.IntInvColor;
                short SaldoXUbicacion = datos_empresa.IntInvUbicacion;

                string Strsql;
                Strsql = "SELECT COALESCE(Sum(IntCantidadFinal),0) AS SumaDeIntCantidadFinal" + Environment.NewLine;
                Strsql += "From QrySaldosInvCant as TblsaldosInv" + Environment.NewLine;
                Strsql += "Where intempresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND intano = " + AgnoActual + Environment.NewLine;
                Strsql += "And intperiodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "And StrProducto = '" + PProducto + "'" + Environment.NewLine;

                if (PXBodega)
                    Strsql += "And intbodega = '" + PBodega + "'" + Environment.NewLine;

                if (PXLote == 1)
                {
                    if (SaldoXLote == 1)
                        Strsql += "And StrLote = '" + PLote + "'" + Environment.NewLine;
                }

                if (PXTalla == 1)
                {
                    if (SaldoXTalla == 1)
                        Strsql += "And StrTalla = '" + PTalla + "'" + Environment.NewLine;
                }

                if (PXColor == 1)
                {
                    if (SaldoXColor == 1)
                        Strsql += "And StrColor = '" + PColor + "'" + Environment.NewLine;
                }

                if (SaldoXUbicacion == 1)
                    Strsql += "And StrUbicacion = '" + PUbicacion + "'" + Environment.NewLine;

                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                return Convert.ToDecimal(dt.Rows[0]["SumaDeIntCantidadFinal"]);
            }
            catch (Exception exception)
            {
                return 0;
            }
        }

        public decimal GetInventarioCosto(string PStrProducto, string PStrLote, string PStrBodega, string PTransaccion, bool BolSubEnsamble)
        {
            try
            {
                decimal Vcosto;

                TblTransacciones Transaccion = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();
                TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();

                short EnsambleRecalculaCosto = datos_empresa.IntEnsambleRecalculaCosto;

                if (Transaccion.IntManEnsamble == 1)
                {
                    TblEnsamble Ensamble = context.TblEnsamble.Where(t => t.StrProductoPPal.Equals(PTransaccion)).FirstOrDefault();

                    if (!Ensamble.StrProductoPPal.Equals("0") && EnsambleRecalculaCosto == 1 && !BolSubEnsamble)
                    {
                        Vcosto = GetInventarioCostoEnsamble(PStrProducto, PStrLote, PStrBodega, PTransaccion);
                    }
                    else
                    {
                        Vcosto = GetInventarioCostoProducto(PStrProducto, PStrLote, PStrBodega);
                    }
                }
                else
                {
                    Vcosto = GetInventarioCostoProducto(PStrProducto, PStrLote, PStrBodega);
                }

                return Vcosto;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetInventarioCostoEnsamble(string PstrProducto, string PstrLote, string PstrBodega, string PTransaccion)
        {
            string StrProducto;
            string StrBodega;
            decimal IntCostoTotal;
            decimal IntCantidad;
            decimal IntCosto;
            short IntEnsambleXBodega;
            decimal IntPorcentajeProduccion;

            TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(PstrProducto)).FirstOrDefault();
            IntPorcentajeProduccion = 1 + Producto.IntPorcentajeProduccion;

            TblTransacciones Transaccion = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();
            IntEnsambleXBodega = Transaccion.IntEnsamblexBodega;

            List<TblEnsamble> Ensamble = context.TblEnsamble.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.StrProductoPPal.Equals(PstrProducto)).OrderBy(x => x.StrProductoSecundario).ToList();

            IntCostoTotal = 0;

            foreach (var item in Ensamble)
            {
                StrProducto = item.StrProductoPPal;
                StrBodega = item.StrBodega;
                IntCantidad = item.IntCantidad;

                if (IntEnsambleXBodega == 1)
                    PstrBodega = StrBodega;

                if (StrProducto != PstrProducto)
                    IntCosto = GetInventarioCosto(StrProducto, PstrLote, PstrBodega, PTransaccion, true);
                else
                    IntCosto = 0;

                IntCosto = IntCosto * IntPorcentajeProduccion;
                IntCostoTotal = IntCostoTotal + (IntCantidad * IntCosto);
            }

            return IntCostoTotal;
        }

        public decimal GetInventarioCostoProducto(string PStrProducto, string PStrLote, string PStrBodega)
        {
            try
            {
                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;


                GestionVistas.QrySaldosInvP(auth);

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string usuario_vista = autenticacion.App_Usuario;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                short IntCostoxLote = datos_empresa.IntCostoLote;
                short IntCostoxBodega = datos_empresa.IntCostoBodega;

                try
                {
                    usuario_vista = usuario_vista.Replace(".", "");
                    usuario_vista = usuario_vista.Split('@').FirstOrDefault();
                }
                catch (Exception ex)
                {
                }

                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

                string Strsql = "SELECT * FROM QrySaldosInvP" + usuario_vista + " Where IntEmpresa=" + EmpresaActual + " and IntAno=" + AgnoActual + " and IntPeriodo=" + PeriodoActual + " and StrProducto='" + PStrProducto + "'";

                if (PStrBodega != "" & IntCostoxBodega == 1)
                    Strsql += "And intbodega = '" + PStrBodega + "'" + Environment.NewLine;

                if (IntCostoxLote == 1)
                    Strsql += "And StrLote = '" + PStrLote + "'" + Environment.NewLine;

                DataTable dt_saldosinv = new DataTable();
                dt_saldosinv = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];

                decimal valor_final = 0;

                if (dt_saldosinv.Rows.Count > 0)
                {
                    valor_final = Convert.ToDecimal(dt_saldosinv.Rows[0]["IntValorFinal"]);
                }

                return valor_final;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool GetPeriodoAbierto(int Pano, int Pperiodo, bool PSoloPeriodo, bool Pmensaje)
        {
            try
            {
                bool Estado;
                int IdAplicativo = autenticacion.App_Codigo;

                Estado = GetEstadoAplicacion(PSoloPeriodo, Pano, Pperiodo, IdAplicativo, 0);

                if (!Estado)
                {
                    if (Pmensaje)
                    {
                        Cl_FuncionesErp funciones_erp = new Cl_FuncionesErp(autenticacion);
                        funciones_erp.MensajePeriodoGuardado(Pano, Pperiodo, autenticacion.App_Codigo);
                    }
                    return false;
                }

                return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool ValidaFechaPeriodo(DateTime PFecha, bool PbolMensaje)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                int IdAplicativo = autenticacion.App_Codigo;
                DateTime FechaInicial = DateTime.Now;
                DateTime FechaFinal = DateTime.Now;

                if (IdAplicativo == 25)
                {
                    TblCalendarioNom calendario = context.TblCalendarioNom.Where(x => x.IntEmpresa == EmpresaActual && x.IntAno == AgnoActual && x.IntPeriodo == PeriodoActual).FirstOrDefault();
                    if (calendario != null)
                    {
                        FechaInicial = calendario.DatFechaInicial.Value;
                        FechaFinal = calendario.DatFechaFinal.Value;
                    }
                }
                else
                {
                    TblCalendarioAdm calendario = context.TblCalendarioAdm.Where(x => x.IntAno == AgnoActual && x.IntPeriodo == PeriodoActual).FirstOrDefault();
                    if (calendario != null)
                    {
                        FechaInicial = calendario.DatFechaInicial.Value;
                        FechaFinal = calendario.DatFechaFinal.Value;
                    }
                }

                PFecha = PFecha.Date;

                if (PFecha < FechaInicial || PFecha > FechaFinal)
                {
                    if (PbolMensaje)
                    {
                        throw new ApplicationException("Fecha no pertenece al Periodo");
                    }

                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ValidaDocCon(string PComprobante, long PDocumento)
        {
            string Strsql;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int Registros;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select Count(IntDocumento) from TblConDocumentos" + Environment.NewLine;
            Strsql += "Where intempresa = " + EmpresaActual + Environment.NewLine;
            Strsql += "And StrComprobante = '" + PComprobante + "'" + Environment.NewLine;
            Strsql += "And intdocumento = " + PDocumento;

            try
            {
                Registros = Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                if (Registros > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public decimal GetProductoPrecio(string PStrBodega, string PstrTercero, string PstrProducto, int Lista, DateTime PdatFecha, string PVinculado)
        {
            decimal VPrecio, PListaPrecio;

            TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();

            short EnsambleRecalculaPrecio = datos_empresa.IntEnsambleRecalculaPrecio;

            if (Lista == 0)
                Lista = Convert.ToInt32(GetListaPrecioProducto(PStrBodega, PstrTercero, PstrProducto, PVinculado));

            PListaPrecio = Lista;

            TblEnsamble Ensamble = context.TblEnsamble.Where(t => t.StrProductoPPal.Equals(PstrProducto)).FirstOrDefault();

            // se valida si el producto tiene ensamble y recalcula el precio de venta
            if (Ensamble != null & EnsambleRecalculaPrecio == 1)
                VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista);
            else
            {
                VPrecio = GetTerceroProductoCampo(1, PstrTercero, PstrProducto, PVinculado);
                // valida si el precio es cero para consukltar el precio por bodega
                if (VPrecio == 0)
                    VPrecio = GetPrecioXBodega(1, PstrTercero, PstrProducto, PStrBodega, Lista);

                TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(PstrProducto)).FirstOrDefault();

                var propiedad = typeof(TblProductos).GetProperty($"IntPrecio{Lista}");

                // si el precio es cero trae la lista de precio del producto
                if (VPrecio == 0)
                    VPrecio = Convert.ToDecimal(propiedad.GetValue(Producto));
            }
            return VPrecio;
        }

        public decimal GetListaPrecioProducto(string PStrBodega, string PstrTercero, string PstrProducto, string PVinculado)
        {
            decimal Lista = 0;

            // consulta la lista de precios del tercero
            if (Lista == 0)
                Lista = GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado);

            // consulta la lista de precios por bodega segun el tipo de tercero
            if (Lista == 0)
                Lista = GetPrecioXBodega(2, PstrTercero, PstrProducto, PStrBodega, 0);

            // consulta la lista de precios asociada a la bodega
            if (Lista == 0)
            {
                TblBodegas bodega = context.TblBodegas.Where(t => t.IntIdBodega.Equals(PStrBodega)).FirstOrDefault();
                Lista = (bodega.IntListaPrecio.HasValue) ? bodega.IntListaPrecio.Value : 1;
            }

            // consulta la lista de precios asociada el tipo de tercero
            if (Lista == 0)
            {
                var resultado = (from item in context.TblTiposTercero
                                 join tercero in context.TblTerceros on item.IntIdTipoTercero equals tercero.IntTipoTercero
                                 where tercero.StrIdTercero.Equals(PstrTercero)
                                 select item).FirstOrDefault();

                Lista = Convert.ToInt32(resultado.IntPrecio);
            }

            // si no encuentra ninguna lista toma la lista de precios 1
            if (Lista == 0)
                Lista = 1;

            return Lista;
        }

        public decimal GetTerceroProductoCampo(byte PTipo, string PTercero, string PProducto, string PVinculado)
        {
            try
            {
                decimal ValorCampo = 0;
                string Linea = "";
                string Grupo = "";

                TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(PProducto)).FirstOrDefault();

                if (Producto != null)
                {
                    Linea = Producto.StrLinea;
                    Grupo = Producto.StrGrupo;
                }

                TblProductosTercero ProductosTercero = context.TblProductosTercero.Where(t => t.StrTercero.Equals(PTercero)
                && (t.StrVinculado.Equals(PVinculado) || t.StrVinculado.Equals("*"))
                && (t.StrProducto.Equals(PProducto) || t.StrProducto.Equals("*"))
                && (t.StrGrupo.Equals(Grupo) || t.StrGrupo.Equals("*"))
                && (t.StrLinea.Equals(Linea) || t.StrLinea.Equals("*"))).OrderBy(x => x.StrGrupo).ThenByDescending(x => x.StrLinea).FirstOrDefault();

                if (ProductosTercero != null)
                {
                    switch (PTipo)
                    {
                        case 1:
                            {
                                ValorCampo = (ProductosTercero.IntPrecio.HasValue) ? ProductosTercero.IntPrecio.Value : 0;
                                break;
                            }
                        case 2:
                            {
                                ValorCampo = (ProductosTercero.IntLista.HasValue) ? ProductosTercero.IntLista.Value : 0;
                                break;
                            }
                        case 3:
                            {
                                ValorCampo = (ProductosTercero.IntDescuento.HasValue) ? ProductosTercero.IntDescuento.Value : 0;
                                break;
                            }
                    }
                }

                return ValorCampo;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetPrecioXBodega(byte PTipo, string PStrTercero, string PStrProducto, string PstrBodega, int Lista = 0)
        {
            try
            {
                decimal ValorCampo = 0;

                var resultado = (from item in context.TblPreciosXBodegas
                                 join tipoTercero in context.TblTiposTercero on item.IntTipoTercero equals tipoTercero.IntIdTipoTercero
                                 join tercero in context.TblTerceros on tipoTercero.IntIdTipoTercero equals tercero.IntTipoTercero
                                 where item.IntBodega.Equals(PstrBodega)
                                 && tercero.StrIdTercero.Equals(PStrTercero)
                                 && (Lista == 0 || item.IntListaPrecios == Lista)
                                 && (item.StrProducto == PStrProducto || item.StrProducto == "*")
                                 select item).FirstOrDefault();

                if (resultado != null)
                {
                    switch (PTipo)
                    {
                        case 1:
                            {
                                ValorCampo = resultado.IntValorUnitario;
                                break;
                            }
                        case 2:
                            {
                                ValorCampo = resultado.IntListaPrecios;
                                break;
                            }
                    }
                }

                return ValorCampo;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoEnsamblePrecio(string PstrProducto, int PbytListaPrecio)
        {
            try
            {
                decimal PrTotal = 0;
                decimal Cantidad;
                decimal Precio;

                var propiedad = typeof(TblProductos).GetProperty($"IntPrecio{PbytListaPrecio}");

                var resultado = (from item in context.TblProductos
                                 join ensamble in context.TblEnsamble on item.StrIdProducto equals ensamble.StrProductoSecundario
                                 where ensamble.StrProductoPPal.Equals(PstrProducto)
                                 select new
                                 {
                                     item.StrIdProducto,
                                     ensamble.IntCantidad,
                                     Precio = (decimal)propiedad.GetValue(item)
                                 }).ToList();

                Cantidad = Convert.ToDecimal(resultado.Sum(x => x.IntCantidad));
                Precio = Convert.ToDecimal(resultado.Sum(x => x.Precio));
                PrTotal = PrTotal + (Cantidad * Precio);

                return PrTotal;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoPrecioXCantidad(string PProducto, decimal PintCantidad)
        {
            try
            {
                decimal Precio = 0;

                List<TblRangosPrecio> RangoPrecios = context.TblRangosPrecio.Where(t => t.StrProducto.Equals(PProducto)).OrderBy(x => x.IntCantidad).ToList();

                foreach (TblRangosPrecio item in RangoPrecios)
                {
                    if (PintCantidad <= item.IntCantidad)
                    {
                        Precio = item.IntValorUnitario;

                        // si  no hay precio busca el precio segun la lista de precio
                        if (Precio == 0)
                        {
                            Precio = GetProductoPrecioProducto(PProducto, item.IntListaPrecios);
                            if (Precio == 0)
                                Precio = GetProductoPrecioProducto(PProducto, 1);
                        }
                        break;
                    }
                }

                if (Precio == 0)
                    Precio = GetProductoPrecioProducto(PProducto, 1);

                return Precio;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public decimal GetProductoPrecioProducto(string PstrProducto, int PbytLista)
        {
            try
            {
                if (PbytLista == 0)
                    PbytLista = 1;

                var propiedad = typeof(TblProductos).GetProperty($"IntPrecio{PbytLista}");

                var resultado = (from item in context.TblProductos
                                 where item.StrIdProducto.Equals(PstrProducto)
                                 select new { Precio = (decimal)propiedad.GetValue(item) }).FirstOrDefault();


                return resultado.Precio;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoCostoDocumento(string PTransaccion, long PDocumento, string PProducto)
        {
            try
            {
                var resultado = context.TblDetalleDocumentos
                    .Join(context.TblDocumentos, detalle => new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento },
                    documento => new { documento.IntEmpresa, documento.IntTransaccion, documento.IntDocumento }, (detalle, documento) =>
                    new { detalle, documento })
                    .Where(x => x.documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && x.documento.IntTransaccion == PTransaccion
                      && x.documento.IntDocumento == PDocumento
                      && x.detalle.StrProducto == PProducto)
                      .Select(x => x.detalle.IntValorCosto / (decimal?)x.detalle.IntCantidadDoc).FirstOrDefault();

                return (resultado.HasValue) ? resultado.Value : 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal ProductoIva(string StrCodProducto, string StrTercero)
        {
            try
            {
                var query = from iva in context.TblIvas
                            join producto in context.TblProductos on iva.IntIdIva equals producto.IntIva
                            join tercero in context.TblTerceros on StrTercero equals tercero.StrIdTercero
                            where producto.StrIdProducto == StrCodProducto
                            select tercero.IntContratoEstabilidad == 0 ? (iva.intValor.HasValue ? iva.intValor.Value : 0) : (iva.intValor2.HasValue ? iva.intValor2.Value : 0);

                return query.FirstOrDefault();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal ProductoImpuesto1(string StrCodProducto)
        {
            try
            {
                var query = from item in context.TblImpuesto1
                            join producto in context.TblProductos on item.IntIdCodigo equals producto.IntImpuesto1
                            where producto.StrIdProducto == StrCodProducto
                            select item.intValor;

                return query.FirstOrDefault();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<ResumenCartera> GetCartera(string PTercero, string PDependencia, string PTransaccion, byte PAplicaA, byte Porigen)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                TblTransacciones Transaccion = context.TblTransacciones.Where(x => x.IntEmpresa == EmpresaActual && x.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();

                List<ResumenCartera> Cartera = (from cartera in context.QryCartera
                                                join trx in context.TblTransacciones on new { cartera.IntEmpresa, cartera.IntTransaccion } equals new { trx.IntEmpresa, IntTransaccion = trx.IntIdTransaccion }
                                                join doc in context.TblDocumentos on new { cartera.IntEmpresa, cartera.IntTransaccion, cartera.IntDocumento } equals new { doc.IntEmpresa, doc.IntTransaccion, doc.IntDocumento }
                                                orderby cartera.IntEdadDoc, cartera.IntTransaccion, cartera.IntDocumento
                                                where cartera.IntEmpresa == EmpresaActual
                                                && cartera.IntAno == AgnoActual
                                                && cartera.IntPeriodo == PeriodoActual
                                                && doc.StrTercero.Equals(PTercero)
                                                && (!PDependencia.Equals("0") ? doc.IntVinculado.Equals(PDependencia) : doc.IntTransaccion != null)
                                                && ((Porigen == 1) ? cartera.IntSaldoF != 0 : (Porigen == 2) ? cartera.IntSaldoF < 0 : cartera.IntTransaccion != null)

                                                //ojo muestra cxc y cxp
                                                && ((Transaccion.IntMuestraCxcYCxp == 0) ? ((PAplicaA == 1) ? trx.IntCxC == 1 : (PAplicaA == 2) ? trx.IntCxP == 1 : trx.IntIdTransaccion != null) : trx.IntIdTransaccion != null)
                                                select new ResumenCartera
                                                {
                                                    Empresa = cartera.IntEmpresa,
                                                    Tr = cartera.IntTransaccion,
                                                    Des = trx.StrDescripcion,
                                                    Doc = cartera.IntDocumento,
                                                    Cuota = cartera.IntCuota,
                                                    Grupo = cartera.StrGrupo,
                                                    Tc = cartera.StrTipoCartera,
                                                    Inmueble = doc.StrLocal,
                                                    DocRef = doc.IntDocRef,
                                                    Referencia = doc.StrReferencia,
                                                    Fecha = doc.DatFecha,
                                                    Edad = (cartera.IntEdadDoc.HasValue) ? cartera.IntEdadDoc.Value : 0,
                                                    Valor = (cartera.IntSaldoF.HasValue) ? cartera.IntSaldoF.Value : 0,
                                                    Aplicar = (decimal)0
                                                }).ToList();

                return Cartera.ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetCarteraSaldo(string PStrTransaccion, long PDocumento, string PCuota, string PTercero, string PLocal, byte PTipoCartera, byte PTipoValor)
        {
            string StrSql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            switch (PTipoValor)
            {
                case 1:
                    {
                        StrSql = "SELECT  Sum(IntSaldoF) as Saldo" + Environment.NewLine;
                        break;
                    }

                case 2:
                    {
                        StrSql = "SELECT  Sum(IntSaldoI) as Saldo" + Environment.NewLine;
                        break;
                    }
            }

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;


            StrSql += "FROM QryCartera as TblCartera" + Environment.NewLine;
            StrSql += "Inner Join TblDocumentos On TblCartera.intEmpresa = TblDocumentos.intEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and TblCartera.intDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
            StrSql += "Inner Join TblTransacciones On TblDocumentos.intEmpresa = TblTransacciones.intEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " + Environment.NewLine;
            StrSql += "WHERE TblCartera.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            StrSql += "AND TblCartera.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "AND TblCartera.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            if (PStrTransaccion != "*")
                StrSql += "AND TblCartera.IntTransaccion = '" + PStrTransaccion + "'" + Environment.NewLine;
            if (PDocumento > 0)
                StrSql += "AND TblCartera.IntDocumento = " + PDocumento + Environment.NewLine;
            if (PCuota != "0")
                StrSql += "AND TblCartera.IntCuota = '" + PCuota + "'" + Environment.NewLine;
            if (PTercero != "*" && PTercero != "0")
                StrSql += "AND StrTercero = '" + PTercero + "'" + Environment.NewLine;
            if (PLocal != "*" && PLocal != "0")
                StrSql += "AND StrLocal = '" + PLocal + "'" + Environment.NewLine;
            switch (PTipoCartera)
            {
                case 1:
                    {
                        StrSql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                        break;
                    }
                case 2:
                    {
                        StrSql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                        break;
                    }
            }

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetVentas(string PTransaccion, long PDocumento, string PTercero)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrSql = "SELECT  COALESCE(Sum(IntSubTotal *  TblTransacciones.IntOperacionDoc),0) as IntValor" + Environment.NewLine;
            StrSql += "FROM TblDocumentos" + Environment.NewLine;
            StrSql += "Inner Join TblTransacciones  On TblDocumentos.intEmpresa = TblTransacciones.intEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
            StrSql += "WHERE TblDocumentos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            StrSql += "AND TblDocumentos.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "AND TblDocumentos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            StrSql += "AND TblTransacciones.IntFactura = 1" + Environment.NewLine;
            if (PTransaccion != "*")
                StrSql += "aND TblDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
            if (PDocumento > 0)
                StrSql += "AND TblDocumentos.IntDocumento = " + PDocumento + Environment.NewLine;

            if (PTercero != "*")
                StrSql += "AND TblDocumentos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetPagos(string PTransaccion, long PDocumento, string PTercero)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;


            StrSql = "SELECT  COALESCE(Sum(IntValor),0)" + Environment.NewLine;
            StrSql += "FROM TblForPagos" + Environment.NewLine;
            StrSql += "Inner Join TblDocPagos On TblForPagos.intEmpresa = TblDocPagos.intEmpresa And TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
            StrSql += "WHERE TblDocPagos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            StrSql += "AND TblDocPagos.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "AND TblDocPagos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            if (PTransaccion != "*")
                StrSql += "aND TblDocPagos.IntTipoRecibo = '" + PTransaccion + "'" + Environment.NewLine;
            if (PDocumento > 0)
                StrSql += "AND TblDocPagos.IntRecibo = " + PDocumento + Environment.NewLine;

            if (PTercero != "*")
                StrSql += "AND TblDocPagos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public double GetPagosDias(byte PTipo, string PstrTercero, int PintAno, int PintPeriodo)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            switch (PTipo)
            {
                case 0:
                    {
                        StrSql = "Select COALESCE(Avg(valor), 0) " + Environment.NewLine;
                        break;
                    }

                case 1:
                    {
                        StrSql = "Select COALESCE(Max(valor), 0) " + Environment.NewLine;
                        break;
                    }

                default:
                    {
                        StrSql = "Select COALESCE(Avg(valor), 0) " + Environment.NewLine;
                        break;
                    }
            }

            StrSql += "FROM (" + Environment.NewLine;
            StrSql += "    SELECT MAX(DATEDIFF(day, TblDocumentosCuotas.DatVencimiento, TblDocPagos.datFecha)) AS Valor" + Environment.NewLine;
            StrSql += "    FROM TblDetallePagos " + Environment.NewLine;
            StrSql += "    INNER JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
            StrSql += "    INNER JOIN TblDocumentosCuotas AS TblDocumentosCuotas ON TblDetallePagos.IntEmpresa = TblDocumentosCuotas.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentosCuotas.IntTransaccion AND TblDetallePagos.IntDocumento = TblDocumentosCuotas.IntDocumento" + Environment.NewLine;
            StrSql += "    AND TblDetallePagos.IntCuota = TblDocumentosCuotas.IntCuota" + Environment.NewLine;
            StrSql += "    WHERE TblDetallePagos.StrTercero = '" + PstrTercero + "'" + Environment.NewLine;
            StrSql += "    AND TblDocumentosCuotas.IntTransaccion <> '0'" + Environment.NewLine;

            if (PintAno > 0)
                StrSql = StrSql + " AND TblDocPagos.IntAno = " + PintAno + Environment.NewLine;
            if (PintPeriodo > 0)
                StrSql = StrSql + " AND TblDocPagos.IntPeriodo = " + PintPeriodo + Environment.NewLine;

            StrSql += "GROUP BY TblDetallePagos.IntTipoRecibo, TblDetallePagos.IntRecibo, TblDetallePagos.IntCuota" + Environment.NewLine;
            StrSql += ") AS T";


            try
            {
                return Convert.ToDouble(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public double GetCarteraEdad(byte Ptipo, string PTercero)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrSql = "SELECT ";
            switch (Ptipo)
            {
                case 1:
                    {
                        StrSql += "Max";
                        break;
                    }
                case 2:
                    {
                        StrSql += "Avg";
                        break;
                    }
            }

            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrSql += "(TblCartera.IntEdadDoc) AS Dias" + Environment.NewLine;
            StrSql += "From QryCartera as TblCartera" + Environment.NewLine;
            StrSql += "Inner Join TblDocumentos On TblCartera.intEmpresa = TblDocumentos.intEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and TblCartera.intDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
            StrSql += "Where TblCartera.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "and TblCartera.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            StrSql += "and TblCartera.IntSaldoF > 0 " + Environment.NewLine;
            StrSql += "And TblDocumentos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDouble(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetCarteraDocumento(string PTransaccion, long PintDocumento)
        {
            try
            {
                List<QryCartera> resultado = (from cartera in context.QryCartera
                                              where cartera.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                              && cartera.IntAno == autenticacion.App_Parametros.UsuarioAnyo
                                              && cartera.IntPeriodo == autenticacion.App_Parametros.UsuarioPeriodo
                                              && cartera.IntTransaccion.Equals(PTransaccion)
                                              && cartera.IntDocumento == PintDocumento
                                              select cartera).ToList();

                return resultado.Sum(x => x.IntSaldoF ?? 0);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #region Calculo Rete Ica
        public decimal GetRetenciondeIca(string PTransaccion, long PDocumento, decimal PIntBase, byte PTotalesManual, string PStrSucursal, string PStrTercero)
        {
            var tercero = (from item in context.TblTerceros
                           where item.StrIdTercero == PStrTercero
                           select item).FirstOrDefault();

            decimal RetenciondeIca = GetRetenciondeIcaSucursal(PTransaccion, PDocumento, PIntBase, PTotalesManual, PStrSucursal, tercero);
            if (RetenciondeIca != 0)
            {
                return RetenciondeIca;
            }

            string StrCodigoRet = CodigoRetencionDocumento(PTransaccion, PDocumento, false);

            var refe_fte = (from item in context.TblRetencionFte
                            where item.IntIdRetencion == StrCodigoRet
                            select item).FirstOrDefault();

            int intBaseIca = (refe_fte != null) ? refe_fte.IntBaseIca : 0;
            decimal porcentajeIca = (refe_fte != null) ? refe_fte.IntPorcentajeIca : 0;

            TblRetRegimen ret_regimen = (from item in context.TblRetRegimen
                                         where item.IntEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                         && item.IntTransaccion == PTransaccion
                                         && item.IntTerceroReg == tercero.IntRegimen
                                         && item.IntTerceroResp07 == (tercero.IntResp07 == 1)
                                         && item.IntTerceroResp09 == (tercero.IntResp09 == 1)
                                         && item.IntTerceroGranC == (tercero.IntGranContribuyente == 1)
                                         && item.IntTerceroAutoR == (tercero.IntAutoRetenedor == 1)
                                         select item).FirstOrDefault();

            bool? intRetIca = (ret_regimen != null) ? ret_regimen.IntRetIca : false;

            bool haceRetencionIca = Convert.ToBoolean(tercero.IntRetenedorIca);

            if ((PIntBase > intBaseIca || PTotalesManual == 2) && (intRetIca == true || PTotalesManual == 1) && haceRetencionIca)
            {
                RetenciondeIca = PIntBase * porcentajeIca;
            }

            return RetenciondeIca;
        }

        public decimal GetRetenciondeIcaSucursal(string PTransaccion, long PDocumento, decimal PIntBase, byte PTotalesManual, string PStrSucursal, TblTerceros tercero)
        {
            // Obtener el valor de la actividad económica del tercero
            string StrActividadEco = tercero.StrActividadEco;
            bool haceRetencionIca = Convert.ToBoolean(tercero.IntRetenedorIca);

            TblRetRegimen ret_regimen = (from item in context.TblRetRegimen
                                         where item.IntEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                         && item.IntTransaccion == PTransaccion
                                         && item.IntTerceroReg == tercero.IntRegimen
                                         && item.IntTerceroResp07 == (tercero.IntResp07 == 1)
                                         && item.IntTerceroResp09 == (tercero.IntResp09 == 1)
                                         && item.IntTerceroGranC == (tercero.IntGranContribuyente == 1)
                                         && item.IntTerceroAutoR == (tercero.IntAutoRetenedor == 1)
                                         select item).FirstOrDefault();

            bool? intRetIca = (ret_regimen != null) ? ret_regimen.IntRetIca : false;

            var rete_ica = (from item in context.TblRetencionIca
                            where item.StrActividadEco == StrActividadEco
                            && item.StrSucursal == PStrSucursal
                            select item).FirstOrDefault();

            int intBaseIca = (rete_ica != null) ? rete_ica.IntBaseIca : 0;
            decimal porcentajeIca = (rete_ica != null) ? rete_ica.IntPorcentajeIca : 0;

            decimal RetenciondeIca = 0;

            if ((PIntBase > intBaseIca || PTotalesManual == 2) && (intRetIca == true || PTotalesManual == 1) && haceRetencionIca)
            {
                RetenciondeIca = PIntBase * porcentajeIca;
            }

            return RetenciondeIca;
        }

        public string CodigoRetencionDocumento(string PTransaccion, long PDocumento, bool PPorBase)
        {
            string query = "";

            try
            {

                Ctrl_Transacciones _ctrl_trx = new Ctrl_Transacciones(autenticacion);

                var trx = _ctrl_trx.Consultar(PTransaccion);

                if (trx.IntCausacion == 3)
                {
                    query = (from ret in context.TblRetencionFte
                             join det in context.TblDetalleDocumentosGastos
                             on ret.IntIdRetencion equals det.IntTRet
                             where det.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && det.IntTransaccion == PTransaccion
                             && det.IntDocumento == PDocumento
                             group ret by ret.IntIdRetencion into g
                             orderby PPorBase ? g.Max(x => x.IntBase) : g.Max(x => x.IntPorcentaje) descending
                             select g.Key).FirstOrDefault();
                }
                else
                {
                    query = (from ret in context.TblRetencionFte
                             join prod in context.TblProductos
                             on ret.IntIdRetencion equals prod.IntRetencion
                             join det in context.TblDetalleDocumentos
                             on prod.StrIdProducto equals det.StrProducto
                             where det.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && det.IntTransaccion == PTransaccion
                             && det.IntDocumento == PDocumento
                             group ret by ret.IntIdRetencion into g
                             orderby PPorBase ? g.Max(x => x.IntBase) : g.Max(x => x.IntPorcentaje) descending
                             select g.Key).FirstOrDefault();

                }

                return query?.ToString() ?? string.Empty;

            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        #endregion

        public decimal GetRetencionCree(string PTransaccion, long PDocumento, byte PCausacion, string PCodigoRet, decimal PintSubtotal, byte PTotalesManual, string PStrTercero)
        {
            try
            {
                string Actividad1 = "";
                decimal CuantiaMin;
                decimal BaseRet;
                short HaceCree;
                int BasexTercero;
                int BasesRFte;

                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                TblEmpresas empresa_info = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                TblTransacciones transaccion_info = context.TblTransacciones.Where(x => x.IntEmpresa == EmpresaActual && x.IntIdTransaccion == PTransaccion).FirstOrDefault();
                short NoManejaBasesReteivaTercero = context.TblTerceros.Where(x => x.StrIdTercero == PStrTercero).Select(x => x.IntNoManejaBasesReteIva.Value).FirstOrDefault();

                int NoManejaBasesReteIvaEmp = empresa_info.IntNoManejaBasesReteIva;
                Actividad1 = empresa_info.StrActividad;
                HaceCree = empresa_info.IntResp35;
                decimal GetRetencionCree = 0;

                if (PCausacion == 0)
                    PCodigoRet = CodigoRetencionDocumento(PTransaccion, PDocumento, false);

                CuantiaMin = 0; // No aplica bases para ReteCree

                // Determina si usa el subtotal para el cálculo de la base
                if (transaccion_info.IntBaseReteCreeAIU == 1)
                    BaseRet = GetDocumentoSubTotalCalc(PTransaccion, PDocumento, 0, 0, 0, 1, 1, 0);
                else
                    BaseRet = PintSubtotal;

                // BasexTercero y BasesRFte
                BasexTercero = transaccion_info.IntBaseReteIvaXTercero;
                BasesRFte = (BasexTercero == 1)
                            ? NoManejaBasesReteivaTercero
                            : NoManejaBasesReteIvaEmp;

                // Condicional para el cálculo de ReteCree
                if ((BaseRet >= CuantiaMin) || PTotalesManual == 2 || BasesRFte == 1 || PCausacion == 1)
                {
                    // Si la transacción es de tipo factura y está habilitado el cálculo de ReteCree
                    if ((transaccion_info.IntFactura == 1 || transaccion_info.IntFactura == 2) && HaceCree == 1)
                    {
                        int IntTarifaCree = context.TblActividadEco.Where(x => x.StrIdActividadEco == Actividad1).FirstOrDefault().IntTarifaCree ?? 0;
                        decimal PorTar = context.TblTarifasCree.Where(x => x.IntIdTarifaCree == IntTarifaCree).FirstOrDefault().IntPorTar ?? 0;
                        GetRetencionCree = BaseRet * PorTar;
                    }
                }

                return GetRetencionCree;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetDocumentoSubTotalCalc(string PTransaccion, long PDocumento, byte PBytKardex, byte PInteresTotales, byte PMarcado, byte PAIU, byte PDescuento, int PIntIntKardex)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                var query = from detalle in context.TblDetalleDocumentos
                            join producto in context.TblProductos on detalle.StrProducto equals producto.StrIdProducto
                            where detalle.IntEmpresa == EmpresaActual
                                && detalle.IntTransaccion == PTransaccion
                                && detalle.IntDocumento == PDocumento
                            select new
                            {
                                detalle.IntValorTotal,
                                detalle.IntValorDescuento,
                                producto.IntKardex,
                                producto.StrTipo,
                                producto.IntMarcado,
                                producto.IntAIU,
                                producto.IntIncentivo
                            };

                // Filtrar según los parámetros proporcionados
                if (PIntIntKardex == 1)
                    query = query.Where(q => q.IntKardex == 1);

                if (PInteresTotales == 1)
                    query = query.Where(q => q.StrTipo != "2");

                if (PBytKardex == 1)
                    query = query.Where(q => q.IntKardex == 1);

                if (PMarcado == 1)
                    query = query.Where(q => q.IntMarcado == 1);

                if (PAIU == 1)
                    query = query.Where(q => q.IntAIU == 1);

                int IntPersonalizacion = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault().IntPh;
                if (IntPersonalizacion == 1) //Se iguala a 1 mientras se mira el proceso de Cl_VariablesGlobales._IntPersonalizacion.PH
                    query = query.Where(q => q.IntIncentivo == 0);

                // Calcular el SubTotal dependiendo si hay descuento o no
                decimal subTotal = PDescuento == 1 ? query.Sum(q => q.IntValorTotal - q.IntValorDescuento) : query.Sum(q => q.IntValorTotal);

                return subTotal;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public long ValidaDocumentoReferencia(string PstrTransaccion, string PstrTercero, long PintDocumento, string PintDocumentoRef)
        {
            try
            {
                var docref = (from item in context.TblDocumentos
                              where item.IntTransaccion == PstrTransaccion
                              && item.StrTercero == PstrTercero
                              && item.IntDocRef == PintDocumentoRef
                              && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                              && item.IntDocumento != PintDocumento
                              select item.IntDocumento).FirstOrDefault();

                return docref;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public List<DetallePago> GetTblDetallePagos(string PTransaccion, long PDocumento)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                List<DetallePago> resp = (from tblDetallePagos in context.TblDetallePagos
                                          join tblDocPagos in context.TblDocPagos
                                              on new { tblDetallePagos.IntEmpresa, tblDetallePagos.IntTipoRecibo, tblDetallePagos.IntRecibo }
                                              equals new { tblDocPagos.IntEmpresa, tblDocPagos.IntTipoRecibo, tblDocPagos.IntRecibo }
                                          join tblTransacciones in context.TblTransacciones
                                              on new { tblDocPagos.IntEmpresa, tblDocPagos.IntTipoRecibo }
                                              equals new { tblTransacciones.IntEmpresa, IntTipoRecibo = tblTransacciones.IntIdTransaccion }
                                          where tblDetallePagos.IntEmpresa == EmpresaActual
                                                && tblDetallePagos.IntTransaccion == PTransaccion
                                                && tblDetallePagos.IntDocumento == PDocumento
                                          orderby tblDocPagos.DatFecha
                                          select new DetallePago
                                          {
                                              IdSeguridad = Guid.NewGuid(),
                                              transaccion = tblDocPagos.IntTipoRecibo,
                                              descripcion = tblTransacciones.StrDescripcion,
                                              documento = tblDocPagos.IntRecibo,
                                              fecha = tblDocPagos.DatFecha,
                                              concepto = tblDetallePagos.StrConcepto,
                                              valor = tblDetallePagos.IntPago
                                          }).ToList();

                return resp;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<DetalleDoc> GetDetalleDocumentosXProductos(string PTransaccion, long PDocumento)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                List<DetalleDoc> resp = (from detalle in context.TblDetalleDocumentos
                                         join producto in context.TblProductos
                                         on detalle.StrProducto equals producto.StrIdProducto
                                         where detalle.IntEmpresa == EmpresaActual
                                            && detalle.IntTransaccion == PTransaccion
                                            && detalle.IntDocumento == PDocumento
                                            && detalle.IntCantidadDoc != 0
                                         orderby detalle.StrProducto
                                         select new DetalleDoc
                                         {
                                             IdSeguridad = Guid.NewGuid(),
                                             producto = detalle.StrProducto,
                                             descripcion = producto.StrDescripcion,
                                             cantidad = detalle.IntCantidadDoc,
                                             valor = detalle.IntValorUnitario,
                                             costo = detalle.IntValorCosto / detalle.IntCantidadDoc
                                         }).ToList();

                return resp;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<MovTercero> GetMovimiento(string tercero)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                List<MovTercero> resp = (from doc in context.TblDocumentos
                                         join trans in context.TblTransacciones
                                         on new { doc.IntEmpresa, doc.IntTransaccion } equals new { trans.IntEmpresa, IntTransaccion = trans.IntIdTransaccion }
                                         where doc.IntEmpresa == EmpresaActual
                                         && doc.StrTercero == tercero
                                         orderby doc.DatFecha descending
                                         select new MovTercero
                                         {
                                             IdSeguridad = Guid.NewGuid(),
                                             Transaccion = doc.IntTransaccion,
                                             Descripcion = trans.StrDescripcion,
                                             Documento = doc.IntDocumento,
                                             DocRef = doc.IntDocRef,
                                             Fecha = doc.DatFecha,
                                             Valor = doc.IntSubtotal,
                                             Iva = doc.IntIva,
                                             Total = doc.IntTotal
                                         }).ToList();

                return resp;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaPresentacion(string PstrProducto, string PstrUnidad, bool PModifica)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "INSERT INTO TblPresentacion ( StrProducto, StrUnidad, IntCantidad )" + Environment.NewLine;
                Strsql += "SELECT '" + PstrProducto + "' AS Expr1, '" + PstrUnidad + "' AS Expr2, 1 AS Expr3" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (PModifica)
                {
                    Strsql = "Update TblPresentacion set intcantidad = 1" + Environment.NewLine;
                    Strsql += "WHERE TblPresentacion.StrProducto = '" + PstrProducto + "'" + Environment.NewLine;
                    Strsql += "AND TblPresentacion.StrUnidad = '" + PstrUnidad + "'" + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaCategorias(string PstrProducto)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "INSERT INTO TblProductosXCategoria (StrProducto, StrCategoria, IntValor)" + Environment.NewLine;
                Strsql += "SELECT '" + PstrProducto + "', StrIdCategoria, 0 FROM TblCategoriasProd" + Environment.NewLine;
                Strsql += "WHERE StrIdCategoria NOT IN (SELECT StrCategoria FROM TblProductosXCategoria WHERE StrProducto = '" + PstrProducto + "')" + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaImagenProducto(string PstrProducto)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                Strsql = "INSERT INTO TblImagenes(IntEmpresa, StrTabla, StrIdCodigo, StrDescripcion, IntOrden, Imagen, StrArchivo)";
                Strsql += " SELECT " + EmpresaActual + ", 'TblProductos', '" + PstrProducto + "', 'Encabezado', 0, NULL, ''";

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaLote(string PstrProducto)
        {
            try
            {
                string Strsql;
                int IntCostoxLote = context.TblEmpresas.Where(x => x.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).Select(x => x.IntCostoLote).FirstOrDefault();

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "Insert into TblLotes(StrProducto,StrLote,StrTalla,StrColor)";
                Strsql = Strsql + " Select '" + PstrProducto + "','0','0','0'";
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (IntCostoxLote == 1)
                {
                    Strsql = "Insert into TblLotes(StrProducto,StrLote,StrTalla,StrColor)" + Environment.NewLine;
                    Strsql += "Select StrProducto,StrLote,'0','0' " + Environment.NewLine;
                    Strsql += "From TblLotes " + Environment.NewLine;
                    Strsql += "Where   StrProducto+StrLote Not In (Select StrProducto+StrLote from TblLotes where  StrTalla = '0' and StrColor ='0' ) " + Environment.NewLine;
                    Strsql += "group by StrProducto,StrLote " + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public object LoteProximoVencer(string Producto, string Bodega, int TipoConsulta)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            if (TipoConsulta == 0)
            {
                Strsql = "SELECT Top 1" + Environment.NewLine;
                Strsql += "QrySaldosInvCant.StrLote as Lote" + Environment.NewLine;
            }
            else
            {
                Strsql = "SELECT QrySaldosInvCant.StrLote as Lote" + Environment.NewLine;
                Strsql += ",QrySaldosInvCant.StrTalla as Talla" + Environment.NewLine;
                Strsql += ",QrySaldosInvCant.StrColor as Color" + Environment.NewLine;
                Strsql += ",QrySaldosInvCant.IntCantidadFinal as Saldo" + Environment.NewLine;
                Strsql += ",TblLotes.DatProduccion as FechaProduccion" + Environment.NewLine;
                Strsql += ",TblLotes.DatVencimiento As FechaVence" + Environment.NewLine;
            }

            Strsql += "From QrySaldosInvCant" + Environment.NewLine;
            Strsql += "inner join TblLotes on QrySaldosInvCant.StrProducto = TblLotes.StrProducto and QrySaldosInvCant.StrLote = TblLotes.StrLote and QrySaldosInvCant.StrTalla = TblLotes.StrTalla AND QrySaldosInvCant.StrColor = TblLotes.StrColor" + Environment.NewLine;
            Strsql += "WHERE QrySaldosInvCant.intempresa = '" + EmpresaActual + "'" + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.IntAno = " + AgnoActual + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.Intperiodo = " + PeriodoActual + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.StrProducto = '" + Producto + "'" + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.intbodega = '" + Bodega + "'" + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.IntCantidadFinal > 0" + Environment.NewLine;
            Strsql += "order by TblLotes.DatVencimiento" + Environment.NewLine;

            if (TipoConsulta == 0)
                return Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true);
            else
                return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        public object GetSaldosLoteF5(string codigo_producto, string codigo_bodega)
        {
            string StrSql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrSql = "Select TblLotes.StrLote as StrLote" + Environment.NewLine;
            StrSql += ",TblLotes.DatVencimiento as DatVencimiento" + Environment.NewLine;
            StrSql += ",TblLotes.DatProduccion as DatProduccion" + Environment.NewLine;
            StrSql += ",IntBodega as IntBodega" + Environment.NewLine;
            StrSql += ",IntCantidadFinal as IntCantidadFinal" + Environment.NewLine;
            StrSql += ",IdSeguridad as IdSeguridad" + Environment.NewLine;
            StrSql += "from TblLotes" + Environment.NewLine;
            StrSql += "Left JOIN QrySaldosInv as TblSaldosInv on (TblLotes.StrProducto = TblSaldosInv.StrProducto" + Environment.NewLine;
            StrSql += "And TblLotes.StrLote = TblSaldosInv.StrLote  And TblLotes.StrTalla = TblSaldosInv.StrTalla And TblLotes.StrColor = TblSaldosInv.StrColor)" + Environment.NewLine;
            StrSql += "Where IntEmpresa=" + EmpresaActual + Environment.NewLine;
            StrSql += "And IntAno=" + AgnoActual + Environment.NewLine;
            StrSql += "And IntPeriodo=" + PeriodoActual + Environment.NewLine;
            StrSql += "And TblLotes.StrProducto='" + codigo_producto + "'" + Environment.NewLine;
            StrSql += "And IntBodega='" + codigo_bodega + "'" + Environment.NewLine;
            StrSql += "And IntCantidadFinal <> 0" + Environment.NewLine; 

            try
            {
                DataTable dt = new DataTable();
                var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];

                return dt;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public long GetDocumentoConsecutivo(string PTransaccion)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                var documentoConsecutivo = (from doc in context.TblDocumentos
                                            where doc.IntEmpresa == EmpresaActual && doc.IntTransaccion == PTransaccion
                                            orderby doc.IntDocumento descending
                                            select doc.IntDocumento).FirstOrDefault();

                return documentoConsecutivo != 0 ? documentoConsecutivo : 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }

        }

        public int ValidaTerceroCarteraVencida(string PTercero)
        {
            try
            {
                // Variables
                int IntDias;
                int DiasGracia;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                TblEmpresas info_empresa = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault();

                int ControlDias = info_empresa.IntControlDiasCartera;
                int DiasBloqueo = info_empresa.IntDiasBloqueoCartera;

                DiasGracia = context.TblTerceros.Where(x => x.StrIdTercero == PTercero).Select(x => x.IntDiasGracia ?? 0).FirstOrDefault();


                if (ControlDias == 0)
                    return 0;

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                GestionVistas.QryCarteraVencida(auth, DiasBloqueo);

                try
                {
                    IntDias = (from item in context.QryCarteraVencida
                               where item.IntEmpresa == EmpresaActual
                               && item.IntAno == AgnoActual
                               && item.IntPeriodo == PeriodoActual
                               && item.StrTercero == PTercero
                               select item.IntEdadDoc ?? 0).FirstOrDefault();

                    IntDias = IntDias - DiasGracia - DiasBloqueo;
                }
                catch (Exception)
                {
                    IntDias = 0;
                }

                return IntDias > 0 ? 1 : 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal BaseCuenta(string PCuenta, decimal PValor)
        {
            decimal Vbase = 0;
            decimal VPbase = 0;
            decimal IntBase = 0;

            int ModoActual = autenticacion.App_Parametros.UsuarioModoContable;

            if (ModoActual == 1)
            {
                IntBase = context.TblPlanContableNIIF.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntBase;

                if (IntBase == 1)
                {
                    VPbase = context.TblPlanContableNIIF.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntPorcentaje;
                }
            }
            else
            {
                IntBase = context.TblPlanContablePCGA.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntBase;

                if (IntBase == 1)
                {
                    VPbase = context.TblPlanContablePCGA.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntPorcentaje;
                }
            }

            if (VPbase > 0)
                Vbase = Math.Round(PValor / (VPbase), 0);

            return Vbase;
        }

        public void GrabaPagoxFormaPago(string PstrTransaccion, long PintDocumento, string PstrTercero, DateTime datFecha, string Pstrvendedor, string caja)
        {
            try
            {
                string Strsql;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                List<TblFormasdePago> formaspago = context.TblFormasdePago.ToList();
                decimal cambio = context.TblDocumentos
                    .Where(x => x.IntEmpresa == EmpresaActual
                             && x.IntTransaccion == PstrTransaccion
                             && x.IntDocumento == PintDocumento)
                    .Select(x => x.IntCambio).FirstOrDefault();

                Strsql = "Delete  from TblDocPagos" + Environment.NewLine;
                Strsql += "Where Intempresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And inttiporecibo = '" + PstrTransaccion + "'" + Environment.NewLine;
                Strsql += "And intrecibo = " + PintDocumento + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "INSERT INTO TblDocPagos ( IntEmpresa, intTipoRecibo, IntRecibo, DatFecha,Datfechapago, StrTercero, IntAno, IntPeriodo,StrVendedor ) ";
                Strsql += "Select " + EmpresaActual;
                Strsql += ",'" + PstrTransaccion + "'";
                Strsql += "," + PintDocumento;
                Strsql += ",'" + datFecha + "'";
                Strsql += ",'" + datFecha + "'";
                Strsql += ",'" + PstrTercero + "'";
                Strsql += "," + AgnoActual;
                Strsql += "," + PeriodoActual;
                Strsql += ",'" + Pstrvendedor + "'";

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                var dtpagos = context.TblDocumentosPago
                             .Join(context.TblFormasdePago,
                                    doc => doc.IntForPago,
                                    fp => fp.IntIdFormaPago,
                                    (doc, fp) => new { doc, fp })
                             .Where(joined => joined.doc.IntEmpresa == EmpresaActual
                                            && joined.doc.IntTransaccion == PstrTransaccion
                                            && joined.doc.IntDocumento == PintDocumento
                                            && joined.fp.IntFpGrupo != 5)
                             .Select(joined => joined.doc)
                             .OrderBy(doc => doc.IdRegistro)
                             .ToList();

                foreach (var item in dtpagos)
                {
                    string StrSql1 = "Insert Into TblForPagos(IntEmpresa,IntTipoRecibo,IntRecibo,IntRegistro,IntForPago,StrBanco,StrDocumento,IntValor,IntNaturaleza,Intturno,StrCaja)" + Environment.NewLine;
                    StrSql1 += "Select " + EmpresaActual + Environment.NewLine;
                    StrSql1 += ",'" + PstrTransaccion + "'" + Environment.NewLine;
                    StrSql1 += "," + PintDocumento + Environment.NewLine;
                    StrSql1 += "," + dtpagos.IndexOf(item) + Environment.NewLine;
                    StrSql1 += "," + item.IntForPago + Environment.NewLine;
                    StrSql1 += ",'" + item.StrBanco + "'" + Environment.NewLine;
                    StrSql1 += ",'" + item.StrDocref + "'" + Environment.NewLine;

                    var formaPago = formaspago.Where(x => x.IntIdFormaPago == item.IntForPago).Select(x => x.IntFpGrupo).FirstOrDefault();

                    if (formaPago == 1)
                    {
                        decimal valor = item.IntValor;
                        StrSql1 += "," + (valor - cambio) + Environment.NewLine;
                    }
                    else
                    {
                        StrSql1 += "," + item.IntValor + Environment.NewLine;
                    }

                    StrSql1 += ", 1" + Environment.NewLine;
                    StrSql1 += ",'0'" + Environment.NewLine;
                    StrSql1 += ",'" + caja + "'" + Environment.NewLine;

                    Cl_Funciones.EjecutaInstruccion(StrSql1, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public string ActivarDocumento(int TipoTransaccion, string Transaccion, long DocumentoIni, long DocumentoFin)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            switch (TipoTransaccion)
            {
                case 1:
                case 3:
                    {
                        Strsql = "Update TblDocumentos" + Environment.NewLine;
                        Strsql += "set Impresiones = 0" + Environment.NewLine;
                        Strsql += ", IntActivacion = IntActivacion+1" + Environment.NewLine;
                        Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntTransaccion = '" + Transaccion + "'" + Environment.NewLine;
                        Strsql += "And IntDocumento >= " + DocumentoIni + Environment.NewLine;
                        Strsql += "And IntDocumento <= " + DocumentoFin + Environment.NewLine;
                        break;
                    }

                case 2:
                    {
                        Strsql = "Update TblDocPagos" + Environment.NewLine;
                        Strsql += "set Impresiones = 0" + Environment.NewLine;
                        Strsql += ", IntActivacion = IntActivacion+1" + Environment.NewLine;
                        Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntTipoRecibo = '" + Transaccion + "'" + Environment.NewLine;
                        Strsql += "And IntRecibo >= " + DocumentoIni + Environment.NewLine;
                        Strsql += "And IntRecibo <= " + DocumentoFin + Environment.NewLine;
                        break;
                    }
            }

            return Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
        }

        public void ImportarMovimientoHappgi(string ruta_archivo, int tipo_archivo, ref string Mensaje)
        {
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int IdAplicativo = autenticacion.App_Codigo;

            try
            {
                if (GetEstadoAplicacion(true, AgnoActual, PeriodoActual, IdAplicativo))
                {
                    //ImportarDocumentos(); //SE DEBE CREAR METODO CUANDO SE IMPLEMENTE LA INTERFAZ EN EL ERP WEB
                }
                else
                {
                    Mensaje = "El Periodo esta guardado ";
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }

        }

        public bool GetEstadoAplicacion(bool PSoloPeriodo, int PIntAno, int PintPeriodo, int PbytApl, int PEmpresa = 0)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                short UsuarioAnyo = autenticacion.App_Parametros.UsuarioAnyo;
                short UsuarioPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;
                int App_Codigo = autenticacion.App_Codigo;

                short Estado = 1;

                if (PEmpresa == 0)
                {
                    PEmpresa = EmpresaActual;
                }

                TblCalendarioEstado CalendarioEstado = context.TblCalendarioEstado.Where(t => t.IntEmpresa == EmpresaActual && t.IntAno == UsuarioAnyo && t.IntPeriodo == UsuarioPeriodo && t.IntAplicativo == App_Codigo).FirstOrDefault();

                if (CalendarioEstado != null)
                {
                    Estado = (CalendarioEstado.IntCerrado.HasValue) ? CalendarioEstado.IntCerrado.Value : (short)0;
                }
                else
                {
                    TblCalendarioEstado datos_estado = new TblCalendarioEstado();
                    datos_estado.IntEmpresa = EmpresaActual;
                    datos_estado.IntAno = UsuarioAnyo;
                    datos_estado.IntPeriodo = UsuarioPeriodo;
                    datos_estado.IntAplicativo = Convert.ToInt16(App_Codigo);
                    datos_estado.IntCerrado = 0;

                    Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(autenticacion);

                    _parametros.CerrarCalendario(datos_estado);

                    short aplicativo_local = 1;

                    switch (datos_estado.IntAplicativo)
                    {
                        case 23:
                        case 27:
                        case 28:
                            aplicativo_local = 1;
                            break;
                        case 24:
                            aplicativo_local = 2;
                            break;
                        case 25:
                            aplicativo_local = 3;
                            break;
                        case 26:
                            aplicativo_local = 4;
                            break;
                        default:
                            break;
                    }

                    TblCalendarioEstado datos_local = new TblCalendarioEstado();
                    datos_local.IntEmpresa = EmpresaActual;
                    datos_local.IntAno = UsuarioAnyo;
                    datos_local.IntPeriodo = UsuarioPeriodo;
                    datos_local.IntAplicativo = aplicativo_local;
                    datos_local.IntCerrado = 0;

                    _parametros.CerrarCalendario(datos_local);

                    return true;
                }

                return (Estado == 0) ? true : false;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void ImportarArchivosHappgi(bool PActualiza, string tabla_afectar, string ruta_archivo, ref string Mensaje)
        {
            DataTable dt = null;
            string PArchivo = "";
            string Linea = "";
            int CodErr = 0;
            int NumReg1 = 0;
            string Producto;
            string Unidad;
            StreamWriter VPlano;
            try
            {
                string Usuario = autenticacion.App_Usuario;
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string IdAplicativo = autenticacion.App_Nombre;

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);


                Cl_Version.EstablecerConfiguracionRegional();
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                Cl_FuncionesErp _ctrl_funerp = new Cl_FuncionesErp(autenticacion);

                string directorio = Path.GetDirectoryName(ruta_archivo);
                PArchivo = Path.Combine(directorio, Usuario + "Log.txt");

                EliminarArchivo(PArchivo);
                VPlano = new StreamWriter(PArchivo, true, System.Text.Encoding.Default);

                try
                {
                    System.Data.OleDb.OleDbConnection MyConnection;
                    System.Data.DataSet DtSet;
                    System.Data.OleDb.OleDbDataAdapter MyCommand;

                    MyConnection = new System.Data.OleDb.OleDbConnection
                    ("provider=Microsoft.ACE.OLEDB.12.0" + ";Data Source='" + ruta_archivo + "'" + ";Extended Properties='Excel 8.0" + ";HDR=yes" + ";IMEX=1'");
                    MyCommand = new System.Data.OleDb.OleDbDataAdapter
                        ("select * from [" + tabla_afectar + "$]", MyConnection);
                    MyCommand.TableMappings.Add("Table", "TestTable");

                    DtSet = new System.Data.DataSet();
                    MyCommand.Fill(DtSet);
                    MyConnection.Close();
                    dt = DtSet.Tables[0];

                }
                catch (Exception ex)
                {
                    VPlano.Close();
                    VPlano = null;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }



                // Importar los datos a la tabla
                try
                {
                    if (dt.Rows.Count > 0)
                    {
                        int NroReg = 0; // Nro de registros del archivo
                        int nroregingresados = 0; // Nro de registros ingresados
                        int nroregactualizados = 0; // Nro de registros actualizados
                        int NroRegnovalidos = 0; // Nro de registros actualizados
                        int NroRegIgnorados = 0; // Nro de registros Ignorados
                        int NroRegLeidos = 0; // Nro de registros del archivo
                        int nroColorigen = 0;
                        string sql = "";
                        string sql2 = "";
                        int i, j, k, z;
                        string campos = "";
                        string CamposUpd = "";
                        string valores = "";
                        string fi = "";

                        string[] NCampoClave = new string[1];
                        string[] Campoclave = new string[1];

                        // Nro de registros a procesar
                        NroReg = dt.Rows.Count;
                        nroColorigen = dt.Columns.Count;

                        // Validar si el nro de columnas de origen es el mismo del destino
                        if (ValidarCampoTabla(nroColorigen, tabla_afectar, ""))
                        {
                            string vacio = "";
                            int cero = 0;
                            _ctrl_funerp.TablaCampo(ref tabla_afectar, ref NCampoClave, ref vacio, ref vacio, ref cero);

                            // Armar el encabezado del sql insert con los campos
                            // se valida si son las tablas que tienen empresa en su estructura para agregarla
                            switch (tabla_afectar)
                            {
                                case "TblPlanContableNIIF":
                                case "TblPlanContablePCGA":
                                case "TblComprobantes":
                                case "TblTransacciones":
                                case "TblConActivos":
                                case "TblParametrosContabilidadAdm":
                                case "TblParametrosContabilidadNom":
                                case "TblDetalleInformes":
                                    {
                                        campos = "IntEmpresa ,";
                                        break;
                                    }
                            }

                            for (z = 0; z < dt.Columns.Count; z++)
                            {
                                string name = dt.Columns[z].ColumnName.ToString();
                                fi = Cl_FuncionesTexto.ReemplazaCaracter(name, " ", "");
                                if (fi != "Foto")
                                {
                                    if (fi.ToLower() != "intid")
                                    {
                                        campos += fi + ",";
                                    }
                                }
                            }


                            // Armar cada detalle del insert
                            i = 0;
                            j = 0;

                            Campoclave = new string[NCampoClave.Length];

                            for (i = 0; i < dt.Rows.Count; i++)
                            {
                                CamposUpd = "";
                                valores = "";
                                // se valida si son las tablas que tienen empresa en su estructura para agregar la empresa actual
                                switch (tabla_afectar)
                                {
                                    case "TblPlanContableNIIF":
                                    case "TblPlanContablePCGA":
                                    case "TblComprobantes":
                                    case "TblTransacciones":
                                    case "TblConActivos":
                                    case "TblParametrosContabilidadAdm":
                                    case "TblParametrosContabilidadNom":
                                    case "TblDetalleInformes":
                                        {
                                            valores = EmpresaActual + ",";
                                            break;
                                        }
                                }

                                for (j = 0; j < dt.Columns.Count; j++)
                                {
                                    string name = dt.Columns[j].ColumnName.ToString();
                                    fi = Cl_FuncionesTexto.ReemplazaCaracter(name, " ", "");
                                    if (fi != "Foto")
                                    {
                                        if (fi.ToLower() != "intid")
                                        {
                                            try
                                            {
                                                for (k = 0; k < NCampoClave.Length; k++)
                                                {
                                                    if ((NCampoClave[k].ToLower()) == "intempresa")
                                                    {
                                                        Campoclave[k] = EmpresaActual.ToString();
                                                    }
                                                    else if ((fi).ToLower() == NCampoClave[k].ToLower())
                                                    {
                                                        Campoclave[k] = dt.Rows[i][j].ToString().Trim();
                                                    }
                                                }

                                                switch (dt.Columns[j].ColumnName)
                                                {
                                                    case "Fecha":
                                                        {
                                                            try
                                                            {
                                                                dt.Rows[i][j] = Convert.ToDateTime(dt.Rows[i][j]);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                dt.Rows[i][j] = DateTime.Now.Date;
                                                            }

                                                            break;
                                                        }

                                                    case "Str Id Producto":
                                                        {
                                                            dt.Rows[i][j] = dt.Rows[i][j].ToString().Trim();
                                                            break;
                                                        }
                                                }


                                                if (dt.Columns[j].ColumnName.Substring(0, 3) == "Dat")
                                                {
                                                    try
                                                    {
                                                        dt.Rows[i][j] = Convert.ToDateTime(dt.Rows[i][j]);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        dt.Rows[i][j] = DateTime.Now.Date;
                                                    }
                                                }

                                                if (fi != NCampoClave[0])
                                                {
                                                    CamposUpd += fi + "=";

                                                    switch (TipoDato(tabla_afectar, fi))
                                                    {
                                                        case "String":
                                                        case "DateTime":
                                                            {
                                                                if (fi == "StrNombre")
                                                                    CamposUpd += "'" + (dt.Rows[i]["Str Apellido1"].ToString().Trim() + " " + dt.Rows[i]["Str Apellido2"].ToString().Trim() + " " + dt.Rows[j]["Str Nombre1"].ToString().Trim() + " " + dt.Rows[i]["Str Nombre2"].ToString().Trim()) + "'," + Environment.NewLine;
                                                                else if (DBNull.Value.Equals(dt.Rows[i][j]))
                                                                    CamposUpd += "'" + dt.Rows[i][j].ToString() + "'," + Environment.NewLine;
                                                                else
                                                                    CamposUpd += "'" + dt.Rows[i][j].ToString().Trim() + "'," + Environment.NewLine;
                                                                break;
                                                            }

                                                        default:
                                                            {
                                                                CamposUpd += dt.Rows[i][j].ToString() + "," + Environment.NewLine;
                                                                break;
                                                            }
                                                    }
                                                }


                                                if (tabla_afectar == "TblDetalleInformes" && j == 0)
                                                {
                                                    //valores += this.Tag + "," + Environment.NewLine;
                                                }
                                                else
                                                {
                                                    switch (TipoDato(tabla_afectar, fi))
                                                    {
                                                        case "String":
                                                        case "DateTime":
                                                            {
                                                                try
                                                                {
                                                                    dt.Rows[i][j] = Cl_FuncionesTexto.QuitarSaltosLinea((dt.Rows[i][j]).ToString(), "");

                                                                    if (fi == "StrNombre")
                                                                    {
                                                                        valores += "'" + dt.Rows[i]["Str Apellido1"].ToString() + " " + dt.Rows[i]["Str Apellido2"].ToString() + " " + dt.Rows[i]["Str Nombre1"].ToString() + " " + dt.Rows[i]["Str Nombre2"].ToString() + "'," + Environment.NewLine;
                                                                    }
                                                                    else if (dt.Rows[i][j] == DBNull.Value)
                                                                    {
                                                                        valores += "'" + dt.Rows[i][j] + "'," + Environment.NewLine;
                                                                    }
                                                                    else
                                                                    {
                                                                        valores += "'" + dt.Rows[i][j].ToString().Trim() + "'," + Environment.NewLine;
                                                                    }
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    valores += "'" + dt.Rows[i][j] + "'," + Environment.NewLine;
                                                                }
                                                                break;
                                                            }

                                                        case "smallint":
                                                            {
                                                                try
                                                                {
                                                                    valores += dt.Rows[i][j] + "," + Environment.NewLine;
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    valores += "0" + "," + Environment.NewLine;
                                                                }
                                                                break;
                                                            }

                                                        default:
                                                            {
                                                                valores += dt.Rows[i][j] + "," + Environment.NewLine;
                                                                break;
                                                            }
                                                    }
                                                }

                                            }
                                            catch (Exception ex)
                                            {
                                                break;
                                            }
                                        }
                                    }
                                }

                                try
                                {
                                    sql = "ALTER TABLE TblProductos DISABLE TRIGGER ALL" + Environment.NewLine;
                                    sql += "Insert into " + tabla_afectar + Environment.NewLine;
                                    sql += "(" + campos.Substring(0, campos.Length - 1) + ")" + Environment.NewLine;
                                    sql += "values(" + valores.Substring(0, valores.Length - 3) + ")" + Environment.NewLine;
                                    sql += "ALTER TABLE TblProductos ENABLE TRIGGER ALL; ";

                                    sql2 = "ALTER TABLE TblProductos DISABLE TRIGGER ALL" + Environment.NewLine;
                                    sql2 += "Update " + tabla_afectar + " set" + Environment.NewLine;
                                    sql2 += CamposUpd.Substring(0, CamposUpd.Length - 3) + Environment.NewLine;
                                    sql2 += "Where " + NCampoClave[0] + "='" + Campoclave[0] + "'" + Environment.NewLine;
                                    sql += "ALTER TABLE TblProductos ENABLE TRIGGER ALL; ";

                                    for (j = 1; j < NCampoClave.Length; j++)
                                    {
                                        sql2 += "And " + NCampoClave[j] + "='" + Campoclave[j] + "'" + Environment.NewLine;
                                    }
                                }
                                catch (Exception ex)
                                {
                                }

                                NroRegLeidos += 1;
                                NroRegLeidos = i + 1;
                                cmd.EjecutarSqlRegistros(sql, ref Linea, ref CodErr, ref NumReg1);

                                if (Linea == "OK")
                                {
                                    nroregingresados += 1;
                                    if (tabla_afectar == "TblProductos")
                                    {
                                        try
                                        {
                                            try
                                            {
                                                Producto = dt.Rows[i]["StrIdProducto"].ToString();
                                            }
                                            catch (Exception ex)
                                            {
                                                Producto = dt.Rows[i]["Str Id Producto"].ToString();
                                            }

                                            try
                                            {
                                                Unidad = dt.Rows[i]["StrUnidad"].ToString();
                                            }
                                            catch (Exception ex)
                                            {
                                                Unidad = dt.Rows[i]["Str Unidad"].ToString();
                                            }


                                            CreaPresentacion(Producto, Unidad, false);
                                            CreaLote(Producto);
                                            CreaCategorias(Producto);
                                            CreaImagenProducto(Producto);
                                        }
                                        catch (Exception ex)
                                        {
                                        }
                                    }
                                }
                                else if (PActualiza)
                                {
                                    cmd.EjecutarSqlRegistros(sql2, ref Linea, ref CodErr, ref NumReg1);
                                    if (Linea == "OK")
                                    {
                                        if (NumReg1 > 0)
                                        {
                                            nroregactualizados += 1;
                                        }
                                        else
                                        {
                                            NroRegIgnorados += 1;
                                            VPlano.WriteLine("Registro " + NroRegLeidos + " No Ingresado ni Actualizado");
                                            VPlano.Flush();
                                        }
                                    }
                                    else
                                    {
                                        NroRegnovalidos += 1;
                                        VPlano.WriteLine("Registro " + NroRegLeidos + ": " + CodErr + ": " + Linea);
                                        VPlano.Flush();
                                    }
                                }
                                else
                                {
                                    NroRegIgnorados += 1;
                                    if (Linea.Contains("PRIMARY KEY"))
                                    {
                                        Linea = "El Registro Ya Existe";
                                    }
                                    else
                                    {
                                        Linea.Contains("Sintaxis incorrecta cerca de");
                                        Linea += " Valores A Insertar: " + valores;
                                    }

                                    Linea = Cl_FuncionesTexto.QuitarSaltosLinea(Linea, "");
                                    VPlano.WriteLine("Registro " + NroRegLeidos + ": " + CodErr + ": " + Linea);
                                    VPlano.Flush();
                                }
                            }


                            VPlano.Close();
                            VPlano = null;
                            Mensaje = "Resultado de la importación" + Environment.NewLine;
                            Mensaje += "Nro de registros procesados: " + NroRegLeidos + Environment.NewLine;
                            Mensaje += "Nro de registros ingresados: " + nroregingresados + Environment.NewLine;
                            Mensaje += "Nro de registros actualizados: " + nroregactualizados + Environment.NewLine;
                            Mensaje += "Nro de registros Ignorados: " + NroRegIgnorados + Environment.NewLine;
                            Mensaje += "Nro de registros nó validos: " + NroRegnovalidos;
                        }

                    }
                }
                catch (Exception ex)
                {
                    if (VPlano != null)
                    {
                        VPlano.Close();
                        VPlano = null;
                    }
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }
                finally
                {
                    if (VPlano != null)
                    {
                        VPlano.Close();
                        VPlano = null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        private bool ValidarCampoTabla(int nrocolorigen, string tabla_afectar, string Condicion)
        {
            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            DataTable dt = new DataTable();
            var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

            string sql;
            int nroColDestino;
            sql = "Select top 1 * from " + tabla_afectar + Environment.NewLine;
            sql = sql + Condicion;

            dt = CMD.SelectSqlDataSet(sql, "TB1").Tables[0];

            nroColDestino = dt.Columns.Count;
            nroColDestino = nrocolorigen;
            if (nrocolorigen == nroColDestino)
                return true;
            else
                return false;
        }

        public bool EliminarArchivo(string pvstrArchivo)
        {
            bool lreturn;
            lreturn = false;
            try
            {
                if (!string.IsNullOrEmpty(pvstrArchivo))
                {
                    if (System.IO.File.Exists(pvstrArchivo))
                    {
                        System.IO.File.Delete(pvstrArchivo);
                        lreturn = true;
                    }
                }
                return lreturn;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string TipoDato(string PTabla, string pcampo)
        {
            try
            {
                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL();
                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                return Cmd.SelectSqlTipoDato("Select TOP 1 " + pcampo + " FROM " + PTabla, conexion_sql);
            }
            catch (Exception ex)
            {
                return "String";
            }
        }

        #region Dispersion de fondos
        public long GetPagoDocI(string PTransaccion, DateTime PFecha)
        {
            long Documento = 0;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            try
            {
                Documento = (from pago in context.TblDocPagos
                             where pago.IntEmpresa == EmpresaActual
                                   && pago.IntTipoRecibo == PTransaccion
                                   && pago.DatFecha == PFecha
                             select pago.IntRecibo).Min();
            }
            catch (Exception)
            {
                Documento = 0;
            }

            if (Documento == 0)
            {
                try
                {
                    Documento = (from pago in context.TblDocPagos
                                 where pago.IntEmpresa == EmpresaActual
                                       && pago.IntTipoRecibo == PTransaccion
                                       && pago.DatFecha < PFecha
                                 select pago.IntRecibo).Max();
                }
                catch (Exception)
                {
                    Documento = 0;
                }
            }

            return Documento;
        }


        public long GetPagoDocF(string PTransaccion, DateTime PFecha)
        {
            long Documento = 0;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            try
            {
                Documento = (from pago in context.TblDocPagos
                             where pago.IntEmpresa == EmpresaActual
                                   && pago.IntTipoRecibo == PTransaccion
                                   && pago.DatFecha == PFecha
                             select pago.IntRecibo).Max();
            }
            catch (Exception)
            {
                Documento = 0;
            }

            if (Documento == 0)
            {
                try
                {
                    Documento = (from pago in context.TblDocPagos
                                 where pago.IntEmpresa == EmpresaActual
                                       && pago.IntTipoRecibo == PTransaccion
                                       && pago.DatFecha > PFecha
                                 select pago.IntRecibo).Min();
                }
                catch (Exception)
                {
                    Documento = 0;
                }
            }

            if (Documento == 0)
            {
                try
                {
                    Documento = (from pago in context.TblDocPagos
                                 where pago.IntEmpresa == EmpresaActual
                                       && pago.IntTipoRecibo == PTransaccion
                                       && pago.DatFecha < PFecha
                                 select pago.IntRecibo).Max();
                }
                catch (Exception)
                {
                    Documento = 0;
                }
            }

            return Documento;
        }


        #endregion

        public void CrearQryBd(bool PTodos)
        {
            try
            {

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                Cl_Version.EstablecerConfiguracionRegional();

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                TblEmpresas info_empresa = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                bool BitEdadXFDoc = info_empresa.BitEdadXFDoc.Value;
                int DiasBloqueo = info_empresa.IntDiasBloqueoCartera;
                short BloqueoDiasXDependencia = info_empresa.IntDiasXDependencia ?? 0;
                int IntCalculaCartera = info_empresa.IntCalculaCartera;
                int IntTipoCartera = info_empresa.IntTipoCartera;
                int IntFormaCarteraCXP = info_empresa.IntFormaCarteraCXP;

                if (PTodos)
                {
                    //PENDIENTES OTROS QRYS
                }

                GestionVistas.QryCarteraIng(auth, IntCalculaCartera, IntFormaCarteraCXP, EmpresaActual, IntTipoCartera);
                GestionVistas.QryCarteraPag(auth, IntCalculaCartera);
                GestionVistas.QryCarteraDet(auth, EmpresaActual);
                GestionVistas.QryCarteraEdad(auth, DateTime.Now);
                GestionVistas.QryCartera(auth, BitEdadXFDoc, DiasBloqueo, BloqueoDiasXDependencia);
                GestionVistas.QryCarGrupo(auth);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);

            }
        }
    }
}
