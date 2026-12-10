namespace YMH219_Translator
{
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public override string ToString()
        {
            return Ad;
        }

        public static Dil[] TumDiller()
        {
            return new Dil[]
            {
                new Dil("tr", "Türkçe"),
                new Dil("en", "İngilizce"),
                new Dil("de", "Almanca"),
                new Dil("fr", "Fransızca"),
                new Dil("es", "İspanyolca"),
                new Dil("it", "İtalyanca"),
                new Dil("ru", "Rusça"),
                new Dil("ar", "Arapça")
            };
        }
    }
}