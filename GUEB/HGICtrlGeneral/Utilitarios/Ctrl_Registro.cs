using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using System.IO;
using HGICtrlUtilidades;
using Newtonsoft.Json;

namespace HGICtrlGeneral.Utilitarios
{
	public class Ctrl_Registro : BaseObject<TblRegistro>
	{

		#region Constructores 

		public Ctrl_Registro(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblRegistro> Consultar()
		{
			var datos = (from item in context.TblRegistro
						 select item).ToList();

			return datos;
		}

        public TblRegistro Actualizar(TblRegistro objeto)
        {          

            try
            {

                objeto = this.Edit(objeto);
            }
            catch (Exception e)
            {
                throw e;                
            }

            return objeto;
        }

        /// <summary>
        /// Ejecuta los script de migraciones segun la version
        /// </summary>
        /// <param name="sql">SQL</param>
        /// <returns>true o false</returns>
        public bool EjcutarMigracion(string sql, string version)
		{
			try
			{
				context.Database.ExecuteSqlCommand(sql);
			}
			catch (Exception e)
			{
				OBjError err = new OBjError();
				err.Datos_Token = autenticacion;
				err.Error = e.Message;
				err.Version = version;

				Almacenar(JsonConvert.SerializeObject(err), autenticacion.Empresa_Identificacion);

				throw new ApplicationException(string.Format("Error en el proceso de actualización - Version {0} - Error {1}", version, e.Message));
			}

			return true;
		}


		public class OBjError
		{
			public ModeloAutenticacion Datos_Token { get; set; }
			public string Error { get; set; }
			public string Version { get; set; }

		}


		/// <summary>
		/// Almacenar errores de la migracion 
		/// </summary>
		/// <param name="mensaje"></param>
		public static void Almacenar(string mensaje, string nit)
		{
			StreamWriter sw = null;

			try
			{
				// obtiene la ruta del archivo de auditoria
				string ruta_log = string.Format(@"{0}\logs\Migracion\", Cl_Directorio.ObtenerDirectorioRaiz());

				// asegura la existencia del archivo
				Cl_Directorio.CrearDirectorio(ruta_log);

				// ruta completa del archivo de auditoria
				ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, nit, Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));

				// asegura la creación del archivo de auditoría
				Cl_Archivo.Crear(ruta_log);

				// valida la existencia del archivo
				if (!Cl_Archivo.ValidarExistencia(ruta_log))
					throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

				sw = new StreamWriter(ruta_log, true);

				sw.WriteLine(string.Format("{0}", mensaje));
				// sw.Flush(); para borrar lo que ya esta escrito
				sw.Close();

			}
			catch (Exception excepcion)
			{

			}
		}

	}
}
