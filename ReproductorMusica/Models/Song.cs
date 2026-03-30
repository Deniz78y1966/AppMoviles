namespace ReproductorMusica.Models
{
    public class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string FileName { get; set; }

        public string DisplayText => $"{Title} - {Artist}";
    }
}

