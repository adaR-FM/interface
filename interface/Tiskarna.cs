namespace Interface
{
    public class Tiskarna : ITiskarna, IPripojitelne
    {
        public void Pripoj(string adresa)
        {
            // Implementace připojení k tiskárně
            Console.WriteLine($"Připojuji k tiskárně - IP adresa: {adresa}");
        }

        public void Odpoj()
        {
            // Implementace odpojení od tiskárny
            Console.WriteLine("Odpojuji od tiskárny");
        }

        public void Tiskni(string dokument)
        {
            // Implementace tisku dokumentu
            Console.WriteLine($"Tisknu dokument: {dokument}");
        }
    }
}