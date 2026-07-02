using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitzaZaOstrov_NoviePravila
{
    internal class ClassPomoch
    {
        public static void RadotaSOblastami(int[,] OblastiDannie, Color cvetOblastZapad, Color cvetOblastCenter, Color cvetOblastVostok, string strOblastZapad, string strOblastCenter, string strOblastVostok, ref string strDohodIgrokOblast, ref string strDohodIgrokProvinciiIz, ref string strDohodIgrokVOD, int NomerDlaSchouta, int Rejim, ref int DohodIgrok)
        {
            //Rejim
            //0 - Для расчетовъ безъ добавленія ОД
            //1 - Для расчетовъ съ добавленіемъ ОД

            for (int obl = 0; obl < OblastiDannie.GetLength(0); obl++)
            {
                Color cvetOblastSravnenie = Color.FromArgb(OblastiDannie[obl, 0], OblastiDannie[obl, 1], OblastiDannie[obl, 2], OblastiDannie[obl, 3]);

                int Dohod;

                if (OblastiDannie[obl, 7] == 2)
                {
                    Dohod = OblastiDannie[obl, NomerDlaSchouta] / 2;

                    double doubleChislo = double.Parse(OblastiDannie[obl, NomerDlaSchouta].ToString()) / 2.0;

                    if (OblastiDannie[obl, NomerDlaSchouta] / 2 < Math.Round(doubleChislo, MidpointRounding.AwayFromZero))
                    {
                        Dohod++;
                    }
                    if (Rejim == 1) DohodIgrok += Dohod;
                }
                else
                {
                    Dohod = OblastiDannie[obl, NomerDlaSchouta] / 3;

                    double doubleChislo = double.Parse(OblastiDannie[obl, NomerDlaSchouta].ToString()) / 3.0;

                    if (OblastiDannie[obl, NomerDlaSchouta] / 3 < Math.Round(doubleChislo, MidpointRounding.AwayFromZero))
                    {
                        Dohod++;
                    }

                    if (Rejim == 1) DohodIgrok += Dohod;
                }

                if (cvetOblastSravnenie == cvetOblastZapad)
                {
                    strDohodIgrokOblast += strOblastZapad + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastCenter)
                {
                    strDohodIgrokOblast += strOblastCenter + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastVostok)
                {
                    strDohodIgrokOblast += strOblastVostok + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
            }
        }
    }
}