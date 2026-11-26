namespace Interface
{
    public interface IMultifunkcniZarizeni : IPripojitelne, ITiskarna, ISkener
    {
      string Nazev { get; set; }
      string SerioveCislo {get; init;}

      bool JePripravenaKTisku => PocetPapiru > 0 && RozliseniDpi > 0 && JePripojene;
    }
}