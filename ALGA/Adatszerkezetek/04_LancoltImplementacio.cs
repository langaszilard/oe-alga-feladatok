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
            LancElem<T> uj = new LancElem<T>(ertek,fej);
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

        public bool Ures => fej==null;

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
            LancElem<T> uj = new LancElem<T> (ertek,fej);
            fej= uj;
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                LancElem<T> temp = vege;
                vege = vege.kov;
                return temp.tart;
            }
            
        }
    }
}