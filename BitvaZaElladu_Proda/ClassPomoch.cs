using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitvaZaElladu_Proda
{
    //OblastEpir OblastFessalia OblastBeotiaIAttika OblastPeloponness OblastOstorva OblastMaluiaAzia 

    internal class ClassPomoch
    {
        public static void RadotaSOblastami(int[,] OblastiDannie, 
            Color cvetOblastEpir, Color cvetOblastFessalia, Color cvetOblastBeotiaIAttika, Color cvetOblastPeloponness, Color cvetOblastOstorva, Color cvetOblastMaluiaAzia, 
            string strOblastEpir, string strOblastFessalia, string strOblastBeotiaIAttika, string strOblastPeloponness, string strOblastOstorva, string strOblastMaluiaAzia,
            ref string strDohodIgrokOblast, ref string strDohodIgrokProvinciiIz, ref string strDohodIgrokVOD, int NomerDlaSchouta, int Rejim, ref int DohodIgrok, int Igrok)
        {
            //Rejim
            //0 - Для расчетовъ безъ добавленія ОД
            //1 - Для расчетовъ съ добавленіемъ ОД

            for (int obl = 0; obl < OblastiDannie.GetLength(0); obl++)
            {
                Color cvetOblastSravnenie = Color.FromArgb(OblastiDannie[obl, 0], OblastiDannie[obl, 1], OblastiDannie[obl, 2], OblastiDannie[obl, 3]);

                int Dohod;

                if (OblastiDannie[obl, 7] == Igrok)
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

                if (cvetOblastSravnenie == cvetOblastEpir)
                {
                    strDohodIgrokOblast += strOblastEpir + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastFessalia)
                {
                    strDohodIgrokOblast += strOblastFessalia + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastBeotiaIAttika)
                {
                    strDohodIgrokOblast += strOblastBeotiaIAttika + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastPeloponness)
                {
                    strDohodIgrokOblast += strOblastPeloponness + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastOstorva)
                {
                    strDohodIgrokOblast += strOblastOstorva + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
                if (cvetOblastSravnenie == cvetOblastMaluiaAzia)
                {
                    strDohodIgrokOblast += strOblastMaluiaAzia + "\n";
                    strDohodIgrokProvinciiIz += OblastiDannie[obl, NomerDlaSchouta] + " изъ " + OblastiDannie[obl, 4] + "\n";
                    strDohodIgrokVOD += Dohod + "\n";
                }
            }
        }
    }
}
