namespace ConsoleApp4
{
    class BiletKino
    {
        string film = "Gwiezdne Wojny";
        int numerMiejsca = 67;
        double cena = 19.80;
        Boolean czyZarezerwowany;

        public void zarezerwujBilet()
        {
            czyZarezerwowany = true;
            Console.WriteLine($"Czy bilet zostal zarezerwowany {czyZarezerwowany}");
        }
        public void anulujRezerwacje()
        {
            czyZarezerwowany = false;
            if (czyZarezerwowany == false)
            {
                Console.WriteLine("Rezerwacja zostala anulowana");
            }
            else
            {
                Console.WriteLine("Bilet nie zostal anulowany");
            }
        }

        public void wyswietlInformacje()
        {
            Console.WriteLine($"Czy bilet zostal zarezerwowany:{czyZarezerwowany}, nazwa filmu: {film} , cena {cena}, nr miejsca {numerMiejsca}");
        }


        internal class Program
        {
            static void Main(string[] args)
            {
                BiletKino bilet1 = new BiletKino();
                BiletKino bilet2 = new BiletKino();

                bilet1.zarezerwujBilet();
                bilet1.wyswietlInformacje();

                bilet2.zarezerwujBilet();
                bilet2.anulujRezerwacje();
                bilet2.wyswietlInformacje();
            }
        }
    }
}
