using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class InformacionServidor
	{
		/// <summary>
		/// Código del aplicativo.
		/// </summary>
		public string CodigoLicencia { get; set; }

		/// <summary>
		/// Identificación de la empresa.
		/// </summary>
		public string IdentificacionEmpresa { get; set; }

		/// <summary>
		/// Servidor
		/// </summary>
		public string Servidor { get; set; }

		/// <summary>
		/// Descripción del registro de servidores
		/// </summary>
		public string DescripcionServidor { get; set; }

		/// <summary>
		/// clave de la base de datos del registro de servidor.
		/// </summary>
		public string ClaveBaseDatos { get; set; }

		/// <summary>
		/// Servidor
		/// </summary>
		public string BaseDatos { get; set; }

		/// <summary>
		/// Usuario para conexión a la base de datos.
		/// </summary>
		public string UsuarioBd { get; set; }

		/// <summary>
		/// Fecha de registro
		/// </summary>
		public DateTime FechaRegistro { get; set; }

		/// <summary>
		/// Servidor
		/// </summary>
		public byte EstadoRegistro { get; set; }

		/// <summary>
		/// Indica si bloquea o no el proceso.
		/// </summary>
		public bool BloqueaProceso { get; set; }

		/// <summary>
		/// indica si se ha generado un nuevo registro
		/// </summary>
		public bool NuevoRegistro { get; set; }

		/// <summary>
		/// Error Generado
		/// </summary>
		public Notificacion Notificacion { get; set; }
	}

}
