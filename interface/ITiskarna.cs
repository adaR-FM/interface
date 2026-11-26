namespace Interface
{
    public interface ITiskarna
    {
        int PocetPapiru{get;}
        bool BarevnyTisk{get; set;}
        void Tiskni(string dokument);
    }
}