using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/*
 MODIFICHE: ora posso sapere quanti host disponibili ci sono per ogni tipo di rete, posso seglire se unare il metodo delle classi oppure CIDR, ora il programma può fare esercizi con subanet già dichirata (/N)
 */

namespace eserciziVLSM
{
    public class fareEsercizioVLSM
    {
        IP ipPartenza;
        //int numeroHost;
        //int numeroReti;
        public List<int> subMusk = new List<int>();
        List<Rete> reti = new List<Rete>();
        List<RottaStatica> rotteStatiche = new List<RottaStatica>();
        List<(int,int)> hostDisponibili = new List<(int, int)>(); //in pari (compreso 0) host disponibili per tipo di rete e dispari che tipo di rete
        public int[] retiHost;
        public bool CIDR;
        public fareEsercizioVLSM(IP ipPartenza, bool CIDR, params int[] retiHost)
        {
            if(ipPartenza.ultimoOttetto() <= 0) 
            {
                this.CIDR = CIDR;
                this.ipPartenza = ipPartenza;
                this.retiHost = retiHost;
            }
            else { throw new ArgumentException("indirirzzo di partenza non valido (ultimo ottetto = 0)"); }
        }



        public bool prova(int numHostTotali, bool CIDR)
        {
            if (CIDR)
            {
                if (this.ipPartenza.maggioreIf(1, 0, 0, 0) && !this.ipPartenza.maggioreIf(126, 255, 255, 255))
                { subMusk.Add(8); }
                else if (this.ipPartenza.maggioreIf(126, 255, 255, 255) && !this.ipPartenza.maggioreIf(191, 255, 255, 255))
                { subMusk.Add(16); }
                else if (this.ipPartenza.maggioreIf(191, 255, 255, 255) && !this.ipPartenza.maggioreIf(233, 255, 255, 255))
                { subMusk.Add(24); }

                return ((int)Math.Pow(2, 32 - subMusk[0]) - 2) >= numHostTotali;
            }
            else
            {
                int x = 0;
                while (Math.Pow(2, x) - 2 < numHostTotali) { x++; }
                subMusk.Add(32 - x);
                return Math.Pow(2, 32 - x) - 2 >= numHostTotali;
            }
        }

        public IP creazionePrimoTipoRete(int numeroHost, int numeroReti)
        {
            IP net = ipPartenza;
            int x = 0;
            IP ultimoBroadcast = new IP(1,1,1,1);
            while (Math.Pow(2, x) - 2 < numeroHost) { x++; }

            int hostDisponibiliRete = (int)Math.Pow(2, x);
            int subnetBits = 32 - x;

            subMusk.Add(subnetBits);

            for (int i = 0; i < numeroReti; i++)
            {
                Rete rete = new Rete(net, hostDisponibiliRete);
                reti.Add(rete);
                ultimoBroadcast = rete.broadcast;
                net = ultimoBroadcast.sommaRestituisce(1); // invece di net.sommaRestituisce(hostDisponibiliRete)
            }


            hostDisponibili.Add((numeroHost, hostDisponibiliRete));
            return ultimoBroadcast.sommaRestituisce(1);
        }

        public IP creazioneRetiUnTipoDopo(int host, int numReti, IP partenza)
        {
            int x = 0;
            IP ultimoBroadcast = new IP(1, 1, 1, 1);
            while (Math.Pow(2, x) - 2 < host) { x++; }

            int hostDisponibiliRete = (int)Math.Pow(2, x);
            int subnetBits = 32 - x;

            subMusk.Add(subnetBits);

            for (int i = 0; i < numReti; i++)
            {
                Rete rete = new Rete(partenza, hostDisponibiliRete);
                reti.Add(rete);
                ultimoBroadcast = rete.broadcast;
                partenza = ultimoBroadcast.sommaRestituisce(1); // invece di sommaRestituisce
            }


            hostDisponibili.Add((host, hostDisponibiliRete));
            return ultimoBroadcast.sommaRestituisce(1);
        }
        public string stampaHostDisponibiliReti()
        {
            string finale = "";
            foreach((int, int) host in hostDisponibili) { finale += $"per ogni rete da {host.Item1} host ci sono {host.Item2} host liberi \n "; }
            return finale;
        }
        

        public void creazioneRotteStatiche()
        {
            int posizione = 0;
            foreach(Rete rete in reti)
            {
                foreach(Rete reteCoppia in reti)
                {
                    try { if (rete != reteCoppia) { RottaStatica a = new RottaStatica(rete.network, subMusk[posizione], reteCoppia.network); rotteStatiche.Add(a); } }
                    catch(ArgumentOutOfRangeException) { }
                }
                posizione++;
            }
        }

        public string stampaRete()
        {
            int numeroRete = 1;
            List<string> retiStringa = new List<string>();
            foreach (Rete rete in reti) { retiStringa.Add($"rete{numeroRete} \n network: {rete.network}, rage: {rete.rangeMin} - {rete.rangeMax}, broadcast: {rete.broadcast}, gateaway: {rete.rangeMax} \n"); numeroRete++; }
            //string finale = $"le subnet musk per queste reti sonoc tutte /{subMusk} \n";
            string finale = "";
            foreach (string str in retiStringa) { finale += str; }
            return finale;
        }

        public string stampaRotteStaiche()
        {
            List<string> stringaStatiche = new List<string>();
            foreach (RottaStatica RT in rotteStatiche) { stringaStatiche.Add(RT.stampa()); }
            string finale = "";
            foreach (string str in stringaStatiche) { finale += str; }
            return finale;
        }
        public virtual string esegui()
        {
            return "non è la classe giusta per fare l'esercizio";
        }

        
    }
}
