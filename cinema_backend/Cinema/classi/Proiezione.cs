namespace cinema.classi
{
    public class Proiezione
    {
        public int Id { get; set; }
        public string Titolo { get; set; }
        public int Durata { get; set; }
        public string Genere { get; set; }
        public string Nazionalita { get; set; }
        public string Lingua { get; set; }
        public string Descrizione { get; set; }
        public String Sala { get; set; }
        public DateTime DataOraProiezione { get; set; }
        public string Locandina { get; set; } 
    }
}
