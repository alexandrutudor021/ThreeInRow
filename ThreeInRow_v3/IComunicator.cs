using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeInRow_v3
{
    public interface IComunicator
    {

        event Action<string> MesajPrimit;

        void TrimiteMesaj(string mesaj);

        void Porneste();
        void Opreste();




    }
}
