using System;

namespace OE.ALGA.Optimalizalas
{
    public class DinamikusHatizsakPakolas
    {
        private HatizsakProblema problema;

        public int LepesSzam { get; private set; }

        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
            LepesSzam = 0;
        }

        public float[,] TablazatFeltoltes()
        {
            int n = problema.n;
            int Wmax = problema.Wmax;

            float[,] F = new float[n + 1, Wmax + 1];

            LepesSzam = 0;

            for (int t = 1; t <= n; t++)
            {
                for (int h = 1; h <= Wmax; h++)
                {
                    if (h < problema.w[t - 1])
                    {
                        F[t, h] = F[t - 1, h];
                    }
                    else
                    {
                        F[t, h] = Math.Max(
                            F[t - 1, h],
                            F[t - 1, h - problema.w[t - 1]] + problema.p[t - 1]
                        );
                    }

                    LepesSzam++;
                }
            }

            return F;
        }

        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();

            return F[problema.n, problema.Wmax];
        }

        public bool[] OptimalisMegoldas()
        {
            float[,] F = TablazatFeltoltes();

            int n = problema.n;
            int h = problema.Wmax;

            bool[] pakolas = new bool[n];

            for (int t = n; t >= 1; t--)
            {
                if (F[t, h] > F[t - 1, h])
                {
                    pakolas[t - 1] = true;
                    h -= problema.w[t - 1];
                }
            }

            return pakolas;
        }
    }
}
