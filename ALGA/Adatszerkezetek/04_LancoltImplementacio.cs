using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    internal class LancElem<T>
    {
        public T tart;
        public LancElem<T> kov;

        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;

        }
    }


    public class LancoltVerem<T> : Verem<T>
    {
        private LancElem<T> fej;

        public bool Ures => fej == null;

        public void Verembe(T ertek)
        {
            fej = new LancElem<T>(ertek, fej);
        }


        public T Verembol()
        {
            if (Ures)
                throw new NincsElemKivetel();

            T ertek = fej.tart;
            fej = fej.kov;

            return ertek;
        }


        public T Felso()
        {
            if (Ures)
                throw new NincsElemKivetel();

            return fej.tart;

        }
    }


    public class LancoltSor<T> : Sor<T>
    {
        private LancElem<T> fej;
        private LancElem<T> vege;

        public bool Ures => fej == null;

        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);

            if (Ures)
            {
                fej = uj;
                vege = uj;
            }
            else
            {
                vege.kov = uj;
                vege = uj;
            }
        }



        public T Sorbol()
        {
            if (Ures)
                throw new NincsElemKivetel();

            T ertek = fej.tart;
            fej = fej.kov;

            if (fej == null)

                vege = null;

            return ertek;
        }


        public T Elso()
        {
            if (Ures)
                throw new NincsElemKivetel();

            return fej.tart;
        }
    }


    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        private LancElem<T> fej;

        public int Elemszam { get; private set; }

        private LancElem<T> Keres(int index)
        {
            if (index < 0 || index >= Elemszam)
                throw new HibasIndexKivetel();

            LancElem<T> p = fej;

            for (int i = 0; i < index; i++)
                p = p.kov;

            return p;
        }


        public T Kiolvas(int index)
        {
            return Keres(index).tart;
        }

        public void Modosit(int index, T ertek)
        {
            Keres(index).tart = ertek;
        }


        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);

            if (fej == null)
            {
                fej = uj;
            }
            else
            {
                LancElem<T> p = fej;

                while (p.kov != null)
                    p = p.kov;

                p.kov = uj;
            }


            Elemszam++;
        }




        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > Elemszam)
                throw new HibasIndexKivetel();

            if (index == 0)
            {
                fej = new LancElem<T>(ertek, fej);
            }
            else
            {
                LancElem<T> elozo = Keres(index - 1);
                elozo.kov = new LancElem<T>(ertek, elozo.kov);
            }

            Elemszam++;
        }


        public void Torol(T ertek)
        {
            EqualityComparer<T> cmp = EqualityComparer<T>.Default;

            while (fej != null && cmp.Equals(fej.tart, ertek))
            {
                fej = fej.kov;
                Elemszam--;
            }

            LancElem<T> p = fej;

            while (p != null && p.kov != null)
            {
                if (cmp.Equals(p.kov.tart, ertek))
                {
                    p.kov = p.kov.kov;
                    Elemszam--;
                }
                else
                {
                    p = p.kov;
                }
            }
        }



        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> p = fej;

            while (p != null)
            {
                muvelet(p.tart);
                p = p.kov;
            }
        }



        public IEnumerator<T> GetEnumerator()
        {
            LancElem<T> p = fej;

            while (p != null)
            {
                yield return p.tart;
                p = p.kov;
            }
        }



        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();

        }
    }
}