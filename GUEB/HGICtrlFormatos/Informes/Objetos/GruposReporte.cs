using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGICtrlFormatos.Informes.NivelReporte.ComboClass;

namespace HGICtrlFormatos.Informes
{
	public class GruposReporte
	{

		public GruposReporte(CondicionReporte condicion_grupo_reporte)
		{

			try
			{

				TxtClaveClass TxtClave1 = new TxtClaveClass();


				NivelReporte nivel1 = new NivelReporte();
				nivel1.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[0].Campo;
				nivel1.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[0].Alto;
				nivel1.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[0].OrdenC;
				nivel1.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[0].OrdenAsc;
				nivel1.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[0].Muestra;
				nivel1.PbolImprime = condicion_grupo_reporte.AGrupoRep[0].Muestra;
				nivel1.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[0].Sp;
				nivel1.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[0].Repite;
				nivel1.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[0].Borde;

				nivel1.Combo.TxtClave = TxtClave1;
				nivel1.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[0].Texto;

				LblNombreClass LblNombre1 = new LblNombreClass();
				nivel1.Combo.LblNombre = LblNombre1;
				nivel1.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[0].Texto;

				this.Nivel1 = nivel1;

				NivelReporte nivel2 = new NivelReporte();
				nivel2.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[1].Campo;
				nivel2.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[1].Alto;
				nivel2.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[1].OrdenC;
				nivel2.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[1].OrdenAsc;
				nivel2.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[1].Muestra;
				nivel2.PbolImprime = condicion_grupo_reporte.AGrupoRep[1].Muestra;
				nivel2.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[1].Sp;
				nivel2.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[1].Repite;
				nivel2.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[1].Borde;

				TxtClaveClass TxtClave2 = new TxtClaveClass();
				nivel2.Combo.TxtClave = TxtClave2;

				nivel2.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[1].Texto;

				LblNombreClass LblNombre2 = new LblNombreClass();
				nivel2.Combo.LblNombre = LblNombre2;
				nivel2.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[1].Texto;

				this.Nivel2 = nivel2;

				NivelReporte nivel3 = new NivelReporte();
				nivel3.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[2].Campo;
				nivel3.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[2].Alto;
				nivel3.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[2].OrdenC;
				nivel3.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[2].OrdenAsc;
				nivel3.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[2].Muestra;
				nivel3.PbolImprime = condicion_grupo_reporte.AGrupoRep[2].Muestra;
				nivel3.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[2].Sp;
				nivel3.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[2].Repite;
				nivel3.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[2].Borde;

				TxtClaveClass TxtClave3 = new TxtClaveClass();
				nivel3.Combo.TxtClave = TxtClave3;
				nivel3.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[2].Texto;

				LblNombreClass LblNombre3 = new LblNombreClass();
				nivel3.Combo.LblNombre = LblNombre3;
				nivel3.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[2].Texto;

				this.Nivel3 = nivel3;

				NivelReporte nivel4 = new NivelReporte();
				nivel4.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[3].Campo;
				nivel4.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[3].Alto;
				nivel4.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[3].OrdenC;
				nivel4.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[3].OrdenAsc;
				nivel4.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[3].Muestra;
				nivel4.PbolImprime = condicion_grupo_reporte.AGrupoRep[3].Muestra;
				nivel4.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[3].Sp;
				nivel4.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[3].Repite;
				nivel4.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[3].Borde;

				TxtClaveClass TxtClave4 = new TxtClaveClass();
				nivel4.Combo.TxtClave = TxtClave4;
				nivel4.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[3].Texto;

				LblNombreClass LblNombre4 = new LblNombreClass();
				nivel4.Combo.LblNombre = LblNombre4;
				nivel4.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[3].Texto;

				this.Nivel4 = nivel4;

				NivelReporte nivel5 = new NivelReporte();
				nivel5.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[4].Campo;
				nivel5.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[4].Alto;
				nivel5.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[4].OrdenC;
				nivel5.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[4].OrdenAsc;
				nivel5.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[4].Muestra;
				nivel5.PbolImprime = condicion_grupo_reporte.AGrupoRep[4].Muestra;
				nivel5.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[4].Sp;
				nivel5.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[4].Repite;
				nivel5.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[4].Borde;

				TxtClaveClass TxtClave5 = new TxtClaveClass();
				nivel5.Combo.TxtClave = TxtClave5;
				nivel5.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[4].Texto;

				LblNombreClass LblNombre5 = new LblNombreClass();
				nivel5.Combo.LblNombre = LblNombre5;
				nivel5.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[4].Texto;

				this.Nivel5 = nivel5;

				NivelReporte nivel6 = new NivelReporte();
				nivel6.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[5].Campo;
				nivel6.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[5].Alto;
				nivel6.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[5].OrdenC;
				nivel6.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[5].OrdenAsc;
				nivel6.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[5].Muestra;
				nivel6.PbolImprime = condicion_grupo_reporte.AGrupoRep[5].Muestra;
				nivel6.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[5].Sp;
				nivel6.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[5].Repite;
				nivel6.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[5].Borde;

				TxtClaveClass TxtClave6 = new TxtClaveClass();
				nivel6.Combo.TxtClave = TxtClave6;
				nivel6.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[5].Texto;

				LblNombreClass LblNombre6 = new LblNombreClass();
				nivel6.Combo.LblNombre = LblNombre6;
				nivel6.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[5].Texto;

				this.Nivel6 = nivel6;

				NivelReporte nivel7 = new NivelReporte();
				nivel7.CboNivel.Text = condicion_grupo_reporte.AGrupoRep[6].Campo;
				nivel7.TxtAlto.EditValue = condicion_grupo_reporte.AGrupoRep[6].Alto;
				nivel7.CboOrdenC.Text = condicion_grupo_reporte.AGrupoRep[6].OrdenC;
				nivel7.ChkAsc.Checked = condicion_grupo_reporte.AGrupoRep[6].OrdenAsc;
				nivel7.ChkMuestra.Checked = condicion_grupo_reporte.AGrupoRep[6].Muestra;
				nivel7.PbolImprime = condicion_grupo_reporte.AGrupoRep[6].Muestra;
				nivel7.ChkSp.Checked = condicion_grupo_reporte.AGrupoRep[6].Sp;
				nivel7.ChkRepite.Checked = condicion_grupo_reporte.AGrupoRep[6].Repite;
				nivel7.CboBorde.EditValue = condicion_grupo_reporte.AGrupoRep[6].Borde;

				TxtClaveClass TxtClave7 = new TxtClaveClass();
				nivel7.Combo.TxtClave = TxtClave7;
				nivel7.Combo.TxtClave.Text = condicion_grupo_reporte.AGrupoRep[6].Texto;

				LblNombreClass LblNombre7 = new LblNombreClass();
				nivel7.Combo.LblNombre = LblNombre7;
				nivel7.Combo.LblNombre.Text = condicion_grupo_reporte.AGrupoRep[6].Texto;

				this.Nivel7 = nivel7;


				if (!string.IsNullOrWhiteSpace(Nivel1.CboNivel.Text))
				{
					this.VUltimo = 1;
				}

				if (!string.IsNullOrWhiteSpace(Nivel2.CboNivel.Text))
				{
					this.VUltimo = 2;
				}

				if (!string.IsNullOrWhiteSpace(Nivel3.CboNivel.Text))
				{
					this.VUltimo = 3;
				}

				if (!string.IsNullOrWhiteSpace(Nivel4.CboNivel.Text))
				{
					this.VUltimo = 4;
				}

				if (!string.IsNullOrWhiteSpace(Nivel5.CboNivel.Text))
				{
					this.VUltimo = 5;
				}

				if (!string.IsNullOrWhiteSpace(Nivel6.CboNivel.Text))
				{
					this.VUltimo = 6;
				}

				if (!string.IsNullOrWhiteSpace(Nivel7.CboNivel.Text))
				{
					this.VUltimo = 7;
				}


				this.AGrupoRep = condicion_grupo_reporte.AGrupoRep;
				condicion_grupo_reporte.GruposReporte = this;

				condicion_grupo_reporte.GruposReporte.ACampos = new Campos[7];


				for (int i = 0; i < condicion_grupo_reporte.GruposReporte.ACampos.Length; i++)
				{
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoO = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoC = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoD = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo1 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo2 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo3 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo4 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo5 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo6 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo7 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo8 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo9 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo10 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo11 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo12 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo13 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo14 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampo15 = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoDO = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoDCA = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoDD = "";
					condicion_grupo_reporte.GruposReporte.ACampos[i].StrCampoD1 = "";
				}
			}
			catch (Exception ex)
			{
				throw new ApplicationException(string.Format("Se ha producido un error inicializando GrupoReportes, ", ex.Message));
			}





			//this.Load += GruposReporte_Load;

			//// Llamada necesaria para el Diseñador de Windows Forms.
			//InitializeComponent();

			//// Agregue cualquier inicialización después de la llamada a InitializeComponent().

		}




