namespace cinema.classi
{
    public class Biglietto
    {
        public int Id { get; set; }
        public string Uuid { get; set; } 
        public DateTime DataOraAcquisto { get; set; }
        public Posto PostoAssegnato { get; set; }
        // foreign key posto
        public int PostoAssegnatoRIF { get; set; }
        public Decimal Costo { get; set; }
        // foreign key proiezione
        public int ProiezioneRIF { get; set; } 
        public Proiezione Proiezione { get; set; }
    }
}