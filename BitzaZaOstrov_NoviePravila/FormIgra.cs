using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace BitzaZaOstrov_NoviePravila
{
    public partial class FormIgra : Form
    {
        public FormIgra()
        {
            InitializeComponent();
        }

        int[,] DannieProvincii = // Nomer NovaX NovaY NovaWidth NovaHeight A R G B Tip
{
    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
    { 1, 356, 18, 445, 94, 255, 89, 97, 255, 1},
    { 2, 145, 32, 227, 95, 255, 255, 194, 145, 3},
    { 3, 225, 43, 293, 103, 255, 236, 153, 255, 0},
    { 4, 80, 67, 143, 132, 255, 176, 119, 255, 2},
    { 5, 391, 76, 487, 222, 255, 255, 243, 117, 0},
    { 6, 49, 80, 96, 151, 255, 255, 65, 2, 0},
    { 7, 205, 92, 299, 146, 255, 66, 239, 255, 0},
    { 8, 347, 112, 428, 195, 255, 252, 255, 204, 0},
    { 9, 161, 116, 238, 194, 255, 255, 137, 231, 0},
    { 10, 274, 119, 397, 239, 255, 201, 102, 255, 0},
    { 11, 95, 122, 167, 193, 255, 206, 255, 132, 0},
    { 12, 40, 137, 118, 238, 255, 168, 155, 255, 0},
    { 13, 201, 139, 303, 241, 255, 255, 145, 150, 1},
    { 14, 106, 177, 180, 259, 255, 255, 66, 94, 0},
    { 15, 320, 217, 428, 293, 255, 116, 255, 61, 0},
    { 16, 236, 219, 345, 314, 255, 73, 63, 255, 0},
    { 17, 45, 230, 151, 303, 255, 255, 119, 200, 1},
    { 18, 145, 247, 229, 301, 255, 255, 215, 58, 0},
    { 19, 221, 268, 326, 342, 255, 255, 89, 105, 1},
    { 20, 281, 289, 383, 355, 255, 255, 150, 89, 0}
};

        int[,] OblastZapad =
{
    { 0, 0, 0, 0, 0},
    { 255, 176, 119, 255, 0},
    { 255, 255, 65, 2, 0},
    { 255, 206, 255, 132, 0},
    { 255, 168, 155, 255, 0},
    { 255, 255, 66, 94, 1},
    { 255, 255, 119, 200, 1},
    { 255, 255, 215, 58, 1}
};

        int[,] OblastCenter =
        {
    { 0, 0, 0, 0, 0},
    { 255, 255, 194, 145, 0},
    { 255, 236, 153, 255, 0},
    { 255, 66, 239, 255, 0},
    { 255, 255, 137, 231, 0},
    { 255, 255, 145, 150, 0},
    { 255, 73, 63, 255, 0},
    { 255, 255, 89, 105, 0}
};

    int[,] OblastVostok =
        {
    { 0, 0, 0, 0, 0},
    { 255, 89, 97, 255, 2},
    { 255, 255, 243, 117, 2},
    { 255, 252, 255, 204, 2},
    { 255, 201, 102, 255, 0},
    { 255, 116, 255, 61, 0},
    { 255, 255, 150, 89, 0}
};

        int[,] OblastiDannie =
        {
    { 0, 0, 0, 0, 0, 0, 0, 0},
    { 255, 0, 148, 255, 6, 0, 3, 0},
    { 255, 128, 128, 128, 7, 0, 0, 0},
    { 255, 255, 0, 0, 7, 3, 0, 0}
};

        int[,] IgrokiDannie =
        {
            { 0, 0, 0, 0, 0}, //A R G B KolichestvoOD
            { 255, 255, 0, 0, 0 },
            { 255, 0, 148, 255, 0}
        };

        int[][] Provincii = new int[21][];

        Color Granicha = Color.FromArgb(255, 0, 0, 0);
        Color More = Color.FromArgb(255, 12, 74, 127);
        Color Pystoch = Color.FromArgb(255, 64, 64, 64);
        Color Beli = Color.FromArgb(255, 255, 255, 255);
        Color cvetKras = Color.FromArgb(255, 255, 0, 0);
        Color cvetSin = Color.FromArgb(255, 0, 148, 255);
        Color cvetIgrok;
        Color cvetOblastZapad = Color.FromArgb(255, 255, 0, 0);
        Color cvetOblastCenter = Color.FromArgb(255, 128, 128, 128);
        Color cvetOblastVostok = Color.FromArgb(255, 0, 148, 255);
        Color Pustota = Color.FromArgb(0, 0, 0, 0);
        Color cvetPort = Color.FromArgb(255, 0, 148, 255);
        Color cvetKreposti = Color.FromArgb(255, 128, 128, 128);
        Color cvetKrepostiSPortami = Color.FromArgb(255, 130, 85, 130);

        Bitmap BitIgra;

        Bitmap BitSpecProvincii = new Bitmap(Properties.Resources.BitvaZaOstrov_SpecProvincii);

        Bitmap BitProvincii = new Bitmap(Properties.Resources.BitvaZaOstrov_Provincii);

        Bitmap BitPostroiki = new Bitmap(Properties.Resources.BitvaZaOstrov_Postroiki);

        FormODohode formODohode;

        //ОД
        //Провинція - 2 ОД
        //Портъ - 5 ОД
        //Крѣпость - 10 ОД
        //Крѣпость съ Портомъ - 15 ОД

        string strKras = "Красные", strSin = "Синіе", strOblastZapadUiu = "Западную Область", strOblastCenterUiu = "Центральную Область", strOblastVostokUiu = "Восточную Область", strOblastZapad = "Западная Область", strOblastCenter = "Центральная Область", strOblastVostok = "Восточная Область", strDohodKrasOblast = "", strDohodKrasProvinciiIz = "", strDohodKrasVOD = "", strDohodSinOblast = "", strDohodSinProvinciiIz = "", strDohodSinVOD = "";

        int OblastZapadKontrol = 0, OblastCenterKontrol = 0, OblastVostokKontrol = 0, IgrokKras = 3, IgrokSin = 3, Znachenie, Igrok, DohodKras = 0, DohodSin = 0, OblastNomer, Porajenie = 0, Pobeda = 0;

        private void pictureIgra_MouseDown(object sender, MouseEventArgs e)
        {
            Color cvetIgraNazatie = BitIgra.GetPixel(e.X, e.Y);

            if (cvetIgraNazatie == cvetIgrok)
            {
                if(cvetIgraNazatie == cvetKras)
                {
                    MessageBox.Show("Это наша зелмя!");
                }
                if(cvetIgraNazatie == cvetSin)
                {
                    MessageBox.Show("Это ваша провинцiя");
                }
            }
            else
            {
                if (cvetIgraNazatie != Pystoch && cvetIgraNazatie != Granicha && cvetIgraNazatie != More)
                {
                    //Проверка связи

                    Color cvetProvinciiNazatie = BitProvincii.GetPixel(e.X, e.Y);

                    Color cvetSpecProvincia = BitSpecProvincii.GetPixel(e.X, e.Y);

                    bool SvaziEst = false;

                    bool DlaProvincii = cvetSpecProvincia == Beli && IgrokiDannie[Igrok, 4] >= 2;

                    bool DlaPortov = cvetSpecProvincia == cvetPort && IgrokiDannie[Igrok, 4] >= 5;

                    bool DlaKreposei = cvetSpecProvincia == cvetKreposti && IgrokiDannie[Igrok, 4] >= 10;

                    bool DlaKreposeiSPortom = cvetSpecProvincia == cvetKrepostiSPortami && IgrokiDannie[Igrok, 4] >= 15;

                    for (int d = 0; d < DannieProvincii.GetLength(0); d++)
                    {
                        Color DannieCvet = Color.FromArgb(DannieProvincii[d, 5], DannieProvincii[d, 6], DannieProvincii[d, 7], DannieProvincii[d, 8]);

                        if (cvetProvinciiNazatie == DannieCvet)
                        {
                            for (int sy = DannieProvincii[d, 2]; sy < DannieProvincii[d, 4]; sy++)
                            {
                                for (int sx = DannieProvincii[d, 1]; sx < DannieProvincii[d, 3]; sx++)
                                {
                                    Color SvaziProverka = BitProvincii.GetPixel(sx, sy);

                                    Color SvaziIgrok = BitIgra.GetPixel(sx, sy);

                                    if (SvaziProverka != cvetProvinciiNazatie && SvaziProverka != Pystoch && SvaziProverka != More && SvaziProverka != Granicha && SvaziIgrok == cvetIgrok)
                                    {
                                        for (int s = 1; s < Provincii[d].Length; s++)
                                        {
                                            int NomerProvincii = Provincii[d][s];

                                            Color GranicaSvaz = Color.FromArgb(DannieProvincii[NomerProvincii, 5], DannieProvincii[NomerProvincii, 6], DannieProvincii[NomerProvincii, 7], DannieProvincii[NomerProvincii, 8]);

                                            if (GranicaSvaz == SvaziProverka)
                                            {
                                                SvaziEst = true;

                                                break;
                                            }
                                        }

                                        if (SvaziEst) break;
                                    }
                                }

                                if (SvaziEst) break;
                            }
                        }

                        if (SvaziEst) break;
                    }

                    if (SvaziEst)
                    {
                        if (DlaProvincii || DlaPortov || DlaKreposei || DlaKreposeiSPortom)
                        {
                            if(DlaProvincii) IgrokiDannie[Igrok, 4] -= 2;
                            if (DlaPortov) IgrokiDannie[Igrok, 4] -= 5;
                            if (DlaKreposei) IgrokiDannie[Igrok, 4] -= 10;
                            if (DlaKreposeiSPortom) IgrokiDannie[Igrok, 4] -= 15;

                            Color cvetProvincia = BitProvincii.GetPixel(e.X, e.Y);

                            Color cvetOblast = (Properties.Resources.BitvaZaOstrov_Oblasti as Bitmap).GetPixel(e.X, e.Y);

                            int[,] Oblast = new int[1, 4];

                            if (cvetOblast == cvetOblastZapad)
                            {
                                OblastNomer = 3;
                                Oblast = OblastZapad;
                            }
                            if (cvetOblast == cvetOblastCenter)
                            {
                                OblastNomer = 2;
                                Oblast = OblastCenter;
                            }
                            if (cvetOblast == cvetOblastVostok)
                            {
                                OblastNomer = 1;
                                Oblast = OblastVostok;
                            }

                            if (cvetIgraNazatie != Beli)
                            {
                                if (cvetIgraNazatie == cvetSin && Igrok == 1)
                                {
                                    OblastiDannie[OblastNomer, 6]--;
                                    IgrokSin--;
                                }
                                if (cvetIgraNazatie == cvetKras && Igrok == 2)
                                {
                                    OblastiDannie[OblastNomer, 5]--;
                                    IgrokKras--;
                                }
                            }

                            for (int i = 0; i < Oblast.GetLength(0); i++)
                            {
                                Color cvetSravnenia = Color.FromArgb(Oblast[i, 0], Oblast[i, 1], Oblast[i, 2], Oblast[i, 3]);

                                if (cvetSravnenia == cvetProvincia)
                                {
                                    Oblast[i, 4] = Igrok;

                                    for (int j = 0; j < Oblast.GetLength(0); j++)
                                    {
                                        if (Oblast[j, 4] != Igrok && j != 0)
                                        {

                                            //Здесь можно написать о потере контроля надъ Областью

                                            if (cvetOblast == cvetOblastZapad)
                                            {
                                                OblastZapadKontrol = 0;
                                                OblastiDannie[OblastNomer, 7] = 0;
                                            }
                                            if (cvetOblast == cvetOblastCenter)
                                            {
                                                OblastCenterKontrol = 0;
                                                OblastiDannie[OblastNomer, 7] = 0;
                                            }
                                            if (cvetOblast == cvetOblastVostok)
                                            {
                                                OblastVostokKontrol = 0;
                                                OblastiDannie[OblastNomer, 7] = 0;
                                            }
                                            break;
                                        }
                                        if (Oblast[j, 4] == Igrok && j == Oblast.GetLength(0) - 1)
                                        {
                                            if (cvetOblast == cvetOblastZapad)
                                            {
                                                OblastZapadKontrol = Igrok;
                                                OblastiDannie[OblastNomer, 7] = Igrok;
                                            }
                                            if (cvetOblast == cvetOblastCenter)
                                            {
                                                OblastCenterKontrol = Igrok;
                                                OblastiDannie[OblastNomer, 7] = Igrok;
                                            }
                                            if (cvetOblast == cvetOblastVostok)
                                            {
                                                OblastVostokKontrol = Igrok;
                                                OblastiDannie[OblastNomer, 7] = Igrok;
                                            }

                                            break;
                                        }
                                    }

                                    switch (Igrok)
                                    {
                                        case 1:
                                            IgrokKras++;
                                            OblastiDannie[OblastNomer, 5]++;
                                            strDohodKrasOblast = "";
                                            strDohodKrasProvinciiIz = "";
                                            strDohodKrasVOD = "";
                                            ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodKrasOblast, ref strDohodKrasProvinciiIz, ref strDohodKrasVOD, 5, 0, ref DohodKras);
                                            break;
                                        case 2:
                                            IgrokSin++;
                                            OblastiDannie[OblastNomer, 6]++;
                                            strDohodSinOblast = "";
                                            strDohodSinProvinciiIz = "";
                                            strDohodSinVOD = "";
                                            ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodSinOblast, ref strDohodSinProvinciiIz, ref strDohodSinVOD, 6, 0, ref DohodSin);
                                            break;
                                    }

                                    int RisovanieX = 0;

                                    int RisovanieY = 0;

                                    int RisovaniWidth = 10;

                                    int RisovanieHeight = 10;

                                    for (int danprov = 0; danprov < DannieProvincii.GetLength(0); danprov++)
                                    {
                                        Color cvetProvinciiDlaSravnenia = Color.FromArgb(DannieProvincii[danprov, 5], DannieProvincii[danprov, 6], DannieProvincii[danprov, 7], DannieProvincii[danprov, 8]);

                                        if(cvetProvincia == cvetProvinciiDlaSravnenia)
                                        {
                                            RisovanieX = DannieProvincii[danprov, 1];

                                            RisovanieY = DannieProvincii[danprov, 2];

                                            RisovaniWidth = DannieProvincii[danprov, 3];

                                            RisovanieHeight = DannieProvincii[danprov, 4];

                                            break;
                                        }
                                    }

                                    Bitmap BitProvincia = new Bitmap(BitProvincii.Width, BitProvincii.Height);

                                    for (int y = RisovanieY; y < RisovanieHeight; y++)
                                    {
                                        for (int x = RisovanieX; x < RisovaniWidth; x++)
                                        {
                                            Color cvetPerekrass = BitProvincii.GetPixel(x, y);

                                            if (cvetPerekrass == cvetProvincia)
                                            {
                                                BitProvincia.SetPixel(x, y, cvetIgrok);
                                            }
                                            else
                                            {
                                                BitProvincia.SetPixel(x, y, Pustota);
                                            }
                                        }
                                    }

                                    if (cvetOblast == cvetOblastZapad) OblastZapad = Oblast;
                                    if (cvetOblast == cvetOblastCenter) OblastCenter = Oblast;
                                    if (cvetOblast == cvetOblastVostok) OblastVostok = Oblast;

                                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];

                                    Bitmap BitNovusIgra = new Bitmap(BitIgra);
                                    Graphics grapNovusIgra = Graphics.FromImage(BitNovusIgra);
                                    grapNovusIgra.CompositingMode = CompositingMode.SourceOver;

                                    //grapNovusIgra.DrawImage(BitIgra, 0, 0);
                                    grapNovusIgra.DrawImage(BitProvincia, 0, 0);

                                    BitIgra = BitNovusIgra;

                                    Bitmap BitFinal = new Bitmap(BitIgra);

                                    Graphics grapFinal = Graphics.FromImage(BitFinal);
                                    grapFinal.CompositingMode = CompositingMode.SourceOver;

                                    grapFinal.DrawImage(BitIgra, 0, 0);
                                    grapFinal.DrawImage(BitPostroiki, 0, 0);

                                    pictureIgra.Image = BitFinal;

                                    switch (Igrok)
                                    {
                                        case 1:
                                            if (cvetOblast == cvetOblastZapad && OblastZapadKontrol == Igrok) MessageBox.Show(strKras + " контролируютъ " + strOblastZapadUiu);
                                            if (cvetOblast == cvetOblastCenter && OblastCenterKontrol == Igrok) MessageBox.Show(strKras + " контролируютъ " + strOblastCenterUiu);
                                            if (cvetOblast == cvetOblastVostok && OblastVostokKontrol == Igrok) MessageBox.Show(strKras + " контролируютъ " + strOblastVostokUiu);
                                            break;
                                        case 2:
                                            if (cvetOblast == cvetOblastZapad && OblastZapadKontrol == Igrok) MessageBox.Show(strSin + " контролируютъ " + strOblastZapadUiu);
                                            if (cvetOblast == cvetOblastCenter && OblastCenterKontrol == Igrok) MessageBox.Show(strSin + " контролируютъ " + strOblastCenterUiu);
                                            if (cvetOblast == cvetOblastVostok && OblastVostokKontrol == Igrok) MessageBox.Show(strSin + " контролируютъ " + strOblastVostokUiu);
                                            break;
                                    }

                                    break;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Вамъ не хватаетъ Очковъ Действiй");
                        }
                    }
                }
            }

            if (IgrokKras == 20) Pobeda = 1;
            if (IgrokSin == 20) Pobeda = 2;

            if (IgrokSin == 0 && Porajenie != 1)
            {
                MessageBox.Show("Синіе Проіграли, Красные Одержали Побѣду");
                Porajenie = 1;
            }
            if (IgrokKras == 0 && Porajenie != 2)
            {
                MessageBox.Show("Красные Проіграли, Синіе Одержали Побѣду");
                Porajenie = 2;
            }

        }

        private void buttonNoviHod_Click(object sender, EventArgs e)
        {
            pictureBrosok.Image = Properties.Resources.Niet;

            if (Pobeda == 0)
            {
                switch (Igrok)
                {
                    case 1:
                        if (IgrokSin > 0)
                        {
                            Igrok++;
                            cvetIgrok = cvetSin;
                            labelIgrok.Text = strSin;
                            labelIgrok.BackColor = cvetIgrok;
                            labelIgrok.Left = pictureIgra.Width + pictureFlag.Width / 2 - labelIgrok.Width / 2;
                            //Расчётъ доходовъ синего
                            strDohodSinOblast = "";
                            strDohodSinProvinciiIz = "";
                            strDohodSinVOD = "";
                            ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodSinOblast, ref strDohodSinProvinciiIz, ref strDohodSinVOD, 6, 1, ref DohodSin);

                            IgrokiDannie[Igrok, 4] += DohodSin;

                        }
                        else
                        {
                            //Перехода не будетъ, а расчётъ будетъ
                            labelIgrok.Text = strKras;
                            labelIgrok.BackColor = cvetIgrok;
                            labelIgrok.Left = pictureIgra.Width + pictureFlag.Width / 2 - labelIgrok.Width / 2;
                            strDohodKrasOblast = "";
                            strDohodKrasProvinciiIz = "";
                            strDohodKrasVOD = "";
                            ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodKrasOblast, ref strDohodKrasProvinciiIz, ref strDohodKrasVOD, 5, 1, ref DohodKras);

                            IgrokiDannie[Igrok, 4] += DohodKras;
                        }
                        break;
                    case 2:
                        if (IgrokKras > 0)
                        {
                            Igrok = 1;
                            cvetIgrok = cvetKras;
                            labelIgrok.Text = strKras;
                            labelIgrok.BackColor = cvetIgrok;
                            labelIgrok.Left = pictureIgra.Width + pictureFlag.Width / 2 - labelIgrok.Width / 2;
                            //Расчётъ доходовъ Красного
                            strDohodKrasOblast = "";
                            strDohodKrasProvinciiIz = "";
                            strDohodKrasVOD = "";
                            ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodKrasOblast, ref strDohodKrasProvinciiIz, ref strDohodKrasVOD, 5, 1, ref DohodKras);

                            IgrokiDannie[Igrok, 4] += DohodKras;
                        }
                        else
                        {
                            labelIgrok.Text = strSin;
                            labelIgrok.BackColor = cvetIgrok;
                            labelIgrok.Left = pictureIgra.Width + pictureFlag.Width / 2 - labelIgrok.Width / 2;
                            strDohodSinOblast = "";
                            strDohodSinProvinciiIz = "";
                            strDohodSinVOD = "";
                            ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodSinOblast, ref strDohodSinProvinciiIz, ref strDohodSinVOD, 6, 1, ref DohodSin);

                            IgrokiDannie[Igrok, 4] += DohodSin;
                        }
                        break;
                }

                labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];

                Color IgrokCvet = Color.FromArgb(IgrokiDannie[Igrok, 0], IgrokiDannie[Igrok, 1], IgrokiDannie[Igrok, 2], IgrokiDannie[Igrok, 3]);

                DohodKras = 0;

                DohodSin = 0;

                buttonBrosok.Enabled = true;

                buttonNoviHod.Enabled = false;

                pictureFlag.BackColor = IgrokCvet;
            }
            else if (Pobeda == 1)
            {
                MessageBox.Show("​Красные​ Побѣдили. ​Разогнали​ ​Воеводъ​, и на Тихомъ Океанѣ свой закончили походъ!");
                this.Close();
            }
            else if (Pobeda == 2)
            {
                MessageBox.Show("​Синіе Побѣдили. Слався, слався ты Родная земля моя!");
                this.Close();
            }
        }

        private void buttonBrosok_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            Znachenie = rnd.Next(1, 7);

            switch (Znachenie)
            {
                case 1:
                    pictureBrosok.Image = Properties.Resources.Odin;

                    IgrokiDannie[Igrok, 4] += 1;

                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];

                    break;

                case 2:
                    pictureBrosok.Image = Properties.Resources.Dwa;

                    IgrokiDannie[Igrok, 4] += 2;

                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];

                    break;

                case 3:
                    pictureBrosok.Image = Properties.Resources.Tri;

                    IgrokiDannie[Igrok, 4] += 3;

                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];

                    break;

                case 4:
                    pictureBrosok.Image = Properties.Resources.Chetire;

                    IgrokiDannie[Igrok, 4] += 4;

                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];
                    break;

                case 5:
                    pictureBrosok.Image = Properties.Resources.Piat;

                    IgrokiDannie[Igrok, 4] += 5;

                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];
                    break;

                case 6:
                    pictureBrosok.Image = Properties.Resources.Chest;

                    IgrokiDannie[Igrok, 4] += 6;

                    labelOD.Text = "ОД " + IgrokiDannie[Igrok, 4];
                    break;

            }

            buttonBrosok.Enabled = false;

            buttonNoviHod.Enabled = true;
        }

        private void buttonODohode_Click(object sender, EventArgs e)
        {
            formODohode = new FormODohode();

            if (Igrok == 1)
            {
                formODohode.strDohodKrasOblast = this.strDohodKrasOblast;
                formODohode.strDohodKrasProvinciiIz = this.strDohodKrasProvinciiIz;
                formODohode.strDohodKrasVOD = this.strDohodKrasVOD;
                formODohode.strNazvanie = "Доходы Красныхъ";
                formODohode.Igrok = 1;
            }
            if (Igrok == 2)
            {
                formODohode.strDohodSinOblast = this.strDohodSinOblast;
                formODohode.strDohodSinProvinciiIz = this.strDohodSinProvinciiIz;
                formODohode.strDohodSinVOD = this.strDohodSinVOD;
                formODohode.strNazvanie = "Доходы Синихъ";
                formODohode.Igrok = 2;
            }

            formODohode.ZagruzkaTop = this.Top;
            formODohode.ZagruzkaLeft = this.Left;

            formODohode.ShowDialog();
        }

        private void FormIgra_Load(object sender, EventArgs e)
        {
            Provincii[0] = new int[] { 0 };
            Provincii[1] = new int[] { 1, 5 };
            Provincii[2] = new int[] { 2, 3, 7, 4 };
            Provincii[3] = new int[] { 3, 2, 7 };
            Provincii[4] = new int[] { 4, 6, 11, 2 };
            Provincii[5] = new int[] { 5, 1, 8, 10, 15 };
            Provincii[6] = new int[] { 6, 4, 11, 12 };
            Provincii[7] = new int[] { 7, 2, 3, 9, 10, 13 };
            Provincii[8] = new int[] { 8, 5, 10 };
            Provincii[9] = new int[] { 9, 7, 11, 13, 14 };
            Provincii[10] = new int[] { 10, 7, 8, 13, 5, 16, 15 };
            Provincii[11] = new int[] { 11, 4, 6, 9, 12, 14 };
            Provincii[12] = new int[] { 12, 6, 11, 14, 17 };
            Provincii[13] = new int[] { 13, 9, 7, 10, 16 };
            Provincii[14] = new int[] { 14, 9, 11, 12, 17, 18 };
            Provincii[15] = new int[] { 15, 10, 5, 16, 20 };
            Provincii[16] = new int[] { 16, 13, 10, 15, 19, 20 };
            Provincii[17] = new int[] { 17, 12, 14, 18 };
            Provincii[18] = new int[] { 18, 14, 17, 19 };
            Provincii[19] = new int[] { 19, 16, 18, 20 };
            Provincii[20] = new int[] { 20, 16, 15, 19 };
            Provincii[20] = new int[] { 20, 16, 15, 19 };

            var screen = Screen.FromControl(this);
            this.Top = screen.Bounds.Height / 2 - this.Height / 2;
            this.Left = screen.Bounds.Width / 2 - this.Width / 2;

            //Расчётъ Доходовъ

            for (int i = 0; i < IgrokiDannie.GetLength(0); i++)
            {
                if (i == 1)
                {
                    ClassPomoch.RadotaSOblastami(OblastiDannie, cvetOblastZapad, cvetOblastCenter, cvetOblastVostok, strOblastZapad, strOblastCenter, strOblastVostok, ref strDohodKrasOblast, ref strDohodKrasProvinciiIz, ref strDohodKrasVOD, 5, 1, ref DohodKras);

                    IgrokiDannie[i, 4] += DohodKras;

                    labelOD.Text = "ОД " + IgrokiDannie[i, 4];
                }
                if (i == 2)
                {
                    //Второй Игрокъ получитъ своё на следующемъ ходу
                }
            }

            cvetIgrok = cvetKras;

            Igrok = 1;

            pictureFlag.BackColor = cvetKras;

            buttonNoviHod.Enabled = false;

            BitIgra = new Bitmap (pictureIgra.Image);

            Bitmap BitDlaPostroiki = new Bitmap(pictureIgra.Image);

            Graphics grapFinal = Graphics.FromImage(BitDlaPostroiki);

            grapFinal.CompositingMode = CompositingMode.SourceOver;

            grapFinal.DrawImage(BitDlaPostroiki, 0, 0);
            grapFinal.DrawImage(BitPostroiki, 0, 0);

            pictureIgra.Image = BitDlaPostroiki;

            labelIgrok.Text = strKras;
            labelIgrok.BackColor = cvetKras;

            labelIgrok.Left = pictureIgra.Width + pictureFlag.Width / 2 - labelIgrok.Width / 2;

        }
    }
}
