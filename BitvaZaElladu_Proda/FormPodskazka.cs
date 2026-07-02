using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BitvaZaElladu_Proda
{
    public partial class FormPodskazka : Form
    {
        public FormPodskazka()
        {
            InitializeComponent();
        }

        public int cenaPocrasProvIgrok, cenaPocrasKrepostIgrok, cenaPocrasPortIgrok, cenaPocrasKrepostSPortIgrok, ZagruzkaTop, ZagruzkaLeft;

        private void FormPodskazka_Load(object sender, EventArgs e)
        {
            this.Left = ZagruzkaLeft;
            this.Top = ZagruzkaTop;

            richTextTip.Text = "Типъ" + "\n" + "Провинцiя" + "\n" + "Портъ" + "\n" + "Крѣпость" + "\n" + "Крѣпость съ Портомъ";
            richTextCena.Text = "Цена" + "\n" + cenaPocrasProvIgrok + "\n" + cenaPocrasPortIgrok + "\n" + cenaPocrasKrepostIgrok + "\n" + cenaPocrasKrepostSPortIgrok;
        }
    }
}
