namespace Interface
{
    public interface IPripojitelne
    {
        bool JePripojene { get; set; }
        void Pripoj(string adresa);
        void Odpoj();
    }
}