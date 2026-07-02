using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BitzaZaOstrov_NoviePravila
{
    public partial class FormODohode : Form
    {
        public FormODohode()
        {
            InitializeComponent();
        }

        string strOblast = "Область" + "\n", strProvinciiIz = "Провинцій изъ" + "\n", strVOD = "Въ ОД" + "\n";
        public string strDohodKrasOblast, strDohodKrasProvinciiIz, strDohodKrasVOD, strDohodSinOblast, strDohodSinProvinciiIz, strDohodSinVOD, strNazvanie;
        public int Igrok, ZagruzkaTop, ZagruzkaLeft;

        private void FormODohode_Load(object sender, EventArgs e)
        {
            this.Text = strNazvanie;

            this.Top = ZagruzkaTop;
            this.Left = ZagruzkaLeft;

            if (Igrok == 1)
            {
                strOblast += strDohodKrasOblast;
                strProvinciiIz += strDohodKrasProvinciiIz;
                strVOD += strDohodKrasVOD;
            }

            if (Igrok == 2)
            {
                strOblast += strDohodSinOblast;
                strProvinciiIz += strDohodSinProvinciiIz;
                strVOD += strDohodSinVOD;
            }

            richTextOblasti.Text = strOblast;
            richTextIZ.Text = strProvinciiIz;
            richTextVOD.Text = strVOD;
        }
    }
}
