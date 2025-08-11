using eserciziVLSM;
/* MODFICHE: ho fatto due classi figlie di fareEsercizVLSM per rendere il lavor un po' più ordinato e risparmiando memoria*/
IP ip = new IP(172, 16, 0, 0);
fareEsercizioVLSM a = new esercizioVLSMMaschera(ip, true, 1,200, 1, 150, 1, 100);
Console.WriteLine(a.esegui());

