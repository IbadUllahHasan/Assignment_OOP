namespace Assignment_OOP
{
    public abstract class Hayvan
    {
        public string Ad { get; set; }

        public Hayvan(string ad)
        {
            Ad = ad;
        }

        public abstract string SesCikar();
    }

    public class Kopek : Hayvan
    {
        public Kopek(string ad) : base(ad)
        {
        }

        public override string SesCikar()
        {
            return $"{Ad} (Köpek): Hav hav!";
        }
    }

    public class Ordek : Hayvan
    {
        public Ordek(string ad) : base(ad)
        {
        }

        public override string SesCikar()
        {
            return $"{Ad} (Ördek): Vak vak!";
        }
    }
}