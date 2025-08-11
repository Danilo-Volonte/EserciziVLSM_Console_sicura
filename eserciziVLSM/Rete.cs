using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eserciziVLSM
{
    public class Rete
    {
        public IP network;
        public IP rangeMin; //primo indirizzo IP disponibile
        public IP rangeMax; //ultimo indirizzo IP disponibile 
        public IP broadcast;
        public IP gateaway;
        //public List<RottaStatica> rottaStatiche;


        public Rete(IP network, int hostDisponibili)
        {
            Console.WriteLine(hostDisponibili);
            Console.WriteLine(network.ToString());
            this.network = network;
            rangeMin = network.sommaRestituisce(1);               // primo host utilizzabile
            rangeMax = network.sommaRestituisce(hostDisponibili - 2); // ultimo host utilizzabile
            broadcast = network.sommaRestituisce(hostDisponibili - 1); // broadcast
            gateaway = rangeMin; // di solito il primo host utilizzabile
        }



        public string stampa()
        {
            return $"network: {network}, range: {rangeMin} - {rangeMax}, broadcast: {broadcast}, gateaway: {gateaway}";
        }

        public IP stampaBroadcast() {  return broadcast ; }
    }
}
