namespace cinema.classi
{
    public class Posto
    {
        public int Id {  get; set; } 
        public string Sala { get; set; }
        public string Fila { get; set; }
        public int Numero { get; set; }
        public bool Occupato { get; set; } = false;
    }
}
