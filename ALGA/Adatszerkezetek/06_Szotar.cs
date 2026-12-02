using System;

namespace OE.ALGA.Adatszerkezetek
{
    //public class SzotarElem<K, T>
    //{
    //    public K kulcs;
    //    public T tart;

    //    public SzotarElem(K kulcs, T tart)
    //    {
    //        this.kulcs = kulcs;
    //        this.tart = tart;
    //    }
    //}

    //public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    //{
    //    SzotarElem<K, T>[] E;
    //    Func<K, int> h;
    //    Lista<SzotarElem<K, T>> U = new LancoltLista<SzotarElem<K, T>>();

    //    public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K,int> hasitoFuggveny)
    //    {
    //        E = new SzotarElem<K, T>[meret];
    //        h= (x => Math.Abs(hasitoFuggveny(x))%E.Length);

    //        object x = new object();
    //        x.GetHashCode();
    //    }
    //    public void KulcsKeres()
    //    {

    //    }

        



    //    public HasitoSzotarTulcsordulasiTerulettel(int meret) : this(meret, x=>x.GetHashCode())
    //    {

    //    }

    //    public void Beir(K kulcs, T ertek)
    //    {
    //        E[kulcs] = ertek;
    //    }

    //    public T Kiolvas(K kulcs)
    //    {
    //     if (E[kulcs] != null)
    //        {
    //            return E[kulcs];
    //        }
    //        else
    //        {
    //            throw new HibasKulcsKivetel();
    //        }
    //    }

    //    public void Torol(K kulcs)
    //    {
    //        E[kulcs] = null;
    //    }
    //}
}
