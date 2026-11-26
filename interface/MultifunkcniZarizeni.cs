namespace Interface
{
    public class MultifunkcniZarizeni : IMultifunkcniZarizeni
    {
        public string Nazev { get; set; } = "Multifunkční tiskárna";
        public string SerioveCislo { get; init; } = "";
        public int PocetPapiru { get; private set; } = 10;
        public bool BarevnyTisk { get; set; } = true;
        public int RozliseniDpi { get; set; } = 300;
        public bool JePripojene { get; set; } = false;

        public MultifunkcniZarizeni(string Nazev, string serioveCislo, int pocetPapiru, bool barevnyTisk, int rozliseniDpi, bool jePripojene)
        {
            Nazev = Nazev;
            SerioveCislo = serioveCislo;
            PocetPapiru = pocetPapiru;
            BarevnyTisk = barevnyTisk;
            RozliseniDpi = rozliseniDpi;
            JePripojene = jePripojene;
        }
        public void Pripoj(string adresa)
        {
            // Implementace připojení k zařízení
            Console.WriteLine($"Připojuji k zařízení - IP adresa: {adresa}");
        }

        public void Odpoj()
        {
            // Implementace odpojení od zařízení
            Console.WriteLine("Odpojuji od zařízení");
        }

        public void Tiskni(string dokument)
        {
            // Implementace tisku dokumentu
            Console.WriteLine($"Tisknu dokument: {dokument}");
        }

        public string Skenuj()
        {
            // Implementace skenování dokumentu
            return "Skenovaný dokument";
        }

    }
}