using System;
using System.ComponentModel.Design;

namespace OE.ALGA.Adatszerkezetek
{
    public class FaElem<T> where T : IComparable<T>
    {
        public T tart;
        public FaElem<T> bal;
        public FaElem<T> jobb;

        public FaElem(T tart, FaElem<T> bal, FaElem<T> jobb)
        {
            this.tart = tart;
            this.bal = bal;
            this.jobb = jobb;
        }

    }





    public class FaHalmaz<T> : Halmaz<T> where T:IComparable<T>
    {
        private FaElem<T> gyoker;



        public void Bejar(Action<T> muvelet)
        {
            PreorderBejaras(gyoker, muvelet);
        }
        static FaElem<T> ReszfabaBeszur(FaElem<T> p,T ertek)
        {
            if (p == null)
            {
                p = new FaElem<T>(ertek, null, null);
                return p;
            }
            else if (p.tart.CompareTo(ertek)<0)
            {
                p.jobb = ReszfabaBeszur(p.jobb, ertek);
            }
            else if (p.tart.CompareTo(ertek)>0)
            {
                p.bal = ReszfabaBeszur(p.bal, ertek);
            }
            return p;


        }
        public void Beszur(T ertek)
        {
            gyoker = ReszfabaBeszur(gyoker,ertek);
        }

        static FaElem<T> ReszfabolTorol(FaElem<T> p,T ertek)
        {
            if (p!=null)
            {
                if (p.tart.CompareTo(ertek)>0)
                {
                    p.bal = ReszfabolTorol(p.bal, ertek);
                }
                else
                {
                    if (p.tart.CompareTo(ertek)<0)
                    {
                        p.jobb = ReszfabolTorol(p.jobb, ertek);
                    }
                    else
                    {
                        if (p.bal==null)
                        {
                            FaElem<T> q = p;
                            p = p.jobb;

                        }
                    }
                }
                
            }
            else
            {
                throw new NincsElemKivetel();
            }
                return p;
        }


        static bool ReszFaEleme(FaElem<T> p,T ertek)
        {
            if (p == null)
            {
                return false;
            }
            else if (p.tart.CompareTo(ertek) < 0)
            {
                return ReszFaEleme(p.jobb, ertek);
            }
            else if (p.tart.CompareTo(ertek) > 0)
            {
                return ReszFaEleme(p.bal, ertek);
            }
            return true;
        }

        public void Torol(T ertek)
        {
            gyoker = ReszfabolTorol(gyoker,ertek);
        }


        public bool Eleme(T ertek)
        {
            return ReszFaEleme(gyoker,ertek);
        }

        public void PreorderBejaras(FaElem<T> p, Action<T> muvelet)
        {
            if (p!=null)
            {
                muvelet(p.tart);
                PreorderBejaras(p.bal, muvelet);
                PreorderBejaras(p.jobb, muvelet);
            }
        }
    }
}
