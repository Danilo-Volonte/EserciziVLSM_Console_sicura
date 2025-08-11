using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eserciziVLSM
{
    public class EsercizioVLSMSubnet : fareEsercizioVLSM
    {

        //TODO da guardare bene: tranne nella prima rete la subnet cambia
        public EsercizioVLSMSubnet(IP ipPartenza, int subnet, bool CIDR, params int[] retiHost) : base(ipPartenza, CIDR, retiHost)
        {
            subMusk.Add(subnet);
        }

        private bool provaSubnet(int hostUtilizzare, int posizioneRete) //calcola se con questa subnet posso fare questa rete
        {
            return ((int)Math.Pow(2, 32 - subMusk[posizioneRete])) - 2 >= hostUtilizzare;
        }
        public override string esegui()
        {
            int host = 0;
            int posizione = 0;
            foreach (int i in retiHost)
            {
                if (posizione % 2 == 0)
                {
                    host = i;
                    if (provaSubnet(host, posizione) == false) { return "la rete non si può fare"; }
                }
                else
                {
                    //creazioneRetiUnTipo(host,i);
                    creazioneRotteStatiche();
                }
                posizione++;
            }
            
            return "la rete si può fare \n" + stampaHostDisponibiliReti() + stampaRete() + "ROTTE STATICHE \n" + stampaRotteStaiche();
        }
    }
}
