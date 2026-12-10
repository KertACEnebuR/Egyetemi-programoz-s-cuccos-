using OE.ALGA.Optimalizalas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OE.ALGA.Adatszerkezetek.Y2T1N0_KR
{
    //public class KorlatozottHatizsak : VisszalepesesHatizsakPakolas
    //{
    //    int k;

    //    public KorlatozottHatizsak(HatizsakProblema problema, int k) : base(problema)
    //    {
    //        this.k = k;
    //    }

    //    // a régi súlykorlát + darabszámkorlát
    //    bool Fk2(int szint, bool r, bool[] E)
    //    {
    //        if (!Fk(szint, r, E))
    //            return false;

    //        int db = 0;
    //        for (int i = 0; i < szint; i++)
    //            if (E[i])
    //                db++;
    //        if (r)
    //            db++;
    //        return db <= k;
    //    }

    //    public override bool[] OptimalisMegoldas()
    //    {
    //        Felepit(out int[] M, out bool[,] R);
    //        var opt = new VisszalepesesOptimalizacio<bool>(problema.n, M, R, Ft, Fk2, Josag);
    //        bool[] eredmeny = opt.OptimalisMegoldas();
    //        LepesSzam = opt.LepesSzam;
    //        return eredmeny;
    //    }
    //}
}
