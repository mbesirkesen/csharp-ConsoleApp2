namespace ConsoleApp2
{
    internal class Insan
    {
        public string Isim { get; set; } = string.Empty;

        public int Kilo { get; set; }

        public int Boy { get; set; }

        public override string ToString() => $"{Isim}: {Kilo} kg, {Boy} cm";
    }
}
