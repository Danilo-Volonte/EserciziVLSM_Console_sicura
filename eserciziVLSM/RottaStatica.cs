using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace eserciziVLSM
{
    internal class RottaStatica
    {
        IP rete1;
        IP Rete1 
        { 
            get { return rete1; }
            set
            {
                if (rete2 != value) { rete1 = value; }
                else { throw new ArgumentException("primo valore non valido"); }
            }
        }
        int subnet; //TODO da modificare in IP
        IP rete2;
        IP Rete2
        {
            get { return rete2; }
            set
            {
                if (rete1 != value) { rete2 = value; }
                else { throw new ArgumentException("primo valore non valido");}
            }
        }

        public RottaStatica(IP rete1,  int subnet, IP rete2)
        {
            this.rete1 = rete1;
            this.subnet = subnet;
            this.rete2 = rete2;
        }

        private IP subnetNumeroDecimale()
        {
            int ottetti1 = subnet / 8; // numero di ottetti pieni a 255
            int rimanente = subnet % 8; // bit rimanenti nell'ottetto parziale

            List<int> ottetti = new List<int> { 0, 0, 0, 0 };

            // assegna 255 agli ottetti pieni
            for (int i = 0; i < ottetti1; i++)
            {
                ottetti[i] = 255;
            }

            if (ottetti1 < 4 && rimanente > 0)
            {
                // calcola il valore del "rimanente" ottetto
                int valoreRimanente = 0;
                // esponenti dal bit più significativo (7) al meno significativo (0)
                for (int bit = 7; bit >= 8 - rimanente; bit--)
                {
                    valoreRimanente += (int)Math.Pow(2, bit);
                }
                ottetti[ottetti1] = valoreRimanente;
            }

            return new IP(ottetti[0], ottetti[1], ottetti[2], ottetti[3]);
        }

        public string stampa() { return $"rete inzio: {rete1}, subnet: {subnetNumeroDecimale().stampa()}, next hop: {rete2}\n"; } //TODO fare in modd che la subnet sia scritta senza /n ma X.X.X.X
    }
}
