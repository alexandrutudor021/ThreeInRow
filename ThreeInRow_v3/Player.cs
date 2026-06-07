using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeInRow_v3
{

    public enum Simbol{Niciunul, X, O}
   public abstract class Player
    {

        public Simbol Simbol { get; private set; }
        public string Name { get; private set; }

        public Player(string name, Simbol simbol)
        {
            this.Name = name;
            this.Simbol = simbol;
        }


        public abstract (int rand, int coloana) alegeMutare();
    }


    public class jucatorOm : Player
    {
        public jucatorOm(string name, Simbol simbol) : base(name, simbol)
        {
        }

        public override (int rand, int coloana) alegeMutare()
        {


            return (-1, -1);
        }


    }
}
