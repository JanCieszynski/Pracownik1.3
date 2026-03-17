using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    internal class Pracownik
    {
        public string imie;
        public string nazwisko;
        public string stanowisko;
        public DateTime data_urodzenia;
        public string adres;
        public string numer_telefonu;
        public bool Zatrudniony;
        public double pensja;

        public Pracownik(string imie, string nazwisko, string stanowisko, DateTime data_urodzenia, string adres, string numer_telefonu, double pensja)
        {
            this.imie = imie;
            this.nazwisko = nazwisko;
            this.stanowisko = stanowisko;
            this.data_urodzenia = data_urodzenia;
            this.adres = adres;
            this.numer_telefonu = numer_telefonu;
            this.pensja = pensja;
            this.Zatrudniony = false;
        }
        public void WypiszInformacje()
        {
            Console.WriteLine($"imie: {this.imie}\nnazwisko:{this.nazwisko}\nstanowisko: {this.stanowisko}\ndata_urodzenia: {this.data_urodzenia}\nadres: {this.adres}\nnumer_telefonu: {this.numer_telefonu}\nzatrudniony: {this.Zatrudniony}\npensja; {this.pensja}   ");
        }
        public void Wyplata()
        {

            {
                Console.WriteLine("Wyplacono wynagrodzenie: " + pensja + " PLN");
            }

        }
        public void Zatrudnij()
        {
        if (!Zatrudniony)
        {
            Zatrudniony = true;
            Console.WriteLine("Zatrudniles pracownika :>");
        }
        else
        {
            Console.WriteLine("Nie zatrudniles pracownika :c");
        }
    }
        public void Zwolnij()
        {
        if (Zatrudniony)
        {
            Zatrudniony = false;
            Console.WriteLine("Zwolniles pracownika ;c");
        }
        else
        {
            Console.WriteLine("nie zatrudniles go nawet :c");
        }

    }
        public void Awansuj(string Stanowiskoo, double Pensjaa)
        {

            stanowisko = Stanowiskoo;
            pensja = Pensjaa;
            Console.WriteLine("Pracownik awansowal na stanowisko: " + stanowisko);


        }
        public void WypiszInformacje2()
        {
            Console.WriteLine($"imie: {this.imie}\nnazwisko:{this.nazwisko}\nstanowisko: {this.stanowisko}\ndata_urodzenia: {this.data_urodzenia}\nadres: {this.adres}\nnumer_telefonu: {this.numer_telefonu}\nzatrudniony: {this.Zatrudniony}\npensja; {this.pensja}   ");
        }

    }


