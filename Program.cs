using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Internal;

namespace ProjektNr1_Kubala_NR75771
{
    internal class Program
    {



        static void Main(string[] args)
        {
            //deklaracje globalne
            ConsoleKeyInfo WybranaFunkcjonalność;
            //formatowanie okna konsoli
            Console.SetWindowSize(40, 40);
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WindowHeight = 50;
            Console.WindowWidth = 155;
            Console.Clear();
            //Wyświetlenie menu programu

            do
            {
                Console.WriteLine("\n\n\n\t\t\tProjektNr!_Kubala_75771");
                Console.WriteLine("\n\t\tUmożliwia wielokrotne oblicznie" + "(powtarzanie) wybranych wielkości matematycznych");
                Console.WriteLine();
                //wypisanie pozycji menu projektunr1
                Console.WriteLine("\n\tMenu funkcjonalne projektu nr1");
                Console.WriteLine("\n\t\tA. kalkulator laboratoryjny");
                Console.WriteLine("\n\t\tB. kalkulator indywidualny");
                Console.WriteLine("\n\t\tX. zakończenie programu");
                //Wyświetlenie podpowiedzi (co ma teraz zrobić) dla użytkownika
                Console.WriteLine("\n\tNaciśnięciem jednego z klawiszy funkcjonalych (A, B lub X wybierz jedną z funcjonaloności) ");
                //wczytanie kodu naciśniętego klawisza
                WybranaFunkcjonalność = Console.ReadKey();
                //rozpoznanie klawisz
                if (WybranaFunkcjonalność.Key == ConsoleKey.A)

                    //przejscie do kalkulaora laboratoryjnego
                    KalkulatorLaboratoryjny();
                else
                    if (WybranaFunkcjonalność.Key == ConsoleKey.B)
                    //przejście do kalkulatora indywidualnego
                    Kalkulatorindywidualny();
                else
                    if (WybranaFunkcjonalność.Key != ConsoleKey.X)
                {//Bład przy wyborze
                    Console.WriteLine("\n\n\tError proszę wybrać klawisz!!!");
                    Console.WriteLine("\n\t popraw się!!");
                }

            } while (WybranaFunkcjonalność.Key != ConsoleKey.X);

            //wypisanie informacji a Atorze Programu
            Console.WriteLine("\n\n\t Autor programu: Wojciech Kubala 75771");
            Console.WriteLine("\n\tData wykonanych zadań: {0}", DateTime.Now);
            //chwilowe zatrzymanie programu
            Console.WriteLine("\n\n\tDla zakończenia programu naciśnij dowolny klawisz");
            //oczekiwanie na naciśnięcie klawisza
            Console.ReadKey();
        }
        #region deklaracja kalkulatorów
        static void KalkulatorLaboratoryjny()
        {//deklaracja makiety programowej
         //zmiana koloru
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            //Opis funkcjonalności
            //Console.WriteLine("\n\n\n\tPrzepraszam, ale jestem w trakcie implementacji");
            //Chwilowe zatrzymanie programu
            //implementacja rzeczywista kalkulatora

            ConsoleKeyInfo wybranafunkjonalnosc;
            do//dla powtarzania obliczeń wielkości matematycznych
            {
                //czyszczenie konsoli
                Console.Clear();
                //wypisanie menu kalkulatora laboratoryjnego
                Console.WriteLine("\n\n\n\t\tKALKULATOR LABORATORYJNY");
                Console.WriteLine("\n\n\tMenu");
                Console.WriteLine("\n\t\tA. suma wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tB. Iloczyn wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tC. średnia arytmetyczna wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tD. Pierwiastki równania kwadratowe");
                Console.WriteLine("\n\t\tE.Watość wielomianu n-tego stopnia ");
                Console.WriteLine("\n\t\tF. Współczynnik netwona");
                Console.WriteLine("\n\t\tG.Konwersja znakowego zapisu liczby");
                Console.WriteLine("\n\t\tX. wyjście z kalkulatora laboratoryjnego");
                //Podpowiedź dla użytkownika programu
                Console.WriteLine("\n\t\tNaciśnięcie odpowiedzniego (A,B,C,D,E,F,G,X)");
                //wczytanie kodu naciśniętego klawisza
                wybranafunkjonalnosc = Console.ReadKey();
                //rozpoznanie wybreanej funkcjonalności
                switch (wybranafunkjonalnosc.Key)
                {
                    case ConsoleKey.A:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:suma wyrazów ciągu liczbowego
                        SumaWyrazówCiąguLiczbowego();
                        break;

                    case ConsoleKey.B:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:Iloczyn wyrazów ciągu liczbowego
                        IloczynWyrazówCiąguLiczbowego();
                        break;

                    case ConsoleKey.C:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:średnia arytmetyczna wyrazów ciągu liczbowego
                        ŚredniaArytmetycznaWyrazówCiąguLiczbowego();
                        break;

                    case ConsoleKey.D:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:Pierwiastki równania kwadratowe
                        break;

                    case ConsoleKey.E:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:Watość wielomianu n-tego stopnia
                        ObliczenieWartościWielomianu();
                        break;

                    case ConsoleKey.F:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:Współczynnik netwona
                        SymbolNewtona();
                        break;

                    case ConsoleKey.G:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:Konwersja znakowego zapisu liczby
                        break;

                    case ConsoleKey.X:
                        Console.WriteLine("to jest makieta");
                        //tutaj bedzie wywołanie metody:wyjście z kalkulatora laboratoryjnego
                        break;
                    default:
                        //blad
                        Console.WriteLine();
                        break;
                        //od switch
                }
            } while (wybranafunkjonalnosc.Key != ConsoleKey.X);





            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();

        }
        static void Kalkulatorindywidualny()
        {

            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            ConsoleKeyInfo wybranafunkcjakalkindy;
            do//dla powtarzania obliczeń wielkości matematycznych
            {
                //czyszczenie konsoli
                Console.Clear();
                //wypisanie menu kalkulatora laboratoryjnego
                Console.WriteLine("\n\n\n\t\tKALKULATOR INDYWIDUALNY");
                Console.WriteLine("\n\n\tMENU");
                Console.WriteLine("\n\t\tA. Obliczanie średniej harmonicznej wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tB. Obliczanie średniej kwadratowej wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tC. Obliczanie średniej potęgowej (średniej uogólnionej) wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tD. Obliczanie średniej geometrycznej wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tE. Obliczanie ceny jednostki paszy (według średniej ważonej) składajacej się (utworzonej, skomponowanej) z kilku składników");
                Console.WriteLine("\n\t\tF. Konwersja znakowego zapisu liczby naturalnej w systemie liczbowym o postawie" +
                    "'p' na liczbę naturalną zapisaną znakowo w systemie liczbowym o podstawie liczbowej 'q'");
                Console.WriteLine("\n\t\tX. Zakończenie działania (wyjście z) 'Kalkulatora indywidualnego'" );
                //Podpowiedź dla użytkownika programu
                Console.WriteLine("\n\t\tNaciśnięcie odpowiedzniego (A,B,C,D,E,F,G,X)");
                //wczytanie kodu naciśniętego klawisza
                wybranafunkcjakalkindy = Console.ReadKey();
                //rozpoznanie wybreanej funkcjonalności
                switch (wybranafunkcjakalkindy.Key)
                {
                    case ConsoleKey.A:
                        //Wywyłoanie metody obliczanie średniej harmonicznej
                        Sredniaharmoniczna();
                        break;

                    case ConsoleKey.B:
                        Console.WriteLine("to jest makieta");
                        //Wywołanie metody obliczanie średniej kwadratowej 
                        IloczynWyrazówCiąguLiczbowego();
                        break;

                    case ConsoleKey.C:
                        Console.WriteLine("to jest makieta");
                        //Wywołanie metody obliczanie średniej potęgowej
                        ŚredniaArytmetycznaWyrazówCiąguLiczbowego();
                        break;

                    case ConsoleKey.D:
                        Console.WriteLine("to jest makieta");
                        //Wywołanie metody obliczanie średniej geometrycznej
                        break;

                    case ConsoleKey.E:
                        Console.WriteLine("to jest makieta");
                        //Wywołanie metody ceny jednostki paszy
                        break;

                    case ConsoleKey.F:
                        Console.WriteLine("to jest makieta");
                        //Konwersja jednostki z liczby dziesiętnej na liczbę binarną 
                        break;

                    case ConsoleKey.X:
                        Console.WriteLine("to jest makieta");
                        //wyjście z kalkulatora Indywidualnego
                        break;
                    default:
                        //blad
                        Console.WriteLine();
                        break;
                        //od switch
                }
            } while (wybranafunkcjakalkindy.Key != ConsoleKey.X);





            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();

        }

        
        #endregion
        #region Metody kalkulatora laboratoryjnego
        static void SumaWyrazówCiąguLiczbowego()
        {
            //zmiana koloru
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //deklaracje zmeinnych do prezchowania danych wejściowych i pośrednich wyników obliczeń
            ushort N;
            float a, Suma;
            //wczytanie ze sprawdzeniem liczności ciągu liczbowego
            do
            {//wczytanie liczności wyrazów ciągu liczbowego
                N = WczytajLiczbeNaturalna("Podaj liczność wyrazów ciągu liczbowego");

                //sprawdzenie warunku wejściowego N >0
                if (N == 0)

                    //Sygnalizacja błedu
                    Console.WriteLine("\n\tERROR: podana liczba naturalna nie spełnia warunku wejściowego n>0 podaj poprawna wartość");




            } while (N == 0);
            //gdy jestes tutaj to na pewno: N>0
            //obliczame sume wyrazow
            Suma = 0.0F;//ustalenie początkowego stanu obliczeń
            string textZaproszenia;
            //iteracyjne sumowanie wyrazow ciągu liczbowego
            for (int i = 1; i <= N; i++)
            {//zredagowanie textu zaproszenia
                textZaproszenia = string.Format("podaj wartość {0} pierwszego wyrazu ciągu liczbowego ", i);
                //wczytanie wartości i-tego wyrazu ciągu liczbowego
                a = WczytajLiczbeRzeczywista(textZaproszenia);
                //wykonanie iteracyjnego wzoru sumowania wyrazów ciągu liczbowego
                Suma = Suma + a;

            }
            //wypisanie wyniku obliczen
            Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ: ");
            Console.WriteLine("\n\tObliczona suma wyrazów ciągu liczbowego o liczności: {0} jest równa:{1, 8:F3}", N, Suma);




            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();

        }
        static void IloczynWyrazówCiąguLiczbowego()
        {
            {
                //zmiana koloru
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Clear();
                Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
                //deklaracja zmiennych
                ushort N;
                float a, iloczyn;
                //wczytanie ze sprawdzeniem liczności ciągu liczbowego
                do
                {
                    N = WczytajLiczbeNaturalna("podaj liczność wyrazów ciągu liczbowego");
                    //sprawdzenie warunku wejściowego
                    if (N == 0)
                    {
                        Console.WriteLine("\n\tError z liczbą wejściową N>0 !!!!");


                    }

                } while (N == 0);
                //ustalenie początkowego stanu
                iloczyn = 1.0F;
                string textZaproszenia;
                //iteracyjne obliczanie iloczynu
                for (int i = 1; i <= N; i++)
                {
                    //zredagowanie textu zaproszenia
                    textZaproszenia = string.Format("podaj wartość {0} pierwszego wyrazu ciągu liczbowego ", i);

                    do
                    {
                        a = WczytajLiczbeRzeczywista(textZaproszenia);
                        //sprawdzenie warunku wejściowego a !=0
                        if (a == 0.0F)

                            Console.WriteLine("\n\t Error podana wartość nie spełnia waruku wejściowego");

                    } while (a == 0.0F);
                    //tutaj na pewno: a != 0.0F
                    iloczyn = iloczyn * a;

                }
                //wypisanie wyniku obliczń
                Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ: ");
                Console.WriteLine("\n\tObliczona iloczyn wyrazów ciągu liczbowego o liczności: {0} jest równa:{1, 8:F3}", N, iloczyn);

            }
        }

