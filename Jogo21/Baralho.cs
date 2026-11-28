using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo21
{
    internal class Baralho
    {
        private List<Carta> cartas = new List<Carta>();
        private static Random random = new Random();

        public Baralho()
        {
            string[] naipes = { "copas", "ouros", "espadas", "paus" };
            string[] valores = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

            foreach (string n in naipes)
            {
                foreach (string v in valores)
                {
                    cartas.Add(new Carta(v, n));
                }
            }
        }

        public void embaralhar()
        {
            cartas = cartas.OrderBy(c => random.Next()).ToList();
        }

        public Carta puxarCarta()
        {
            Carta c = cartas[0];
            cartas.RemoveAt(0);
            return c;
        }

        public int getQuantidade()
        {
            return cartas.Count;
        }
    }
}
