
class Program
{
    static void Main()
    {
        Pracownik pracownik1 = new Pracownik("Jan", "Cieszynski", "Pomocnik", new DateTime(2005, 7, 23), "Nowe_ogrody", "111-111-111", 8500);
        pracownik1.WypiszInformacje();
        pracownik1.Wyplata();
        pracownik1.Zatrudnij();
        pracownik1.Awansuj("Prezes", 20000);
        pracownik1.WypiszInformacje2();
        pracownik1.Zwolnij();
        pracownik1.WypiszInformacje2();
    }
}