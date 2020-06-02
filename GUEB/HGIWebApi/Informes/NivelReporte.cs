using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;



public class NivelReporte
{


    public NivelReporte()
    {

        CboNivelClass CboNivel = new CboNivelClass();
        this.CboNivel = CboNivel;

        CboBordeClass CboBorde = new CboBordeClass();
        this.CboBorde = CboBorde;

        CboOrdenClass CboOrden = new CboOrdenClass();
        this.CboOrdenC = CboOrden;

        ChkMuestraClass ChkMuestra = new ChkMuestraClass();
        this.ChkMuestra = ChkMuestra;

        ComboClass Combo = new ComboClass();
        this.Combo = Combo;

        TxtAltoClass TxtAlto = new TxtAltoClass();
        this.TxtAlto = TxtAlto;

        ChkRepiteClass ChkRepite = new ChkRepiteClass();
        this.ChkRepite = ChkRepite;


        ChkAscClass ChkAsc = new ChkAscClass();
        this.ChkAsc = ChkAsc;

        ChkSpClass ChkSp = new ChkSpClass();
        this.ChkSp = ChkSp;


		
       
        //JAFM
        //// Llamada necesaria para el Diseñador de Windows Forms.
        //InitializeComponent();
        //// Combo.TxtClave.Text = "*"
        //Combo.LblNombre.Visible = false;
        //this.ChkMuestra.Checked = false;

        //// Agregue cualquier inicialización después de la llamada a InitializeComponent().

    }

    public bool PbolImprime;
    public object frm;

    public event CambiaNivelEventHandler CambiaNivel;

    public delegate void CambiaNivelEventHandler(object Sender);

    public void ValidarSecciones()
    {
        //JAFM
        //PbolImprime = false;
        //if (ChkMuestra.Checked == true)
        //{
        //    PbolImprime = true;
        //}
    }

    private void ChkMuestra_CheckedChanged(object sender, EventArgs e)
    {
        //JAFM
        //try
        //{
        //    if (ChkMuestra.Checked == true & this.CboNivel.Text == "")
        //    {
        //        ChkMuestra.Checked = false;
        //    }

        //    this.ChkSp.Enabled = ChkMuestra.Checked;
        //    this.ChkRepite.Enabled = ChkMuestra.Checked;
        //    this.CboBorde.Enabled = ChkMuestra.Checked;
        //    this.CboOrdenC.Enabled = ChkMuestra.Checked;
        //    this.ChkAsc.Enabled = ChkMuestra.Checked;
        //    this.TxtAlto.Enabled = ChkMuestra.Checked;
        //    CambiaNivel?.Invoke(sender);
        //}
        //catch (Exception ex)
        //{
        //}
    }



    private void CboNivel_Cambia(object sender, EventArgs e)
    {
        CambiaNivel?.Invoke(sender);
    }

    //JAFM
    //private void CboNivel_KeyDown(object sender, Global.System.Windows.Forms.KeyEventArgs e)
    //{
    //    if (e.KeyCode == Keys.Delete)
    //    {
    //        CboNivel.Text = null;
    //        ChkMuestra.Checked = false;
    //        Combo.TxtClave.Text = "";
    //        CboOrdenC.Text = null;
    //        TxtAlto.Text = 15;
    //        CambiaNivel?.Invoke(sender);
    //    }
    //}

    //private void CboNivel_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        frm.Llenarcombo(this);
    //    }
    //    catch (Exception )
    //    {
    //    }
    //}

    public bool Visible { get; set; }
    public string Name { get; set; }

    public CboOrdenClass CboOrdenC { get; set; }
    public class CboOrdenClass
    {
        public CboOrdenClass()
        {
            this.Text = string.Empty;
        }
        public string Text { get; set; }
    }

    public ChkAscClass ChkAsc { get; set; }
    public class ChkAscClass
    {
        public ChkAscClass()
        {
            this.Checked = false;
        }
        public bool Checked { get; set; }
    }

    public ChkMuestraClass ChkMuestra { get; set; }
    public class ChkMuestraClass
    {
        public ChkMuestraClass()
        {
            this.Checked = false;
            this.EditValue = false;
        }
        public bool Checked { get; set; }
        public bool EditValue { get; set; }
    }

    public int MyProperty { get; set; }

    public CboNivelClass CboNivel { get; set; }
    public class CboNivelClass
    {
        public CboNivelClass()
        {
            this.Text = string.Empty;
            this.EditValue = false;
            this.BackColor = Color.White;
        }
        public string Text { get; set; }
        public Color BackColor { get; set; }
        public bool EditValue { get; set; }
    }

    public ChkSpClass ChkSp { get; set; }
    public class ChkSpClass
    {
        public ChkSpClass()
        {
            this.Checked = false;
            this.EditValue = false;
        }
        public bool Checked { get; set; }
        public bool EditValue { get; set; }
    }

    public ChkRepiteClass ChkRepite { get; set; }
    public class ChkRepiteClass
    {
        public ChkRepiteClass()
        {
            this.Checked = true;
            this.EditValue = false;
        }
        public bool Checked { get; set; }
        public bool EditValue { get; set; }
    }


    public CboBordeClass CboBorde { get; set; }
    public class CboBordeClass
    {
        public CboBordeClass()
        {
            this.EditValue = 0;
        }
        public byte EditValue { get; set; }
    }


    public TxtAltoClass TxtAlto { get; set; }
    public class TxtAltoClass
    {
        public TxtAltoClass()
        {
            this.Text = string.Empty;
            this.EditValue = 0;
        }
        public int EditValue { get; set; }
        public string Text { get; set; }
    }


    public ComboClass Combo { get; set; }
    public class ComboClass
    {
        public TxtClaveClass TxtClave { get; set; }
        public LblNombreClass LblNombre { get; set; }
		public string Tabla { get; set; }

		public class TxtClaveClass
        {
            public TxtClaveClass()
            {
                this.Text = string.Empty;
            }
            public string Text { get; set; }
        }
        public class LblNombreClass
        {
            public LblNombreClass()
            {
                this.Text = string.Empty;
            }
            public string Text { get; set; }
        }
		
	}






}