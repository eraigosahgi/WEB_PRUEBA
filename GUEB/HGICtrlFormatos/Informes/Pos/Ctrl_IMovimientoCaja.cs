using DevExpress.XtraReports.UI;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
    public class Ctrl_IMovimientoCaja
    {
        //public Ctrl_IMovimientoCaja(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
        //{
        //    autenticacion = modelo_auth;
        //    tblempresa = empresa;
        //}

        //public ModeloAutenticacion autenticacion;
        //public TblEmpresas tblempresa;

        ////AMTR private Cl_FuncionesForms FuncionesForms = new Cl_FuncionesForms(this);
        //// Public Reporte1 As New XtraReport
        ////AMTR public XtraReport Reporte;
        ////AMTR public XtraReport ReporteW;
        //public int XDestino;
        //public bool SeparaDoc;
        //public int IntFormato;
        //public bool FormatoCargado = false;
        ////AMTR public Thread trd;
        //public int IntTipoFormato;
        ////public GruposReporte GrupoReporte;

        //public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
        //{
        //    try
        //    {
        //        //GrupoReporte = new GruposReporte(PGrupoReporte);

        //        switch (PGrupoReporte.OperacionBoton)
        //        {
        //            case 0:
        //                {

        //                    break;
        //                }

        //            case 1:
        //                {

        //                    break;
        //                }

        //            case 2:
        //                {

        //                    break;
        //                }
        //        }

        //        return Inf;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new ApplicationException(ex.Message, ex.InnerException);
        //    }
        //}

        //private void CerrarCaja(ref XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
        //{
        //    //Cl_EjecutarSQL CmdGuardar = new Cl_EjecutarSQL();
        //    string Strsql = "";
        //    int idReg;
        //    int idReg2;
        //    int i = 0;
        //    // Dim FechaR As Date
        //    double Subtotal;

        //    try
        //    {
        //        int Destino;

        //        Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
        //        TblFormatosNet datos_formato = ctrl_formatos.Consultar(tblempresa.IntFormatoRetiroPos);

        //        Destino = (datos_formato.IntDestino.HasValue) ? datos_formato.IntDestino.Value : 0;

        //        if (datos_formato != null)
        //        {
        //            if (datos_formato.ByteFormatoWeb == null)
        //                throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", tblempresa.IntFormatoRetiroPos));

        //            MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

        //            //asigna el diseño y datos al reporte.
        //            Inf.LoadLayoutFromXml(formato);
        //        }
        //        else
        //            throw new ApplicationException("No se encontró el formato solicitado.");


        //        Cl_Informes Informe = new Cl_Informes(Inf, autenticacion);

        //        Subtotal = System.Convert.ToDouble(PGrupoReporte.Subtotal);

        //        // Buscar el consecutivo
        //        idReg = FuncionesPos.IdMovCajaActivo(TblCaja.TxtClave.Text);
        //        // FechaR = Now

        //        // Consecutivo Detalle Movimiento Caja
        //        idReg2 = FuncionesPos.ConsecutivoDetalleMovCaja;
        //        // Ingresamos el movimiento de caja
        //        Strsql = "Insert into TblDetalleMovCaja" + Constants.vbCrLf;

        //        Strsql += "(IdDetReg,IntIdRegCaja,StrIdUsuario,DatFecha,IntDocumento,IntTipo,IntValor,StrObs,IntTurno)" + Constants.vbCrLf;
        //        Strsql += "Values" + Constants.vbCrLf;
        //        Strsql += "(" + Constants.vbCrLf;
        //        Strsql += idReg2.ToString() + Constants.vbCrLf;
        //        Strsql += "," + idReg.ToString() + Constants.vbCrLf;
        //        Strsql += ",'" + Cl_VariablesGlobales.Usuario.Usuario + "'" + Constants.vbCrLf;
        //        Strsql += ",'" + FechaR + "'" + Constants.vbCrLf;
        //        Strsql += ",'" + HgiTextDocRef.Text + Constants.vbCrLf;
        //        Strsql += "',2" + Constants.vbCrLf; // 2=cerrar caja
        //                                            // Strsql += "," & CDbl(TxtRetiros.Text) & vbCrLf
        //        Strsql += "," + Subtotal + Constants.vbCrLf;
        //        Strsql += ",'" + HgiMTextObs.Text + "'" + Constants.vbCrLf;
        //        Strsql += ",'" + Turno + "'" + Constants.vbCrLf;
        //        Strsql += ")" + Constants.vbCrLf;

        //        if (CmdGuardar.EjecutarSql(Strsql) == "OK")
        //        {
        //            // Ingresamos el detalle movimiento de caja, los pagos
        //            Strsql = "";
        //            DataTable dt2;
        //            dt2 = (DataTable)HgiGridMovCaja.DataSource;
        //            dt2.AcceptChanges();
        //            for (i = 0; i <= dt2.Rows.Count - 1; i++)
        //            {
        //                Strsql += "Insert into TblDetalleMovCaja1" + Constants.vbCrLf;
        //                Strsql += "(IdDetReg,IntFormaPago,IntDenominacion,IntCant,IntValorUni,IntValor,IntTurno)" + Constants.vbCrLf;
        //                Strsql += "Values" + Constants.vbCrLf;
        //                Strsql += "(" + Constants.vbCrLf;
        //                Strsql += idReg2.ToString() + Constants.vbCrLf;
        //                Strsql += ",'" + dt2.Rows(i)("FormaPago").ToString + "'" + Constants.vbCrLf;
        //                Strsql += ",'" + dt2.Rows(i)("Denominacion").ToString + "'" + Constants.vbCrLf;
        //                Strsql += "," + dt2.Rows(i)("Cant").ToString + Constants.vbCrLf;
        //                Strsql += "," + dt2.Rows(i)("VrUnitario").ToString + Constants.vbCrLf;
        //                Strsql += "," + dt2.Rows(i)("Total").ToString + Constants.vbCrLf;
        //                Strsql += ",'" + Turno + "'" + Constants.vbCrLf;
        //                Strsql += ")" + Constants.vbCrLf + Constants.vbCrLf;
        //            }

        //            // Ejecutar instrucción
        //            CmdGuardar.EjecutarSql(Strsql);
        //            // Actualizar el estado de la caja.  a cerrado
        //            Strsql = "Update TblCajas Set" + Constants.vbCrLf;
        //            Strsql += "DatFechaC='" + FechaR + "'" + Constants.vbCrLf;
        //            Strsql += ",StrIdUsuarioC='" + Cl_VariablesGlobales.Usuario.Usuario + "'" + Constants.vbCrLf;
        //            Strsql += ",IntBase=" + System.Convert.ToString(TxtSaldo.Text) + Constants.vbCrLf;
        //            Strsql += ",IntVentas=0" + Constants.vbCrLf;
        //            Strsql += ",IntRecaudos=0" + Constants.vbCrLf;
        //            Strsql += ",IntRetiros=0" + Constants.vbCrLf;
        //            Strsql += ",IntSaldo=" + System.Convert.ToString(TxtSaldo.Text) + Constants.vbCrLf;
        //            Strsql += ",IntEstado=0" + Constants.vbCrLf;
        //            Strsql += "Where Stridcaja='" + TblCaja.TxtClave.Text + "'" + Constants.vbCrLf;

        //            // Ejecutar instrucción
        //            CmdGuardar.EjecutarSql(Strsql);

        //            // Actualizar el movimiento del la caja   
        //            Strsql = "Update TblMovimientosCaja Set" + Constants.vbCrLf;
        //            Strsql += "DatFechaC='" + FechaR + "'" + Constants.vbCrLf;
        //            Strsql += ",StrIdUsuarioC='" + Cl_VariablesGlobales.Usuario.Usuario + "'" + Constants.vbCrLf;
        //            Strsql += ",IntBase=" + System.Convert.ToString(HgiTextBase.Text) + Constants.vbCrLf;
        //            Strsql += ",IntVentas=" + System.Convert.ToString(TxtVentas1.Text) + Constants.vbCrLf;
        //            Strsql += ",IntRecaudos=" + System.Convert.ToString(TxtRecaudos1.Text) + Constants.vbCrLf;
        //            Strsql += ",IntRetiros=" + System.Convert.ToString(TxtRetiros.Text) + Constants.vbCrLf;
        //            Strsql += ",IntSaldo=" + System.Convert.ToString(TxtSaldo.Text) + Constants.vbCrLf;
        //            Strsql += ",IntEstado=0" + Constants.vbCrLf;
        //            Strsql += "Where IntIdRegistroCaja=" + idReg + Constants.vbCrLf;

        //            if (CmdGuardar.EjecutarSql(Strsql) == "OK")
        //            {
        //                Cl_FuncionesForms.MensajeSatisfactorio("La caja ha sido cerrada satisfactoriamente");
        //                // Valida si se tiene activo el parametro general de envio de correos POS
        //                if (Cl_FuncionesBD.GetEmpresaCampoBoolean("IntCorreoPos"))
        //                    EnviarCorreo(idReg2);

        //                this.Close();
        //                // Realiza el informe para el cliente sea impreso o en pantalla
        //                ImprimirFormato(idReg2);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Cl_Funciones.DesplegarError(ex);
        //    }
        //}




    }
}
