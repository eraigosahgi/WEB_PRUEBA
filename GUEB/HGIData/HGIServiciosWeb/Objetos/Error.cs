using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Error
    {
        public enum CodigoError
        {
            OK = 0,
            ERROR_NO_CONTROLADO = 1,
            ERROR_EN_SERVIDOR = 2,
            VALIDACION = 3,
            ERROR_AGREGAR = 4,
            ERROR_EDITAR = 5,
            ERROR_ELIMINAR = 6,
            ERROR_LICENCIA = 98,
            NINGUNO = 99
        }

        public CodigoError Codigo { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public Error() { }



        /// <summary>
        /// Constructor del error
        /// </summary>
        /// <param name="_codigo_error">código del error</param>
        /// <param name="_exec">excepción</param>
        public Error(CodigoError _codigo_error = CodigoError.NINGUNO, Exception _exec = null)
        {
            this.Codigo = _codigo_error;

            if (_exec != null)
            {
                if (_exec.InnerException != null)
                    this.Mensaje = string.Format("{0} ---- InnerException:{1}", _exec.Message, _exec.InnerException.Message);
                else
                    this.Mensaje = _exec.Message;
            }

            this.Fecha = DateTime.Now;
        }

        /// <summary>
		/// Constructor del error
		/// </summary>
		/// <param name="_personalizado">Mensaje personalizado</param>
		/// <param name="_codigo_error">código del error</param>
		/// <param name="_exec">excepción</param>
		public Error(string _personalizado, CodigoError _codigo_error = CodigoError.NINGUNO, Exception _exec = null)
		{
			this.Codigo = _codigo_error;

			if (_exec != null)
			{
				if (_exec.InnerException != null)
					this.Mensaje = string.Format("{0} - {1} ---- InnerException:{2}", _personalizado, _exec.Message, _exec.InnerException.Message);
				else
					this.Mensaje = string.Format("{0} - {1}", _personalizado, _exec.Message);
			}
			else
			{
				this.Mensaje = _personalizado;

			}

            this.Fecha = DateTime.Now;
        }

    }
}
