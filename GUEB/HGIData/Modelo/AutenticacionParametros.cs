using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Modelo
{
	public class AutenticacionParametros
	{
		public short UsuarioCodigoEmpresa { get; set; }
		public short UsuarioAnyo { get; set; }
		public short UsuarioPeriodo { get; set; }
		public short UsuarioEstado { get; set; }
		public string UsuarioEstacion { get; set; }
		public DateTime UsuarioFechaUa { get; set; }
		public string UsuarioMoneda { get; set; }
		public string RutaPlataformaServicios { get; set; }
		public string UsuarioToken { get; set; }
		public int UsuarioModulo { get; set; }
		public int NumeroAccesosApp { get; set; }
		public int NumeroEmpresasApp { get; set; }
		public int NumeroCompaniasApp { get; set; }
		public int UsuarioModoContable { get; set; }
		public string UsuarioNombre { get; set; }
		public string CodigoCia { get; set; }
        public bool PeriodoDeGracia { get; set; }

        public AutenticacionParametros(short UsuarioCodigoEmpresa, short UsuarioAnyo, short UsuarioPeriodo, short UsuarioEstado, string UsuarioEstacion, DateTime UsuarioFechaUa, string UsuarioToken, int UsuarioModulo, int NumeroAccesosApp, int NumeroEmpresasApp, int NumeroCompaniasApp, int UsuarioModoContable, string UsuarioNombre, string UsuarioMoneda,bool PeriodoDeGracia)
		{
			this.UsuarioCodigoEmpresa = UsuarioCodigoEmpresa;
			this.UsuarioAnyo = UsuarioAnyo;
			this.UsuarioPeriodo = UsuarioPeriodo;
			this.UsuarioEstado = UsuarioEstado;
			this.UsuarioEstacion = UsuarioEstacion;
			this.UsuarioFechaUa = UsuarioFechaUa;
			this.UsuarioToken = UsuarioToken;
			this.UsuarioModulo = UsuarioModulo;
			this.NumeroAccesosApp = NumeroAccesosApp;
			this.NumeroEmpresasApp = NumeroEmpresasApp;
			this.NumeroCompaniasApp = NumeroCompaniasApp;
			this.UsuarioModoContable = UsuarioModoContable;
			this.UsuarioNombre = UsuarioNombre;
			this.UsuarioMoneda = UsuarioMoneda;
            this.PeriodoDeGracia = PeriodoDeGracia;

        }


		public AutenticacionParametros()
		{
		}

	}
}
