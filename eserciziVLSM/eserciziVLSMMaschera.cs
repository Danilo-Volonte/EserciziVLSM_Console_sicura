using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace eserciziVLSM
{
    //TODO constrollare se fatta giusta 
    internal class esercizioVLSMMaschera : fareEsercizioVLSM
    {
        public esercizioVLSMMaschera(IP ipPartenza, bool CIDR, params int[] retiHost):base(ipPartenza, CIDR, retiHost)
        {

        }

        public int hostTotali()
        {
            int posizione = 0;
            int numeroReti = 0;
            int hostTotali = 0;
            foreach(int reti in retiHost)
            {
                if (posizione % 2 == 0) { numeroReti = reti; }
                else { hostTotali += numeroReti * reti; }
                posizione++;
            }
            return hostTotali;
        }
        public override string esegui()
        {
            int posizione = 0;
            string risultato = "c \n";

            subMusk.Clear();

            if (prova(hostTotali(), true) == true)
            {
                int numeroReti = 0;
                int numeroHost = 0;
                IP network = new IP(1,1,1,1);

                foreach (int host in retiHost)
                {
                    if (posizione % 2 == 0)
                    {
                        numeroReti = host;
                    }
                    else
                    {
                        numeroHost = host; 
                        if(posizione == 1) { network = creazionePrimoTipoRete(numeroHost, numeroReti); }
                        else { network = creazioneRetiUnTipoDopo(numeroHost, numeroReti, network); }
                            
                    }

                    posizione++;
                }

                creazioneRotteStatiche();
                risultato += "la rete si può fare \n" + stampaHostDisponibiliReti() + stampaRete() + "ROTTE STATICHE \n" + stampaRotteStaiche() + "\n";
            }
            else
            {
                risultato = "le reti non si possono fare";
            }

            return risultato;

        }
    }
}
