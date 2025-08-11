using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eserciziVLSM
{
    public class IP
    {
        int ottetto1;
        public int Ottetto1
        {
            get { return ottetto1; }
            set
            {
                if (value > 255)
                {
                    ottetto1 = value % 256;
                    // qui potresti loggare un overflow
                }
                else if (value < 0)
                {
                    // gestisci underflow se necessario
                    ottetto1 = (256 + (value % 256)) % 256;
                }
                else
                {
                    ottetto1 = value;
                }
            }
        }


        int ottetto2;
        public int Ottetto2
        {
            get { return ottetto2; }
            set
            {
                if (value > 255)
                {
                    ottetto2 = value % 256;
                    Ottetto1 += value / 256;
                }
                else if (value < 0)
                {
                    int borrow = (Math.Abs(value) + 255) / 256;
                    ottetto2 = (256 + (value % 256)) % 256;
                    Ottetto1 -= borrow;
                }
                else
                {
                    ottetto2 = value;
                }

            }
        }

        int ottetto3;
        public int Ottetto3
        {
            get { return ottetto3; }
            set
            {
                if (value > 255)
                {
                    ottetto3 = value % 256;
                    Ottetto2 += value / 256;
                }
                else if (value < 0)
                {
                    int borrow = (Math.Abs(value) + 255) / 256;
                    ottetto3 = (256 + (value % 256)) % 256;
                    Ottetto2 -= borrow;
                }
                else
                {
                    ottetto3 = value;
                }

            }
        }

        int ottetto4;
        public int Ottetto4
        {
            get { return ottetto4; }
            set
            {
                if (value > 255)
                {
                    ottetto4 = value % 256;
                    Ottetto3 += value / 256;
                }
                else if (value < 0)
                {
                    int borrow = (Math.Abs(value) + 255) / 256;
                    ottetto4 = (256 + (value % 256)) % 256;
                    Ottetto3 -= borrow;
                }
                else
                {
                    ottetto4 = value;
                }

            }
        }
        public IP(int ottetto1, int ottetto2, int ottetto3, int ottetto4)
        {
            if (ottetto1 >= 0 && ottetto1 <= 255 && ottetto2 >= 0 && ottetto2 <= 255 && ottetto3 >= 0 && ottetto3 <= 255 && ottetto4 >= 0 && ottetto4 <= 255)
            {
                Ottetto1 = ottetto1;
                Ottetto2 = ottetto2;
                Ottetto3 = ottetto3;
                Ottetto4 = ottetto4;
            }
            else
            {
                throw new ArgumentException("IP non valido");
            }
        }

        public string stampa() { return $"{Ottetto1}.{Ottetto2}.{Ottetto3}.{Ottetto4}"; }

        public IP somma(int somma)
        {
            Ottetto4 += somma;
            return this;
        }

        public IP sommaRestituisce(int somma)
        {
            IP nuovo = new IP(ottetto1, ottetto2, ottetto3, ottetto4);
            return nuovo.somma(somma); // modifica solo la copia
            //return nuovo;
        }

        public void differenza(int differenza) { Ottetto4 -= differenza; }

        public IP differenzaRestuisce(int differenza)
        {
            IP nuovo = new IP(Ottetto1, Ottetto2, Ottetto3, Ottetto4);
            nuovo.differenza(differenza); // modifica solo la copia
            return nuovo;
        }
        public bool maggiore(IP confronto) //TO DO controlla che sia true quando deve eseerlo
        {
            if (this.Ottetto1 > confronto.Ottetto1) { return true; }
            else if (this.Ottetto1 == confronto.Ottetto1)
            {
                if (this.Ottetto2 > confronto.Ottetto2) { return true; }
                else if (this.Ottetto2 == confronto.Ottetto2)
                {
                    if (this.Ottetto3 > confronto.Ottetto3) { return true; }
                    else if (this.Ottetto3 == confronto.Ottetto3)
                    {
                        if (this.Ottetto4 > confronto.Ottetto4) { return true; }
                        else { return false; }
                    }
                    else { return false; }
                }
                else { return false; }
            }

            else { return false; }
        }

        public bool maggioreIf(int ottetto1, int ottetto2, int otetto3, int ottetto4) //permette di conforntare questo indirizo IP con uno he contiene soltanto tre numeri interi (permettendo di non fare altri new)
        {

            if (this.Ottetto1 > ottetto1) { return true; }
            else if (this.Ottetto1 == ottetto1)
            {
                if (this.Ottetto2 > ottetto2) { return true; }
                else if (this.Ottetto2 == ottetto2)
                {
                    if (this.Ottetto3 > ottetto3) { return true; }
                    else if (this.Ottetto3 == ottetto3)
                    {
                        if (this.Ottetto4 > ottetto4) { return true; }
                        else { return false; }
                    }
                    else { return false; }
                }
                else { return false; }
            }

            else { return false; }
        }

        public bool uguale(IP confronto)
        {
            return Ottetto1 == confronto.Ottetto1 && Ottetto2 == confronto.Ottetto2 && Ottetto3 == confronto.Ottetto3 && Ottetto4 == confronto.Ottetto4;
        }

        public override string ToString()
        {
            return $"{Ottetto1}.{Ottetto2}.{Ottetto3}.{Ottetto4}";
        }

        public int ultimoOttetto() { return Ottetto4; } //permetet di controlare se l'utimo otetto è  0
    }

}
