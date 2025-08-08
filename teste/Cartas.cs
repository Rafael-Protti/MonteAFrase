using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonteAFrase
{
    public class Cartas
    {
        public int x;
        public int y;
        public char forma;
        public Cartas(char forma, int x, int y)
        {
            this.forma = forma;
            this.x = x;
            this.y = y;
        }
        public void DesenharCartas()
        {
            Console.SetCursorPosition(x,y);
            Console.Write(forma);
        }
    }
}
