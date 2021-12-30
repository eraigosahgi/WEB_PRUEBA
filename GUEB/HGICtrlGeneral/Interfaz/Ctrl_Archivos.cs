using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HGICtrlGeneral.Interfaz
{
    public class Ctrl_Archivos
    {


        #region Constructor

        private ModeloAutenticacion auth;

        public Ctrl_Archivos(ModeloAutenticacion auth)

        {
            this.auth = auth;
        }

        #endregion

        public string GuardarArchivo(string Archivo, HttpPostedFile File, System.Guid IdSeguridad)
        {
            try
            {

                //Ruta temporal para crear el archivo y validarlo
                //RutaFisicaArchivosImportar = string.Format("{0}\\{1}\\Temp\\{2}.pfx", plataforma_dato.RutaDmsFisica, Constants.CarpetaCertificadosDigitales, IdSeguridad);



                string url_archivos = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaArchivosImportar");

                var RutaFisicaArchivosImportar = string.Format("{0}\\{1}\\{2}", url_archivos,auth.Empresa_Identificacion,File.FileName);

                //Validamos que 

                if (File != null && File.ContentLength > 0)
                {

                    string RutaDirectorio = RutaFisicaArchivosImportar.Replace(string.Format(@"\{0}.pfx", IdSeguridad), "");


                    if (Directorio.ValidarExistenciaArchivo(RutaDirectorio))
                    {
                        File.SaveAs(RutaFisicaArchivosImportar);
                    }
                    else
                    {

                        Directorio.CrearDirectorio(RutaDirectorio);
                        File.SaveAs(RutaFisicaArchivosImportar);
                    }


                }
                else
                {
                    //Generamos excepción si no tenemos datos en el archivo
                    throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));
                }


                return RutaFisicaArchivosImportar;

            }
            catch (Exception )
            {

                //Generamos excepción si no tenemos datos en el archivo
                throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));

            }




        }



    }
}
