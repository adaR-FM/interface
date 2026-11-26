namespace Interface
{
   class Program
    {
        public static void Main(string[] args)
        {
            //Tiskarna EpsonTiskarna = new Tiskarna();
            //Skener EpsonSkener = new Skener();
            MultifunkcniZarizeni EpsonMultifunkcniZarizeni = new MultifunkcniZarizeni("EPSON-LX-500-MULTI", "SN123456789", 100, true, 600, true);

            //EpsonTiskarna.Tiskni("vyplata.pdf");

            Console.WriteLine(EpsonSkener.Skenuj());

            EpsonMultifunkcniZarizeni.Pripoj("192.168.1.100");
            EpsonMultifunkcniZarizeni.Tiskni("smlouva.docx");

            //Nemohu vytvářet instnance rozhraní
            //IPripojitelne lan = new iPripojitelne();

            ITiskarna [] seznamTiskaren = new ITiskarna[2];

            seznamTiskaren[0] = EpsonTiskarna;
            seznamTiskaren[1] = EpsonMultifunkcniZarizeni;


        }

    } 
}
