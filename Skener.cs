namespace Interface
{
    public class Skener : ISkener, IPripojitelne
    {
        public void Pripoj(string adresa)
        {
            // Implementace připojení ke skeneru
            Console.WriteLine($"Připojuji ke skeneru - IP adresa: {adresa}");
        }

        public void Odpoj()
        {
            // Implementace odpojení od skeneru
            Console.WriteLine("Odpojuji od skeneru");
        }

        public string Skenuj()
        {
            // Implementace skenování dokumentu
            return "Skenovaný dokument";
        }

    }
}