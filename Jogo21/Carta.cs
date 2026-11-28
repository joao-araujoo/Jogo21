using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo21
{
    internal class Carta
    {
        private string valor;
        private string naipe;

        public Carta(string valor, string naipe)
        {
            this.valor = valor;
            this.naipe = naipe;
        }

        public string getValor()
        {
            return valor;
        }

        public string getNaipe()
        {
            return naipe;
        }

        public bool isAs()
        {
            return valor == "A";
        }

        public int getPontos()
        {
            switch (valor)
            {
                case "A":
                    return 11;
                case "J":
                case "Q":
                case "K":
                    return 10;
                default:
                    return int.Parse(valor);
            }
        }

        public string getNomeImagem()
        {
            string nome = "";
            switch (naipe)
            {
                case "copas": nome = "heart"; break;
                case "ouros": nome = "diamond"; break;
                case "espadas": nome = "spade"; break;
                case "paus": nome = "club"; break;
            }

            string num = valor;
            if (valor == "A") num = "1";
            else if (valor == "J") num = "jack";
            else if (valor == "Q") num = "queen";
            else if (valor == "K") num = "king";

            return nome + "_" + num + ".png";
        }

        public override string ToString()
        {
            return valor + " de " + naipe;
        }
    }
}