        static void ŚredniaArytmetycznaWyrazówCiąguLiczbowego()
        {
            {
                //zmiana koloru
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Clear();
                Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");

            }
        }
        static ushort WczytajLiczbeNaturalna(string textZaproszenia)
        {
            ushort N;//dla przechowania wczytanej liczby naturalnej
            // deklaracja zmiennej typu string dla zredagowania textu zaproszenia
            string Zaproszenie = "\n\t" + textZaproszenia + ": ";
            Console.Write(Zaproszenie);
            while (!ushort.TryParse(Console.ReadLine(), out N))
            {
                //sygnalizacja błedu
                Console.WriteLine("\n\nERROR: w zapisie liczby naturalnej wystapił niedozwolony znak!!!");
                // Ponowne zaproszenie do programu liczb naturalnych
                Console.WriteLine(Zaproszenie);
            }
            //gdy juz bedziemy tutaj to liczba jest poprawna
            return N;

        }
        static float WczytajLiczbeRzeczywista(string textZaproszenia)
        {
            float liczba;
            string Zaproszenie = "\n\t" + textZaproszenia + ": ";
            Console.Write(Zaproszenie);
            while (!float.TryParse(Console.ReadLine(), out liczba))
            {
                Console.WriteLine("\n\tERROR");
                Console.Write(Zaproszenie);
            }
            return liczba;

        }
        static void ŚredniaArytmetycznaWyrazówCiągu()
        {
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            /* deklaracje zmiennych dla przechowania danych wejściowych i pośrednich 
        * wyników obliczeń */
            ushort n;
            float a, Suma, ŚredniaArytmetyczna;
            string textZaproszenia;
            // wczytanie liczności ciągu liczbowego ze sprawdzenem warunku wejściowego
            do
            {
                n = WczytajLiczbeNaturalna("Podaj liczność ciągu liczbowego 'n'");
                // sprawdzenie warunku wejściowego
                if (n == 0)
                    Console.WriteLine("\n\tERROR: podana liczność ciągu liczbowego" +
                    "nie spełnie warunku wejściowgo: n > 0");
                Console.WriteLine("\n\tPonowenie podaj liczność ciągu liczbowego");

            } while (n == 0);
            // tutaj napewno n > 0
            //Obliczenie licznika we wzorze na średniej arytmetyczna
            Suma = 0.0F; //stan początkowy obliczeń
            for (int i = 0; i <= n; i++);
            {//zredagowanie zaproszenia dla podania wartości i-tegowyrazu ciągu
                textZaproszenia = String.Format("Podaj wartość {0} - ego wyrazu" +
                "ciągu liczbowego", i);
                a = WczytajLiczbeRzeczywista(textZaproszenia);
                //Iteracyjne sumowanie wyrazów ciagu
                Suma = Suma + a;  // lub Suma += a;
            }
            //obliczenie średniej arytmetycznej
            ŚredniaArytmetyczna = Suma / n;
            // lub ŚredniaArytmetyczna = Suma / (float)n;
            //wypisanie wyniku
            Console.WriteLine("\n\n\tWYNIK średnia arytmetyczna wyrazów"+
            "ciągu liczbowego (o liczności; {0}) jest równia : {1,6:F3}",n, ŚredniaArytmetyczna);

            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();
        }
        #endregion
        #region Metody kalkulatora indywidualnego