		public string GetCondicion()
		{
			string StrCondicion = "";
			if (Nivel1.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text);
			}

			if (Nivel2.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text);
			}

			if (Nivel3.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text);
			}

			if (Nivel4.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text);
			}

			if (Nivel5.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text);
			}

			if (Nivel6.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text);
			}

			if (Nivel7.CboNivel.Text != "")
			{
				StrCondicion += Cl_Informes.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text);
			}

			return StrCondicion;
		}


		public string GetCondicion(string[] lista)
		{
			string StrCondicion = "";

			// Valida que la columna no esta vacia y que no se encuentre en la lista valor por defecto -1
			// Si se encuentra en la lista devenve la posición de la columna de la lista
			if (Nivel1.CboNivel.Text != "" & Array.IndexOf(lista, Nivel1.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text);
			if (Nivel2.CboNivel.Text != "" & Array.IndexOf(lista, Nivel2.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text);
			if (Nivel3.CboNivel.Text != "" & Array.IndexOf(lista, Nivel3.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text);
			if (Nivel4.CboNivel.Text != "" & Array.IndexOf(lista, Nivel4.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text);
			if (Nivel5.CboNivel.Text != "" & Array.IndexOf(lista, Nivel5.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text);
			if (Nivel6.CboNivel.Text != "" & Array.IndexOf(lista, Nivel6.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text);
			if (Nivel7.CboNivel.Text != "" & Array.IndexOf(lista, Nivel7.CboNivel.Text) < 0)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text);
			return StrCondicion;
		}


		/*
		public class GruposReporte
		{
			public byte VUltimo;
			public byte VUltimoAct;
			public byte VItems = 7;
			public byte Niveles = 7;
			public string[] ALista;
			public object frm;
			//JAFM private NivelReporte VNivel;

			public partial struct GrupoRep
			{
				public string Campo;
				public bool Agrupa;
				public bool Muestra;
				public bool Sp;
				public bool Repite;
				public byte Borde;
				public int Alto;
				public string Texto;
				public string OrdenC;
				public bool OrdenAsc;
			}

			public partial struct Campos
			{
				public string StrCampoO;
				public string StrCampoC;
				public string StrCampoD;
				public string StrCampo1;
				public string StrCampo2;
				public string StrCampo3;
				public string StrCampo4;
				public string StrCampo5;
				public string StrCampo6;
				public string StrCampo7;
				public string StrCampo8;
				public string StrCampo9;
				public string StrCampo10;
				public string StrCampo11;
				public string StrCampo12;
				public string StrCampo13;
				public string StrCampo14;
				public string StrCampo15;
				public string StrCampoDO;
				public string StrCampoDCA;
				public string StrCampoDD;
				public string StrCampoD1;
			}

		}
		*/





		public byte VUltimo;
		public byte VUltimoAct;
		public byte VItems = 7;
		public byte Niveles = 7;
		public string[] ALista;


		public NivelReporte VNivel = new NivelReporte();
		public NivelReporte Nivel1 = new NivelReporte();
		public NivelReporte Nivel2 = new NivelReporte();
		public NivelReporte Nivel3 = new NivelReporte();
		public NivelReporte Nivel4 = new NivelReporte();
		public NivelReporte Nivel5 = new NivelReporte();
		public NivelReporte Nivel6 = new NivelReporte();
		public NivelReporte Nivel7 = new NivelReporte();



		public partial struct GrupoRep
		{
			public string Campo;
			public bool Agrupa;
			public bool Muestra;
			public bool Sp;
			public bool Repite;
			public byte Borde;
			public int Alto;
			public string Texto;
			public string OrdenC;
			public bool OrdenAsc;
		}

		public partial struct Campos
		{
			public string StrCampoO;
			public string StrCampoC;
			public string StrCampoD;
			public string StrCampo1;
			public string StrCampo2;
			public string StrCampo3;
			public string StrCampo4;
			public string StrCampo5;
			public string StrCampo6;
			public string StrCampo7;
			public string StrCampo8;
			public string StrCampo9;
			public string StrCampo10;
			public string StrCampo11;
			public string StrCampo12;
			public string StrCampo13;
			public string StrCampo14;
			public string StrCampo15;
			public string StrCampoDO;
			public string StrCampoDCA;
			public string StrCampoDD;
			public string StrCampoD1;
		}

		public List<GrupoRep> AGrupoRep;
		public Campos[] ACampos;

		public byte BuscaUltimoNivel(bool PActivo)
		{
			byte Pultimo = 0;
			BuscaUltimoNivelDetalle(Nivel1, 1, PActivo, ref Pultimo);
			BuscaUltimoNivelDetalle(Nivel2, 2, PActivo, ref Pultimo);
			BuscaUltimoNivelDetalle(Nivel3, 3, PActivo, ref Pultimo);
			BuscaUltimoNivelDetalle(Nivel4, 4, PActivo, ref Pultimo);
			BuscaUltimoNivelDetalle(Nivel5, 5, PActivo, ref Pultimo);
			BuscaUltimoNivelDetalle(Nivel6, 6, PActivo, ref Pultimo);
			BuscaUltimoNivelDetalle(Nivel7, 7, PActivo, ref Pultimo);
			return Pultimo;
		}

		public byte BuscaUltimoNivelDetalle(NivelReporte Pnivel, byte PNivelNivel, bool PActivo, ref byte PUltimo)
		{
			if ((Pnivel.CboNivel.Text).Length > 0)
			{
				if (PActivo == true)
				{
					if (Pnivel.ChkMuestra.Checked)
					{
						PUltimo = PNivelNivel;
					}
				}
				else
				{
					PUltimo = PNivelNivel;
				}
			}

			return PUltimo;
		}

		public bool MuestraDetalle(string PCampo)
		{
			bool MuestraDetalleRet = false;
			MuestraDetalleRet = false;
			if (Nivel1.CboNivel.Text == PCampo & Nivel1.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if (Nivel2.CboNivel.Text == PCampo & Nivel2.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if (Nivel3.CboNivel.Text == PCampo & Nivel3.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if (Nivel4.CboNivel.Text == PCampo & Nivel4.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if (Nivel5.CboNivel.Text == PCampo & Nivel5.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if (Nivel6.CboNivel.Text == PCampo & Nivel6.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if (Nivel7.CboNivel.Text == PCampo & Nivel7.ChkMuestra.Checked)
			{
				MuestraDetalleRet = true;
			}

			if ((PCampo).Length == 0)
			{
				MuestraDetalleRet = false;
			}

			return MuestraDetalleRet;
		}

		private void Nivel1_CambiaNivel(object Sender)
		{
			ValidaNivel();
		}


		private void ValidaNivel()
		{
			VUltimo = BuscaUltimoNivel(false);
			VUltimoAct = BuscaUltimoNivel(true);
			/*JAFM
		   Nivel1.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;
		   Nivel2.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;
		   Nivel3.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;
		   Nivel4.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;
		   Nivel5.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;
		   Nivel6.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;
		   Nivel7.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPc;

		   var switchExpr = VUltimo;
		   switch (switchExpr)
		   {
			   case 1:
				   {
					   // Nivel1.ChkOrdenar.Enabled = False
					   Nivel1.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }

			   case 2:
				   {
					   // Nivel2.ChkOrdenar.Enabled = False
					   Nivel2.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }

			   case 3:
				   {
					   // Nivel3.ChkOrdenar.Enabled = False
					   Nivel3.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }

			   case 4:
				   {
					   // Nivel4.ChkOrdenar.Enabled = False
					   Nivel4.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }

			   case 5:
				   {
					   // Nivel5.ChkOrdenar.Enabled = False
					   Nivel5.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }

			   case 6:
				   {
					   // Nivel6.ChkOrdenar.Enabled = False
					   Nivel6.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }

			   case 7:
				   {
					   Nivel7.ChkSp.Properties.PictureChecked = global::FworkHgi.My.Resources.hgiSPn;
					   break;
				   }
		   }
			*/
		}

		//public void GetParametros()
		//{
		//	int j;
		//	try
		//	{
		//		var loopTo = (int)VItems;
		//		for (j = 1; j <= loopTo; j++)
		//		{
		//			ACampos[j].StrCampoC = "";
		//			ACampos[j].StrCampoD = "";
		//			ACampos[j].StrCampo1 = "";
		//			ACampos[j].StrCampo2 = "";
		//			ACampos[j].StrCampo3 = "";
		//			ACampos[j].StrCampo4 = "";
		//			ACampos[j].StrCampo5 = "";
		//			ACampos[j].StrCampo6 = "";
		//			ACampos[j].StrCampo7 = "";
		//			ACampos[j].StrCampo8 = "";
		//			ACampos[j].StrCampo9 = "";
		//			ACampos[j].StrCampo10 = "";
		//			ACampos[j].StrCampo11 = "";
		//			ACampos[j].StrCampo12 = "";
		//			ACampos[j].StrCampo13 = "";
		//			ACampos[j].StrCampo14 = "";
		//			ACampos[j].StrCampo15 = "";
		//			ACampos[j].StrCampoDO = "";
		//			ACampos[j].StrCampoDCA = "";
		//			ACampos[j].StrCampoDD = "";
		//			ACampos[j].StrCampoD1 = "";
		//			switch (j)
		//			{
		//				case 1:
		//					{
		//						{
		//							var withBlock = Nivel1;
		//							AGrupoRep[j].Muestra = withBlock.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock.TxtAlto.Text);
		//						}

		//						break;
		//					}

		//				case 2:
		//					{
		//						{
		//							var withBlock1 = Nivel2;
		//							AGrupoRep[j].Muestra = withBlock1.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock1.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock1.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock1.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock1.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock1.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock1.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock1.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock1.TxtAlto.Text);
		//						}

		//						break;
		//					}

		//				case 3:
		//					{
		//						{
		//							var withBlock2 = Nivel3;
		//							AGrupoRep[j].Muestra = withBlock2.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock2.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock2.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock2.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock2.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock2.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock2.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock2.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock2.TxtAlto.Text);
		//						}

		//						break;
		//					}

		//				case 4:
		//					{
		//						{
		//							var withBlock3 = Nivel4;
		//							AGrupoRep[j].Muestra = withBlock3.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock3.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock3.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock3.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock3.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock3.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock3.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock3.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock3.TxtAlto.Text);
		//						}

		//						break;
		//					}

		//				case 5:
		//					{
		//						{
		//							var withBlock4 = Nivel5;
		//							AGrupoRep[j].Muestra = withBlock4.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock4.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock4.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock4.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock4.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock4.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock4.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock4.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock4.TxtAlto.Text);
		//						}

		//						break;
		//					}

		//				case 6:
		//					{
		//						{
		//							var withBlock5 = Nivel6;
		//							AGrupoRep[j].Muestra = withBlock5.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock5.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock5.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock5.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock5.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock5.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock5.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock5.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock5.TxtAlto.Text);
		//						}

		//						break;
		//					}

		//				case 7:
		//					{
		//						{
		//							var withBlock6 = Nivel7;
		//							AGrupoRep[j].Muestra = withBlock6.ChkMuestra.Checked;
		//							AGrupoRep[j].Campo = withBlock6.CboNivel.Text;
		//							AGrupoRep[j].Texto = withBlock6.Combo.TxtClave.Text;
		//							AGrupoRep[j].Sp = withBlock6.ChkSp.Checked;
		//							AGrupoRep[j].Repite = withBlock6.ChkRepite.Checked;
		//							AGrupoRep[j].Borde = Convert.ToByte(withBlock6.CboBorde.EditValue);
		//							AGrupoRep[j].OrdenC = withBlock6.CboOrdenC.Text;
		//							AGrupoRep[j].OrdenAsc = withBlock6.ChkAsc.Checked;
		//							AGrupoRep[j].Alto = Convert.ToInt32(withBlock6.TxtAlto.Text);
		//						}

		//						break;
		//					}
		//			}
		//		}
		//	}
		//	catch (Exception)
		//	{
		//		//jafm
		//		//Cl_Funciones.DesplegarError(ex);
		//	}
		//}

		public void SetParametros()
		{
			int j;
			// VItems1 = Niveles
			try
			{
				var loopTo = (int)VItems;
				for (j = 1; j <= loopTo; j++)
				{
					switch (j)
					{
						case 1:
							{
								{
									var withBlock = Nivel1;
									withBlock.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}

						case 2:
							{
								{
									var withBlock1 = Nivel2;
									withBlock1.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock1.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock1.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock1.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock1.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock1.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock1.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock1.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock1.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}

						case 3:
							{
								{
									var withBlock2 = Nivel3;
									withBlock2.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock2.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock2.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock2.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock2.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock2.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock2.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock2.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock2.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}

						case 4:
							{
								{
									var withBlock3 = Nivel4;
									withBlock3.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock3.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock3.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock3.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock3.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock3.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock3.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock3.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock3.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}

						case 5:
							{
								{
									var withBlock4 = Nivel5;
									withBlock4.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock4.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock4.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock4.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock4.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock4.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock4.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock4.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock4.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}

						case 6:
							{
								{
									var withBlock5 = Nivel6;
									withBlock5.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock5.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock5.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock5.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock5.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock5.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock5.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock5.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock5.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}

						case 7:
							{
								{
									var withBlock6 = Nivel7;
									withBlock6.CboNivel.Text = AGrupoRep[j].Campo;
									withBlock6.ChkMuestra.EditValue = AGrupoRep[j].Muestra;
									withBlock6.Combo.TxtClave.Text = AGrupoRep[j].Texto;
									withBlock6.ChkSp.EditValue = AGrupoRep[j].Sp;
									withBlock6.ChkRepite.EditValue = AGrupoRep[j].Repite;
									withBlock6.CboBorde.EditValue = AGrupoRep[j].Borde;
									withBlock6.CboOrdenC.Text = AGrupoRep[j].OrdenC;
									withBlock6.ChkAsc.Checked = AGrupoRep[j].OrdenAsc;
									withBlock6.TxtAlto.Text = Convert.ToString(AGrupoRep[j].Alto);
								}

								break;
							}
					}
				}

				NivelReporte Pnivel;
				Pnivel = Nivel4;
				Nivel1.Visible = true;
				Nivel2.Visible = true;
				Nivel3.Visible = true;
				Nivel4.Visible = true;
				Nivel5.Visible = true;
				Nivel6.Visible = true;
				Nivel7.Visible = true;
				var switchExpr = VItems;
				switch (switchExpr)
				{
					case 1:
						{
							Pnivel = Nivel1;
							Nivel2.Visible = false;
							Nivel3.Visible = false;
							Nivel4.Visible = false;
							Nivel5.Visible = false;
							Nivel6.Visible = false;
							Nivel7.Visible = false;
							break;
						}

					case 2:
						{
							Pnivel = Nivel2;
							Nivel3.Visible = false;
							Nivel4.Visible = false;
							Nivel5.Visible = false;
							Nivel6.Visible = false;
							Nivel7.Visible = false;
							break;
						}

					case 3:
						{
							Pnivel = Nivel3;
							Nivel4.Visible = false;
							Nivel5.Visible = false;
							Nivel6.Visible = false;
							Nivel7.Visible = false;
							break;
						}

					case 4:
						{
							Pnivel = Nivel4;
							Nivel5.Visible = false;
							Nivel6.Visible = false;
							Nivel7.Visible = false;
							break;
						}

					case 5:
						{
							Pnivel = Nivel5;
							Nivel6.Visible = false;
							Nivel7.Visible = false;
							break;
						}

					case 6:
						{
							Pnivel = Nivel6;
							Nivel7.Visible = false;
							break;
						}

					case 7:
						{
							Pnivel = Nivel7;
							break;
						}
				}

				ValidaNivel();
			}
			catch (Exception)
			{
				// Cl_Funciones.DesplegarError(ex)
			}
		}

		//public void LlenarLista()
		//{
		//	try
		//	{
		//		VItems = Niveles;
		//		AGrupoRep = new GrupoRep[Niveles + 1];
		//		ACampos = new Campos[Niveles + 1];
		//		//JAFM int j;
		//		{
		//			var withBlock = Nivel1;
		//			withBlock.CboNivel.Text = "";
		//			withBlock.ChkMuestra.Checked = false;
		//			withBlock.Combo.TxtClave.Text = "*";
		//			withBlock.CboOrdenC.Text = "";
		//			withBlock.TxtAlto.EditValue = 15;
		//		}

		//		{
		//			var withBlock1 = Nivel2;
		//			withBlock1.CboNivel.Text = "";
		//			withBlock1.ChkMuestra.Checked = false;
		//			withBlock1.Combo.TxtClave.Text = "*";
		//			withBlock1.CboOrdenC.Text = "";
		//		}

		//		{
		//			var withBlock2 = Nivel3;
		//			withBlock2.CboNivel.Text = "";
		//			withBlock2.ChkMuestra.Checked = false;
		//			withBlock2.Combo.TxtClave.Text = "*";
		//			withBlock2.CboOrdenC.Text = "";
		//		}

		//		{
		//			var withBlock3 = Nivel4;
		//			withBlock3.CboNivel.Text = "";
		//			withBlock3.ChkMuestra.Checked = false;
		//			withBlock3.Combo.TxtClave.Text = "*";
		//			withBlock3.CboOrdenC.Text = "";
		//		}

		//		{
		//			var withBlock4 = Nivel5;
		//			withBlock4.CboNivel.Text = "";
		//			withBlock4.ChkMuestra.Checked = false;
		//			withBlock4.Combo.TxtClave.Text = "*";
		//			withBlock4.CboOrdenC.Text = "";
		//		}

		//		{
		//			var withBlock5 = Nivel6;
		//			withBlock5.CboNivel.Text = "";
		//			withBlock5.ChkMuestra.Checked = false;
		//			withBlock5.Combo.TxtClave.Text = "*";
		//			withBlock5.CboOrdenC.Text = "";
		//		}

		//		{
		//			var withBlock6 = Nivel7;
		//			withBlock6.CboNivel.Text = "";
		//			withBlock6.ChkMuestra.Checked = false;
		//			withBlock6.Combo.TxtClave.Text = "*";
		//			withBlock6.CboOrdenC.Text = "";
		//		}

		//		//JAFM
		//		//Nivel1.CboNivel.Properties.Items.Clear();
		//		//Nivel2.CboNivel.Properties.Items.Clear();
		//		//Nivel3.CboNivel.Properties.Items.Clear();
		//		//Nivel4.CboNivel.Properties.Items.Clear();
		//		//Nivel5.CboNivel.Properties.Items.Clear();
		//		//Nivel6.CboNivel.Properties.Items.Clear();
		//		//Nivel7.CboNivel.Properties.Items.Clear();
		//		//Nivel1.CboOrdenC.Properties.Items.Clear();
		//		//Nivel2.CboOrdenC.Properties.Items.Clear();
		//		//Nivel3.CboOrdenC.Properties.Items.Clear();
		//		//Nivel4.CboOrdenC.Properties.Items.Clear();
		//		//Nivel5.CboOrdenC.Properties.Items.Clear();
		//		//Nivel6.CboOrdenC.Properties.Items.Clear();
		//		//Nivel7.CboOrdenC.Properties.Items.Clear();
		//		//try
		//		//{
		//		//    var loopTo = ALista.Length - 1;
		//		//    for (j = 0; j <= loopTo; j++)
		//		//    {
		//		//        Nivel1.CboNivel.Properties.Items.Add(ALista[j]);
		//		//        Nivel2.CboNivel.Properties.Items.Add(ALista[j]);
		//		//        Nivel3.CboNivel.Properties.Items.Add(ALista[j]);
		//		//        Nivel4.CboNivel.Properties.Items.Add(ALista[j]);
		//		//        Nivel5.CboNivel.Properties.Items.Add(ALista[j]);
		//		//        Nivel6.CboNivel.Properties.Items.Add(ALista[j]);
		//		//        Nivel7.CboNivel.Properties.Items.Add(ALista[j]);
		//		//    }
		//		//}
		//		//catch (Exception )
		//		//{
		//		//    //JAFM
		//		//    // El vector de opciones de nivel es mayor

		//		//}
		//	}
		//	// Try

		//	// For j = 0 To AOrden.Length - 1
		//	// Nivel1.CboOrdenC.Properties.Items.Add(AOrden1(j))
		//	// Nivel2.CboOrdenC.Properties.Items.Add(AOrden1(j))
		//	// Nivel3.CboOrdenC.Properties.Items.Add(AOrden1(j))
		//	// Nivel4.CboOrdenC.Properties.Items.Add(AOrden1(j))
		//	// Nivel5.CboOrdenC.Properties.Items.Add(AOrden1(j))
		//	// Nivel6.CboOrdenC.Properties.Items.Add(AOrden1(j))
		//	// Next j

		//	// Catch ex As Exception

		//	// End Try


		//	catch (Exception)
		//	{
		//		//JAFM
		//		//Cl_Funciones.DesplegarError(ex);
		//	}
		//}

		//JAFM
		//private void GruposReporte_Load(object sender, EventArgs e)
		//{
		//    AsignarForma();
		//    VNivel = Nivel1;
		//}

		//public void AsignarForma()
		//{
		//    Nivel1.frm = frm;
		//    Nivel2.frm = frm;
		//    Nivel3.frm = frm;
		//    Nivel4.frm = frm;
		//    Nivel5.frm = frm;
		//    Nivel6.frm = frm;
		//    Nivel7.frm = frm;
		//}

		public void ValidaGrupos()
		{
			Nivel1.ValidarSecciones();
			Nivel2.ValidarSecciones();
			Nivel3.ValidarSecciones();
			Nivel4.ValidarSecciones();
			Nivel5.ValidarSecciones();
			Nivel6.ValidarSecciones();
			Nivel7.ValidarSecciones();
		}
		/// <summary>
		/// Obtiene las condiciones para los informe segun los filtros seleccionados
		/// </summary>
		/// <returns></returns>
		/// <remarks></remarks>
		/// //JAFM


		//    return StrCondicion;
		//}
		///// <summary>
		///// Obtiene las condiciones para los informe segun los filtros seleccionados
		///// </summary>
		///// <param name="lista">lista con las colunas que no se validan</param>
		///// <returns></returns>
		///// <remarks></remarks>
		//public string GetCondicion(string[] lista)
		//{
		//    string StrCondicion = "";

		//    // Valida que la columna no esta vacia y que no se encuentre en la lista valor por defecto -1
		//    // Si se encuentra en la lista devenve la posición de la columna de la lista
		//    if (Nivel1.CboNivel.Text != "" & Array.IndexOf(lista, Nivel1.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text);
		//    }

		//    if (Nivel2.CboNivel.Text != "" & Array.IndexOf(lista, Nivel2.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text);
		//    }

		//    if (Nivel3.CboNivel.Text != "" & Array.IndexOf(lista, Nivel3.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text);
		//    }

		//    if (Nivel4.CboNivel.Text != "" & Array.IndexOf(lista, Nivel4.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text);
		//    }

		//    if (Nivel5.CboNivel.Text != "" & Array.IndexOf(lista, Nivel5.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text);
		//    }

		//    if (Nivel6.CboNivel.Text != "" & Array.IndexOf(lista, Nivel6.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text);
		//    }

		//    if (Nivel7.CboNivel.Text != "" & Array.IndexOf(lista, Nivel7.CboNivel.Text) < 0)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text);
		//    }

		//    return StrCondicion;
		//}

		//public string GetIncluirCondicion(string PFiltro)
		//{
		//    string StrCondicion = "";
		//    if (Nivel1.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text);
		//    }

		//    if (Nivel2.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text);
		//    }

		//    if (Nivel3.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text);
		//    }

		//    if (Nivel4.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text);
		//    }

		//    if (Nivel5.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text);
		//    }

		//    if (Nivel6.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text);
		//    }

		//    if (Nivel7.CboNivel.Text == PFiltro)
		//    {
		//        StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text);
		//    }

		//    return StrCondicion;
		//}



		//public string GetCondicion()
		//{
		//	string StrCondicion = "";
		//	if (Nivel1.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text);
		//	}

		//	if (Nivel2.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text);
		//	}

		//	if (Nivel3.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text);
		//	}

		//	if (Nivel4.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text);
		//	}

		//	if (Nivel5.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text);
		//	}

		//	if (Nivel6.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text);
		//	}

		//	if (Nivel7.CboNivel.Text != "")
		//	{
		//		StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text);
		//	}
		//	return StrCondicion;
		//}



		public bool EvaluarGrupo(byte PintNivel)
		{
			switch (PintNivel)
			{
				case 1:
					{
						if (Nivel2.PbolImprime | Nivel3.PbolImprime | Nivel4.PbolImprime | Nivel5.PbolImprime | Nivel6.PbolImprime | Nivel7.PbolImprime)
						{
							return true;
						}

						break;
					}

				case 2:
					{
						if (Nivel3.PbolImprime | Nivel4.PbolImprime | Nivel5.PbolImprime | Nivel6.PbolImprime | Nivel7.PbolImprime)
						{
							return true;
						}

						break;
					}

				case 3:
					{
						if (Nivel4.PbolImprime | Nivel5.PbolImprime | Nivel6.PbolImprime | Nivel7.PbolImprime)
						{
							return true;
						}

						break;
					}

				case 4:
					{
						if (Nivel5.PbolImprime | Nivel6.PbolImprime | Nivel7.PbolImprime)
						{
							return true;
						}

						break;
					}

				case 5:
					{
						if (Nivel6.PbolImprime | Nivel7.PbolImprime)
						{
							return true;
						}

						break;
					}

				case 6:
					{
						if (Nivel7.PbolImprime)
						{
							return true;
						}

						break;
					}
			}

			return false;
		}

		public void EvaluaNivelGrupoNew(byte PintNivel, ref NivelReporte Pnivel, ref bool PNegrilla, ref int PArr, ref string StrCodigo, ref string StrDescripcion, ref string[] Campo)
		{
			StrCodigo = "StrCodigo" + PintNivel;
			StrDescripcion = "StrDescripcion" + PintNivel;
			int j;
			for (j = 1; j <= 9; j++)
				Campo[j] = "StrCampo" + j + PintNivel;
			switch (PintNivel)
			{
				case 1:
					{
						Pnivel = Nivel1;
						break;
					}

				case 2:
					{
						Pnivel = Nivel2;
						break;
					}

				case 3:
					{
						Pnivel = Nivel3;
						break;
					}

				case 4:
					{
						Pnivel = Nivel4;
						break;
					}

				case 5:
					{
						Pnivel = Nivel5;
						break;
					}

				case 6:
					{
						Pnivel = Nivel6;
						break;
					}

				case 7:
					{
						Pnivel = Nivel7;
						break;
					}

				default:
					{
						break;
					}
			}

			PNegrilla = EvaluarGrupo(PintNivel);
			if (PNegrilla == true)
			{
				// PArr = 15
			}
		}

		private void Nivel1_Enter(object sender, EventArgs e)
		{
			Nivel1.CboNivel.BackColor = Color.White;
			Nivel2.CboNivel.BackColor = Color.White;
			Nivel3.CboNivel.BackColor = Color.White;
			Nivel4.CboNivel.BackColor = Color.White;
			Nivel5.CboNivel.BackColor = Color.White;
			Nivel6.CboNivel.BackColor = Color.White;
			Nivel7.CboNivel.BackColor = Color.White;
			VNivel = (NivelReporte)sender;
			VNivel.CboNivel.BackColor = Color.AliceBlue;
		}

		private void Nivel1_GotFocus(object sender, EventArgs e)
		{
		}

		private void CmdSube_Click(object sender, EventArgs e)
		{
			Subir();
			ValidaNivel();
		}

		private void Bajar()
		{
			var NivelR = new NivelReporte();
			var NumNivel = default(int);
			var switchExpr = VNivel.Name;
			switch (switchExpr)
			{
				case "Nivel1":
					{
						NumNivel = 1;
						break;
					}

				case "Nivel2":
					{
						NumNivel = 2;
						break;
					}

				case "Nivel3":
					{
						NumNivel = 3;
						break;
					}

				case "Nivel4":
					{
						NumNivel = 4;
						break;
					}

				case "Nivel5":
					{
						NumNivel = 5;
						break;
					}

				case "Nivel6":
					{
						NumNivel = 6;
						break;
					}

				case "Nivel7":
					{
						NumNivel = 7;
						break;
					}
			}

			if (NumNivel < VItems)
			{
				switch (NumNivel)
				{
					case 1:
						{
							NivelR = Nivel2;
							break;
						}

					case 2:
						{
							NivelR = Nivel3;
							break;
						}

					case 3:
						{
							NivelR = Nivel4;
							break;
						}

					case 4:
						{
							NivelR = Nivel5;
							break;
						}

					case 5:
						{
							NivelR = Nivel6;
							break;
						}

					case 6:
						{
							NivelR = Nivel7;
							break;
						}

					case 7:
						{
							NivelR = Nivel1;
							break;
						}
				}

				Cambiar(VNivel, NivelR);
			}
		}

		private void Subir()
		{
			var NivelR = new NivelReporte();
			var NumNivel = default(int);
			var switchExpr = VNivel.Name;
			switch (switchExpr)
			{
				case "Nivel1":
					{
						NumNivel = 1;
						break;
					}

				case "Nivel2":
					{
						NumNivel = 2;
						break;
					}

				case "Nivel3":
					{
						NumNivel = 3;
						break;
					}

				case "Nivel4":
					{
						NumNivel = 4;
						break;
					}

				case "Nivel5":
					{
						NumNivel = 5;
						break;
					}

				case "Nivel6":
					{
						NumNivel = 6;
						break;
					}

				case "Nivel7":
					{
						NumNivel = 7;
						break;
					}
			}

			if (NumNivel > 1)
			{
				switch (NumNivel)
				{
					case 1:
						{
							NivelR = Nivel7;
							break;
						}

					case 2:
						{
							NivelR = Nivel1;
							break;
						}

					case 3:
						{
							NivelR = Nivel2;
							break;
						}

					case 4:
						{
							NivelR = Nivel3;
							break;
						}

					case 5:
						{
							NivelR = Nivel4;
							break;
						}

					case 6:
						{
							NivelR = Nivel5;
							break;
						}

					case 7:
						{
							NivelR = Nivel6;
							break;
						}
				}

				Cambiar(VNivel, NivelR);
			}
		}

		private void Cambiar(NivelReporte NivD, NivelReporte NivO)
		{
			var Niv = new NivelReporte();
			Niv.CboNivel.Text = NivO.CboNivel.Text;
			Niv.ChkMuestra.Checked = NivO.ChkMuestra.Checked;
			Niv.Combo.TxtClave.Text = NivO.Combo.TxtClave.Text;
			Niv.ChkSp.Checked = NivO.ChkSp.Checked;
			Niv.ChkRepite.Checked = NivO.ChkRepite.Checked;
			Niv.CboBorde.EditValue = NivO.CboBorde.EditValue;
			Niv.TxtAlto.EditValue = NivO.TxtAlto.EditValue;
			Niv.CboOrdenC.Text = NivO.CboOrdenC.Text;
			Niv.ChkAsc.Checked = NivO.ChkAsc.Checked;
			NivO.CboNivel.Text = NivD.CboNivel.Text;
			NivO.ChkMuestra.Checked = NivD.ChkMuestra.Checked;
			NivO.Combo.TxtClave.Text = NivD.Combo.TxtClave.Text;
			NivO.ChkSp.Checked = NivD.ChkSp.Checked;
			NivO.ChkRepite.Checked = NivD.ChkRepite.Checked;
			NivO.CboBorde.EditValue = NivD.CboBorde.EditValue;
			NivO.TxtAlto.EditValue = NivD.TxtAlto.EditValue;
			NivO.CboOrdenC.Text = NivD.CboOrdenC.Text;
			NivO.ChkAsc.Checked = NivD.ChkAsc.Checked;
			NivD.CboNivel.Text = Niv.CboNivel.Text;
			NivD.ChkMuestra.Checked = Niv.ChkMuestra.Checked;
			NivD.Combo.TxtClave.Text = Niv.Combo.TxtClave.Text;
			NivD.ChkSp.Checked = Niv.ChkSp.Checked;
			NivD.ChkRepite.Checked = Niv.ChkRepite.Checked;
			NivD.CboBorde.EditValue = Niv.CboBorde.EditValue;
			NivD.TxtAlto.EditValue = Niv.TxtAlto.EditValue;
			NivD.CboOrdenC.Text = Niv.CboOrdenC.Text;
			NivD.ChkAsc.Checked = Niv.ChkAsc.Checked;
			VNivel = NivO;
			NivO.CboNivel.BackColor = Color.AliceBlue;
			NivD.CboNivel.BackColor = Color.White;
		}

		private void CmdBaja_Click(object sender, EventArgs e)
		{
			Bajar();
			ValidaNivel();
		}

		public void VaciarCampos()
		{
			ACampos = null;
		}

		public bool LimpiarCampos(int J)
		{
			ACampos[J].StrCampoC = "";
			ACampos[J].StrCampoD = "";
			ACampos[J].StrCampoO = "";
			ACampos[J].StrCampo1 = "";
			ACampos[J].StrCampo2 = "";
			ACampos[J].StrCampo3 = "";
			ACampos[J].StrCampo4 = "";
			ACampos[J].StrCampo5 = "";
			ACampos[J].StrCampo6 = "";
			ACampos[J].StrCampo7 = "";
			ACampos[J].StrCampo8 = "";
			ACampos[J].StrCampo9 = "";
			ACampos[J].StrCampo10 = "";
			ACampos[J].StrCampo11 = "";
			ACampos[J].StrCampo12 = "";
			ACampos[J].StrCampo13 = "";
			ACampos[J].StrCampo14 = "";
			ACampos[J].StrCampo15 = "";
			ACampos[J].StrCampoDO = "";
			ACampos[J].StrCampoDCA = "";
			ACampos[J].StrCampoDD = "";
			ACampos[J].StrCampoD1 = "";
			return true;
		}

		//public void ValidaCamposSel(int J, HgiInforme PInforme)
		//{

		//    if (AGrupoRep[J].Muestra == false & PInforme.ChkAgrupaSeccion1.Checked == false)
		//    {
		//        LimpiarCampos(J);
		//    }
		//}

		//JAFM
		//public HgiComboTabla GetTabla(string PTabla)
		//{
		//    if (Nivel1.Combo.Tabla == PTabla)
		//    {
		//        return Nivel1.Combo;
		//    }

		//    if (Nivel2.Combo.Tabla == PTabla)
		//    {
		//        return Nivel2.Combo;
		//    }

		//    if (Nivel3.Combo.Tabla == PTabla)
		//    {
		//        return Nivel3.Combo;
		//    }

		//    if (Nivel4.Combo.Tabla == PTabla)
		//    {
		//        return Nivel4.Combo;
		//    }

		//    if (Nivel5.Combo.Tabla == PTabla)
		//    {
		//        return Nivel5.Combo;
		//    }

		//    if (Nivel6.Combo.Tabla == PTabla)
		//    {
		//        return Nivel6.Combo;
		//    }

		//    if (Nivel7.Combo.Tabla == PTabla)
		//    {
		//        return Nivel7.Combo;
		//    }

		//    return default;
		//}

		public void ValidaCamposSel(int J)
		{
			if (AGrupoRep[J].Muestra == false)
			{
				LimpiarCampos(J);
			}
		}

		public bool ValidaCampos(string Pinforme, string PCampo)
		{
			bool ValidaCamposRet = false;
			int j;
			ValidaCamposRet = true;
			try
			{
				var loopTo = (int)VItems;
				for (j = 1; j <= loopTo; j++)
				{
					LimpiarCampos(j);
					if (!string.IsNullOrEmpty(AGrupoRep[j].Campo))
					{
						{
							var withBlock = ACampos[j];
							switch (Pinforme)
							{
								case "Comprobante Informe Diario":
								case "Comprobante Informe Diario-T":
									{
										var switchExpr = AGrupoRep[j].Campo;
										switch (switchExpr)
										{
											case "Tarifa Iva":
												{
													if ((AGrupoRep[j].Texto ?? "") != "*")
													{
														ValidaCamposRet = false;
													}

													break;
												}
										}

										break;
									}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}

			return ValidaCamposRet;
		}

		public bool XValidaCampos(ref GruposReporte PGrupoReporte, string Pinforme, string PCampo)
		{
			bool XValidaCamposRet = false;
			int j;
			XValidaCamposRet = true;
			try
			{
				var loopTo = (int)PGrupoReporte.VItems;
				for (j = 1; j <= loopTo; j++)
				{
					PGrupoReporte.LimpiarCampos(j);
					if (!string.IsNullOrEmpty(PGrupoReporte.AGrupoRep[j].Campo))
					{
						{
							var withBlock = PGrupoReporte.ACampos[j];
							switch (Pinforme)
							{
								case "Comprobante Informe Diario":
								case "Comprobante Informe Diario-T":
									{
										var switchExpr = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr)
										{
											case "Tarifa Iva":
												{
													if ((PGrupoReporte.AGrupoRep[j].Texto ?? "") != "*")
													{
														XValidaCamposRet = false;
													}

													break;
												}

											case "":
												{
													break;
												}

											default:
												{
													withBlock.StrCampoC = " TblDocumentos.IntDocumento ";
													//JAFM Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
													break;
												}
										}

										break;
									}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}

			return XValidaCamposRet;
		}

		public string GetIncluirCondicion(string PFiltro)
		{
			string StrCondicion = "";
			if (Nivel1.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text);
			if (Nivel2.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text);
			if (Nivel3.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text);
			if (Nivel4.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text);
			if (Nivel5.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text);
			if (Nivel6.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text);
			if (Nivel7.CboNivel.Text == PFiltro)
				StrCondicion += Cl_Informes.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text);
			return StrCondicion;
		}

	}
}
