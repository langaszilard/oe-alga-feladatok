using System;
using System.Collections;
using System.Collections.Generic;
using System.Formats.Tar;

namespace OE.ALGA.Adatszerkezetek
{
    public class LancElem<T>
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
        public LancElem<T> fej;

        public LancoltVerem()
        {
            fej = null;
        }
        public bool Ures => fej == null;


        public T Felso()
        {
            if (!Ures)
            {
                return fej.tart;
            }
            else throw new NincsElemKivetel();
        }

        public void Verembe(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, fej);
            fej = uj;
        }

        public T Verembol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                LancElem<T> temp = fej;
                fej = fej.kov;
                return temp.tart;
            }
        }
    }
    public class LancoltSor<T> : Sor<T>
    {
        public LancElem<T> vege;
        public LancElem<T> fej;

        public LancoltSor()
        {
            vege = null;
            fej = null;
        }

        public bool Ures => fej == null;

        public T Elso()
        {
            if (!Ures)
            {
                return fej.tart;
            }
            else throw new NincsElemKivetel();
        }

        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);
            if (vege != null)
            {
                vege.kov = uj;
            }
            else
            {
                fej = uj;
            }
            vege = uj;
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                LancElem<T> temp = fej;
                fej = fej.kov;

                if (fej == null)
                {
                    vege = null;
                }


                return temp.tart;
            }

        }

    }

    public class LancoltLista<T> : Lista<T>
    {
        LancElem<T> fej;
        int n;
        public LancoltLista()
        {
            n=0;
            fej = null;
        }
        public void Letrehoz()
        {
            fej = null;
        }

        public int Elemszam => n;

        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> p;
            p = fej;
            while (p != null)
            {
                muvelet.Invoke(p.tart);
                p = p.kov;
            }
        }

        public void Beszur(int index, T ertek)
        {
            n++;
            LancElem<T> p;
            if (fej == null || index == 0)
            {
                LancElem<T> uj = new LancElem<T>(ertek, fej);
                fej = uj;
            }
            else
            {
                p = fej;
                int i = 1;
                while (p.kov != null && i < index)
                {
                    p = p.kov;
                    i++;
                }
                if (i == index)
                {
                    LancElem<T> uj = new LancElem<T>(ertek, p.kov);
                    p.kov = uj;
                }
                else
                {
                    throw new HibasIndexKivetel();
                }
            }
        }

        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);

            if (fej == null)
            {
                fej = uj;
                n++;
            }
            else
            {
                LancElem<T> p;
                p = fej;
                while (p.kov != null)
                {
                    p = p.kov;
                }
                p.kov = uj;
                n++;
            }
        }

        public T Kiolvas(int index)
        {
            LancElem<T> p;
            p = fej;
            int i = 0;
            while (p != null && i < index)
            {
                p = p.kov;
                i++;
            }
            if (p != null)
            {
                return p.tart;
            }
            else
            {
                throw new HibasIndexKivetel();
            }
        }

        public void Modosit(int index, T ertek)
        {
            LancElem<T> p;
            p = fej;
            int i = 0;
            while (p != null && i < index)
            {
                p = p.kov;
                i++;
            }
            if (p != null)
            {
                p.tart = ertek;
            }
            else
            {
                throw new HibasIndexKivetel();
            }

        }

        public void Torol(T ertek)
        {
            LancElem<T> p;
            p = fej;
            LancElem<T> e;
            LancElem<T> q;
            e = null;
            
            do
            {                
                while (p != null && !p.tart.Equals(ertek))
                {
                    e = p;
                    p = p.kov;
                }
                if (p != null)
                {
                    n--;
                    q = p.kov;
                    if (e == null)
                    {
                        fej = q;
                    }
                    else
                    {
                        e.kov = q;
                    }
                    p = q;
                }

            } while (p!=null);
        }
    }
}