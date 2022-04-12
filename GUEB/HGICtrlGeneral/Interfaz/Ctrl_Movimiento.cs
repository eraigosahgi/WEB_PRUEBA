using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Interfaz
{
    public class Ctrl_Movimiento
    {
        #region Constructor

        public ModeloAutenticacion auth;

        public Ctrl_Movimiento(ModeloAutenticacion auth)

        {
            this.auth = auth;
        }

        #endregion

        #region ValidarExistencia
        public static bool ValidarExistencia(string ruta)
        {
            if (File.Exists(ruta))
                return true;
            else
                return false;
        }

        #endregion

        #region GuardarArchivo
        public string GuardarArchivo(string File, string opciones, System.Guid IdSeguridad)
        {
            try
            {

                string url_Movimiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaArchivosImportar");

                if (opciones == "1")
                {
                    opciones = "Causaciones";
                }
                else if (opciones == "2")
                {
                    opciones = "Documentos formato nuevo";
                }
                else if (opciones == "3")
                {
                    opciones = "Documentos formato anterior";
                }

                string ruta_sin_archivo = string.Format("{0}\\{1}", url_Movimiento, auth.Empresa_Identificacion);

                string ruta = string.Format("{0}\\{1}\\{2}_{3}.xls", url_Movimiento, auth.Empresa_Identificacion, opciones, auth.App_Usuario);


                //Validamos que 

                if (!string.IsNullOrEmpty(File))
                {
                    var archivo_base64 = File.Split(',')[1];
                    byte[] bytes = Convert.FromBase64String(archivo_base64);


                    //Crear carpeta
                    Cl_Directorio.CrearDirectorio(ruta_sin_archivo);


                    //Eliminar el archivo
                    if (ValidarExistencia(ruta))
                    {
                        //borra el archivo indicado
                        FileInfo file = new FileInfo(ruta);
                        file.Delete();
                    }


                    System.IO.FileStream stream = new FileStream(ruta, FileMode.CreateNew);
                    System.IO.BinaryWriter writer = new BinaryWriter(stream);
                    writer.Write(bytes, 0, bytes.Length);
                    writer.Close();

                }
                else
                {
                    //Generamos excepción si no tenemos datos en el archivo
                    throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));
                }


                return ruta;

            }
            catch (Exception e)
            {
                string error = e.Message;
                //Generamos excepción si no tenemos datos en el archivo
                //throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));

                //throw new ApplicationException(string.Format("El proceso no puede obtener acceso al archivo {0} porque está siendo utilizado en otro proceso."));

                throw new ApplicationException(e.Message);


            }

        }

        #endregion

        #region Ruta_Publica
        public string RutaPublica()
        {
            try
            {

                string url_Movimiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublicaArchivosImportar");


                string ruta = string.Format(@"{0}/{1}/{2}Log.txt", url_Movimiento, auth.Empresa_Identificacion, auth.App_Usuario);



                return ruta;

            }
            catch (Exception e)
            {
                string error = e.Message;
                //Generamos excepción si no tenemos datos en el archivo
                //throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));

                //throw new ApplicationException(string.Format("El proceso no puede obtener acceso al archivo {0} porque está siendo utilizado en otro proceso."));

                throw new ApplicationException(string.Format(e.Message));

            }

        }



        #endregion

        #region ArchivoLog
        public string ArchivoLog()
        {
            try
            {

                string url_Movimiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaArchivosImportar");

                string ruta = string.Format("{0}\\{1}\\{2}Log.txt", url_Movimiento, auth.Empresa_Identificacion, auth.App_Usuario);

                //Eliminar el archivo
                //if (ValidarExistencia(ruta))
                //{
                //    //borra el archivo indicado
                //    FileInfo file = new FileInfo(ruta);
                //    file.Delete();
                //}

                return ruta;

            }
            catch (Exception e)
            {
                string error = e.Message;

                throw new ApplicationException(e.Message);


            }

        }


        #endregion

        #region Ruta_Descarga_ArchivoExcel
        public string Descarga_ArchivoExcel()
        {
            try
            {

                string url_Movimiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaArchivosImportar");

                string ruta = string.Format("{0}\\{1}\\{2}Log.txt", url_Movimiento, auth.Empresa_Identificacion, auth.App_Usuario);

                return ruta;

            }
            catch (Exception e)
            {
                string error = e.Message;

                throw new ApplicationException(e.Message);


            }

        }


        #endregion


    }
}