        static void Sredniaharmoniczna()
        {
            
                // Ustawienie wyglądu
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();

                Console.WriteLine("\n\t=== ŚREDNIA HARMONICZNA ===\n");

                // 1. Wczytaj liczbę elementów (N > 0)
                ushort N;
                do
                {
                    N = WczytajLiczbeNaturalna("Podaj liczbę elementów ciągu (N > 0)");
                    if (N == 0)
                        Console.WriteLine("\n\tBŁĄD: Liczba elementów musi być większa od zera!");
                } while (N == 0);

                // 2. Wczytaj N liczb dodatnich i oblicz sumę odwrotności
                float sumaOdwrotnosci = 0.0f;
                string tekstZaproszenia;

                for (int i = 1; i <= N; i++)
                {
                    float x;
                    do
                    {
                        tekstZaproszenia = $"Podaj {i}. liczbę dodatnią (x{i} > 0)";
                        x = WczytajLiczbeRzeczywista(tekstZaproszenia);

                        if (x <= 0)
                            Console.WriteLine("\n\tBŁĄD: Liczba musi być dodatnia (x > 0)!");
                    } while (x <= 0); // powtarzaj, dopóki nie będzie dodatnia

                    sumaOdwrotnosci += 1.0f / x; // 1/x
                }

                // 3. Oblicz średnią harmoniczną
                float sredniaHarmoniczna = N / sumaOdwrotnosci;

                // 4. Wyświetl wynik
                Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ:");
                Console.WriteLine($"\tŚrednia harmoniczna {N} liczb = {sredniaHarmoniczna,8:F4}");

                // 5. Pauza
                Console.WriteLine("\n\n\tNaciśnij dowolny klawisz, aby wrócić...");
                Console.ReadKey();
            }
        static void ObliczenieWartościWielomianu()
        {
            //zmiania koloru
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            /* deklaracje zmiennych dla przechowania danych wejścioweych i 
            * pośrednich wyników obliczeń */
            ushort n;
            float a, X, Wx;
            string textZaproszenia;
            //wczytanie danych wejściowych
            n = WczytajLiczbeNaturalna("Podaj stopień wielomianu 'n'");
            X = WczytajLiczbeRzeczywista("Podaj wartość zmiennej niezależnej 'X'");
            // oblicznie wartości wielomianu według schematu Hornera
            Wx = 0.0F; // początkowy stan obliczeń 
            for (int i = 0; i <= n; i++)
            {//zredagowanie zaproszenia dla wczytanie wartości i-tego współczynnika
                textZaproszenia = string.Format("Podaj wartość {0} - ego współczynnika " +
                "wielomianu", n-i);
                a = WczytajLiczbeRzeczywista(textZaproszenia);
                // iteracyjne obliczenia wartości wielomianu
                Wx = Wx * X + a;
                
            }
            // wypisanie wyniku
            Console.WriteLine("\n\n\tWYNIK: Obliczona wartość wielomianu " +
            "(stopania: {0}) jest równa: {1, 8:F3}", n, Wx);
            
            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();
            Console.BackgrondColor = ConsoleColor.Blue;
            Console.BackgrondColor = ConsoleColor.Black;
            Console.Clear();

        }
        static void SymbolNewtona()
        {
            //zmiana koloróœ 
            Console.Background = ConsoleColor.Gray;
            Console.Forground = ConsoleColor.Black;
            Console.Clear();
            // deklaracja zmiennych dla przechowywania wczytania daych wejściowych
            ushort n, k;
            ushort SymbolNewtona;
            //wczytanie danych wejściowych i sprawdzenie warunków wejściowych 
            do
            {
                n = WczytajLiczbeNaturalna("Podaj wartość 'n'");
                k = WczytajLiczbeNaturalna("Podaj wartość 'k'");
                // sprawdzenie warunków wejściowych 
                if (!(k >= 0) && (k <= n))
                {
                    Console.WriteLine("\n\tERROR: Podanie wartości dla 'n' i 'k'" +
                    "nie spełniają warunków wejściowych: k >= 0 oraz k<=n");
                    Console.WriteLine("Podaj te wartości ponownie!!!");

                }
            } while (!(k >= 0) && (k <= n));
            // obliczenie wartości symbolu Newtona
            SymbolNewtona = (ushort)(Silnia(n) / (Silnia(k) * Silnia(n - k)));

            //wypisanie wyniku
            Console.Write("\n\n\tWYNIK: obliczona wartość symbolu Newtona " +
            "(dla pdanego n = {0} oraz k = {1}) jest równa : C({0}, {1}) = " +
            "{2}", n, k, SymbolNewtona);

            Console.WriteLine("\n\tDla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();
            Console.BackgrondColor = ConsoleColor.Blue;
            Console.BackgrondColor = ConsoleColor.Black;
            Console.Clear();
        }
        // deklaracja metody silna
        static long Silnia(int n)
        {if (n == 0)
                return 1;
        else
                return n * Silnia(n - 1);

        }

        #endregion
    }
    }
