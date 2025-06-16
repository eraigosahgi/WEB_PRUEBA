using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ParametrosSmart
    {
        public short CodigoEmpresa { get; set; }
        public string TituloFormulario { get; set; }
        public string TextoBoton { get; set; }
        public short VisibilidadDocTercero { get; set; }
        public short VisibilidadEmpresa { get; set; }
        public short VisibilidadCompania { get; set; }
        public string Color { get; set; }
        public int VisibilidadImagenes { get; set; }
        // public System.Data.Linq.Binary Logo { get; set; }
        //public byte[] LogoSmart { get; set; }
        public byte[] Logo { get; set; } 
        public string Plantilla { get; set; }
        public List<string> Imagenes { get; set; }
        public int TiempoDesplazamiento { get; set; }
        public string UrlLogo { get; set; }
        public string RutaTerminos { get; set; }
        public bool Actualiza { get; set; }
        public string UrlUsuarioInterno { get; set; }
        public string UrlUsuarioExterno { get; set; }
        public string RutaOtros { get; set; }
        public string DescripcionOtros { get; set; }
        public string RutaManual { get; set; }
        public short PlantillaEcommerce { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" >objeto de base de datos</param>
        /// <returns type="TblEmpresas">objeto de servicios</returns>
        public ParametrosSmart Convertir(TblEmpresas objeto_bd)
        {
            try
            {
                ParametrosSmart retorno = new ParametrosSmart();
                Cl_Colores cl_Colores = new Cl_Colores();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd)", "TblEmpresas"));

                retorno.CodigoEmpresa = objeto_bd.IntIdEmpresa;
                retorno.Color = cl_Colores.ConvertirColor(objeto_bd.IntColorSmart);
                retorno.Logo = objeto_bd.LogoSmart;
                retorno.Plantilla = objeto_bd.StrPlantilla;
                retorno.TextoBoton = objeto_bd.StrBoton;
                retorno.TituloFormulario = objeto_bd.StrTitulo1;
                retorno.VisibilidadCompania = objeto_bd.IntVisibleCodCom;
                retorno.VisibilidadDocTercero = objeto_bd.IntVisibleDocTer;
                retorno.VisibilidadEmpresa = objeto_bd.IntVisibleCodEmp;
                retorno.VisibilidadImagenes = objeto_bd.IntCargaVisible;
                retorno.RutaTerminos = objeto_bd.StrRutaTerminos;
                retorno.UrlUsuarioExterno = objeto_bd.StrInicioUsuarioExterno;
                retorno.UrlUsuarioInterno = objeto_bd.StrInicioUsuarioInterno;
                retorno.RutaOtros = objeto_bd.StrRutaOtros;
                retorno.DescripcionOtros = objeto_bd.StrDescripcionOtros;
                retorno.RutaManual = objeto_bd.StrRutaManual;
                retorno.PlantillaEcommerce = objeto_bd.IntPlantillaEcomerce;

                return retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" >objeto de servicios</param>
        /// <returns type="TblEmpresas">objeto de base de datos</returns>
        public TblEmpresas Convertir(ParametrosSmart objeto_ws)
        {
            try
            {
                TblEmpresas retorno = new TblEmpresas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ParametrosSmart"));

                retorno.IntIdEmpresa = objeto_ws.CodigoEmpresa;
                retorno.LogoSmart = objeto_ws.Logo;
                retorno.StrPlantilla = objeto_ws.Plantilla;
                retorno.StrBoton = objeto_ws.TextoBoton;
                retorno.StrTitulo1 = objeto_ws.TituloFormulario;
                retorno.IntVisibleCodCom = objeto_ws.VisibilidadCompania;
                retorno.IntVisibleDocTer = objeto_ws.VisibilidadDocTercero;
                retorno.IntVisibleCodEmp = objeto_ws.VisibilidadEmpresa;
                retorno.IntCargaVisible = objeto_ws.VisibilidadImagenes;
                retorno.StrRutaTerminos = objeto_ws.RutaTerminos;
                retorno.StrInicioUsuarioExterno = objeto_ws.UrlUsuarioExterno;
                retorno.StrInicioUsuarioInterno = objeto_ws.UrlUsuarioInterno;
                retorno.StrRutaOtros = objeto_ws.RutaOtros;
                retorno.StrDescripcionOtros = objeto_ws.DescripcionOtros;
                retorno.StrRutaManual = objeto_ws.RutaManual;
                retorno.IntPlantillaEcomerce = objeto_ws.PlantillaEcommerce;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
