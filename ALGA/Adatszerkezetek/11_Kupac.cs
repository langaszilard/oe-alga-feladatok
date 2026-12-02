using System;
using System.Text.RegularExpressions;

namespace OE.ALGA.Adatszerkezetek
{
    public class Kupac<T>
    {
        protected T[] E;
        protected int n;
        protected Func<T, T, bool> nagyobbPrioritas;

        public Kupac(T[] e, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            E = e;
            this.n = n;
            this.nagyobbPrioritas = nagyobbPrioritas;
        }

        public int Bal(int i)
        {
            return  i* 2;
        }

        public int Jobb(int i)
        {
            return (i * 2)+1;
        }
        public int Szulo(int i)
        {
            return i / 2;
        }

        public void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max;
            T seged;

            if (b <= n && nagyobbPrioritas(E[b],E[i]))
            {
                max = b;
            }
            else
            {
                max = j;
            }
            if (j <= n && nagyobbPrioritas(E[j],E[max]))
            {
                max = j;
            }
            if (max != i) 
            {
                seged = E[i];
                E[i] = E[max];
                E[max] = seged;

                Kupacol(max);
            }
        }
        public void KupacotEpit()
        {
            for (int i = n/2; i >= 0; i--)
            {
                Kupacol(i);
            }
        }
    }

    public class KupacRendezes<T> : Kupac<T>, IComparable<T>
    {
        public KupacRendezes(T[] e, int n, Func<T, T, bool> nagyobbPrioritas) : base(e, n, nagyobbPrioritas)
        {
        }

        public int CompareTo(T? other)
        {
            throw new NotImplementedException();
        }

        public void Rendez()
        {
            for (int i = n; i >= 1; i--)
            {
                T seged;

                seged = E[i];
                E[i] = E[1];
                E[1] = seged;

                Kupacol(1);
            }
        }





    }







}