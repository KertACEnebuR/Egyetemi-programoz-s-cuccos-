using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OE.ALGA.Adatszerkezetek.Y2T1N0_KR
{
    public class LancElem<T>
    {
        public T tart { get; set; }
        public LancElem<T> kov { get; set; }

        public int darabszam;

        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
            darabszam = 0;
        }
    }

    public class LancoltLista<T>
    {
        public LancoltLista()
        {
            this.fej = null;
        }

        public LancElem<T> fej { get; set; }

        public virtual int Elemszam
        {
            get
            {
                int db = 0;
                LancElem<T> p = fej;
                while (p != null)
                {
                    db++;
                    p = p.kov;
                }
                return db;
            }
        }

        public virtual void Beszuras(T ertek)
        {
            fej = new LancElem<T>(ertek, fej);
        }

        public virtual void Torles(T ertek)
        {
            LancElem<T> p = fej;
            LancElem<T> elozo = null;

            while (p != null)
            {
                if (p.tart.Equals(ertek))
                {
                    if (elozo == null)
                    {
                        fej = p.kov;
                    }
                    else
                    {
                        elozo.kov = p.kov;
                    }
                    p = p.kov;
                }
                else
                {
                    elozo = p;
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

        public void Beszur(int index, T ertek)
        {
            if (fej == null || index == 0)
            {
                LancElem<T> uj = new LancElem<T>(ertek, fej);
                fej = uj;
            }
            else
            {
                LancElem<T> p = fej;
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
            }
            else
            {
                LancElem<T> p = fej;
                while (p.kov != null)
                {
                    p = p.kov;
                }
                p.kov = uj;
            }
        }

        public T Kiolvas(int index)
        {
            LancElem<T> p = fej;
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
            LancElem<T> p = fej;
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
            LancElem<T> p = fej;
            LancElem<T> elozo = null;

            while (p != null)
            {
                if (p.tart.Equals(ertek))
                {
                    if (elozo == null)
                    {
                        fej = p.kov;
                    }
                    else
                    {
                        elozo.kov = p.kov;
                    }
                    p = p.kov;
                }
                else
                {
                    elozo = p;
                    p = p.kov;
                }
            }
        }   
    }

    public class SzamoloLista<T> : LancoltLista<T>
    {
        public override void Beszuras(T ertek)
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                if (p.tart.Equals(ertek))
                {
                    p.darabszam++;
                    return;
                }
                p = p.kov;
            }
            base.Beszuras(ertek);
        }

        public override int Elemszam
        {
            get
            {
                int osszeg = 0;
                LancElem<T> p = fej;
                while (p != null)
                {
                    osszeg += p.darabszam;
                    p = p.kov;
                }
                return osszeg;
            }
        }

        public override void Torles(T ertek)
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                if (p.tart.Equals(ertek))
                {
                    p.darabszam--;
                    if (p.darabszam == 0)
                        base.Torles(ertek);
                    return;
                }
                p = p.kov;
            }
        }

        public void DarabszamModositas(Func<T, int, int> modosito)
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                p.darabszam = modosito(p.tart, p.darabszam);
                p = p.kov;
            }
        }
    }
}
