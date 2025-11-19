using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Internal;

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
            ConsoleKeyInfo wybranafunkcjonalnosc;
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
                Console.WriteLine("\n\t\tNaciśnięcie odpowiedznego (A,B,C,D,E,F,G,X)");
                //wczytanie kodu naciśniętego klawisza
                wybranafunkcjonalnosc = Console.ReadKey();
                //rozpoznanie wybreanej funkcjonalności
                switch (wybranafunkcjonalnosc.Key)
                {
                    case ConsoleKey.A:
                        SumaWyrazówCiąguLiczbowego();
                        break;
                    case ConsoleKey.B:
                        IloczynWyrazówCiąguLiczbowego();
                        break;
                    case ConsoleKey.C:
                        ŚredniaArytmetycznaWyrazówCiąguLiczbowego();
                        break;
                    case ConsoleKey.D:
                        // TODO: Implementacja pierwiastków równania kwadratowego
                        Console.WriteLine("\n\n\tFunkcja w trakcie implementacji...");
                        Console.ReadKey();
                        break;
                    case ConsoleKey.E:
                        ObliczenieWartościWielomianu();
                        break;
                    case ConsoleKey.F:
                        SymbolNewtona();
                        break;
                    case ConsoleKey.G:
                        // TODO: Konwersja zapisu liczby
                        Console.WriteLine("\n\n\tFunkcja w trakcie implementacji...");
                        Console.ReadKey();
                        break;
                    case ConsoleKey.X:
                        break;
                    default:
                        Console.WriteLine("\n\n\tBłąd: Nieprawidłowy klawisz!");
                        Console.ReadKey();
                        break;
                }
            } while (wybranafunkcjonalnosc.Key != ConsoleKey.X);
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
                //wypisanie menu kalkulatora indywidualnego
                Console.WriteLine("\n\n\n\t\tKALKULATOR INDYWIDUALNY");
                Console.WriteLine("\n\n\tMENU");
                Console.WriteLine("\n\t\tA. Obliczanie średniej harmonicznej wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tB. Obliczanie średniej kwadratowej wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tC. Obliczanie średniej potęgowej (średniej uogólnionej) wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tD. Obliczanie średniej geometrycznej wyrazów ciągu liczbowego");
                Console.WriteLine("\n\t\tE. Obliczanie ceny jednostki paszy (według średniej ważonej) składajacej się (utworzonej, skomponowanej) z kilku składników");
                Console.WriteLine("\n\t\tF. Konwersja znakowego zapisu liczby naturalnej w systemie liczbowym o postawie" +
                    "'p' na liczbę naturalną zapisaną znakowo w systemie liczbowym o podstawie liczbowej 'q'");
                Console.WriteLine("\n\t\tX. Zakończenie działania (wyjście z) 'Kalkulatora indywidualnego'");
                //Podpowiedź dla użytkownika programu
                Console.WriteLine("\n\t\tNaciśnięcie odpowiedznego (A,B,C,D,E,F,X)");
                //wczytanie kodu naciśniętego klawisza
                wybranafunkcjakalkindy = Console.ReadKey();
                //rozpoznanie wybreanej funkcjonalności
                switch (wybranafunkcjakalkindy.Key)
                {
                    case ConsoleKey.A:
                        Sredniaharmoniczna();
                        break;
                    case ConsoleKey.B:
                        //Średnia kwadratowa
                        ŚredniaKwadratowa();
                        break;
                    case ConsoleKey.C:
                        //Średnia potęgowa
                        ŚredniaPotegowa();
                        break;
                    case ConsoleKey.D:
                        //Średnia geometryczna
                        ŚredniaGeometryczna();
                        break;
                    case ConsoleKey.E:
                        //Cena paszy
                        CenaJednostkiPaszy();
                        break;
                    case ConsoleKey.F:
                        // TODO: Konwersja systemów
                        KonwersjaSystemowLiczbowych();
                        break;
                    case ConsoleKey.X:
                        break;
                    default:
                        Console.WriteLine("\n\n\tBłąd: Nieprawidłowy klawisz!");
                        Console.ReadKey();
                        break;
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
                textZaproszenia = string.Format("podaj wartość {0} wyrazu ciągu liczbowego ", i);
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
            //zmiana koloru
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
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
                textZaproszenia = string.Format("podaj wartość {0} wyrazu ciągu liczbowego ", i);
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
            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            Console.ReadKey();
        }

        static void ŚredniaArytmetycznaWyrazówCiąguLiczbowego()
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();

            ushort n;
            float a, Suma = 0.0f;
            string textZaproszenia;

            do
            {
                n = WczytajLiczbeNaturalna("Podaj liczność ciągu liczbowego 'n'");
                if (n == 0)
                    Console.WriteLine("\n\tERROR: podana liczność ciągu liczbowego nie spełnia warunku wejściowego: n > 0");
            } while (n == 0);

            for (int i = 1; i <= n; i++)
            {
                textZaproszenia = string.Format("Podaj wartość {0} wyrazu ciągu liczbowego", i);
                a = WczytajLiczbeRzeczywista(textZaproszenia);
                Suma += a;
            }

            float srednia = Suma / n;

            Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ:");
            Console.WriteLine($"\n\tŚrednia arytmetyczna {n} liczb = {srednia,8:F4}");
            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            Console.ReadKey();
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
                Console.Write(Zaproszenie);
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
            //zmiana koloru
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
                textZaproszenia = string.Format("Podaj wartość {0} - ego współczynnika wielomianu", n - i);
                a = WczytajLiczbeRzeczywista(textZaproszenia);
                // iteracyjne obliczenia wartości wielomianu
                Wx = Wx * X + a;
            }
            // wypisanie wyniku
            Console.WriteLine("\n\n\tWYNIK: Obliczona wartość wielomianu (stopnia: {0}) jest równa: {1, 8:F3}", n, Wx);
            Console.WriteLine("\n\tdla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();
        }

        static void SymbolNewtona()
        {
            //zmiana kolorów
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            // deklaracja zmiennych dla przechowywania wczytania daych wejściowych
            ushort n, k;
            long SymbolNewtona;
            //wczytanie danych wejściowych i sprawdzenie warunków wejściowych
            do
            {
                n = WczytajLiczbeNaturalna("Podaj wartość 'n'");
                k = WczytajLiczbeNaturalna("Podaj wartość 'k'");
                // sprawdzenie warunków wejściowych
                if (k > n)
                {
                    Console.WriteLine("\n\tERROR: Podane wartości nie spełniają warunków: 0 ≤ k ≤ n");
                    Console.WriteLine("Podaj te wartości ponownie!!!");
                }
            } while (k > n);
            // obliczenie wartości symbolu Newtona
            SymbolNewtona = Silnia(n) / (Silnia(k) * Silnia(n - k));
            //wypisanie wyniku
            Console.WriteLine("\n\n\tWYNIK: obliczona wartość symbolu Newtona " +
                $"(dla podanego n = {n} oraz k = {k}) jest równa : C({n}, {k}) = {SymbolNewtona}");
            Console.WriteLine("\n\tDla kontuacji działania programu nacisnij dowolny klawisz");
            //oczekiwanie na kliknięcie klawisza
            Console.ReadKey();
        }

        // deklaracja metody silnia
        static long Silnia(int n)
        {
            if (n == 0 || n == 1)
                return 1;
            return n * Silnia(n - 1);
        }

        static void ŚredniaKwadratowa()
        {
            // Zmiana koloru konsoli
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Clear();

            Console.WriteLine("\n\t=== PIERWIASTKI RÓWNANIA KWADRATOWEGO ax² + bx + c = 0 ===\n");

            float a, b, c;
            float delta, x1, x2;

            // Wczytanie współczynnika a (a ≠ 0)
            do
            {
                a = WczytajLiczbeRzeczywista("Podaj współczynnik 'a' (a ≠ 0)");
                if (a == 0.0f)
                    Console.WriteLine("\n\tBŁĄD: Współczynnik 'a' nie może być równy 0!");
            } while (a == 0.0f);

            // Wczytanie współczynników b i c
            b = WczytajLiczbeRzeczywista("Podaj współczynnik 'b'");
            c = WczytajLiczbeRzeczywista("Podaj współczynnik 'c'");

            // Obliczenie delty
            delta = b * b - 4 * a * c;

            Console.WriteLine("\n\tWYNIKI OBLICZEŃ:");

            // Rozpatrzenie przypadków
            if (delta > 0)
            {
                x1 = (-b + (float)Math.Sqrt(delta)) / (2 * a);
                x2 = (-b - (float)Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine($"\n\tDelta = {delta,8:F4} > 0 → dwa pierwiastki rzeczywiste:");
                Console.WriteLine($"\t\tx1 = {x1,8:F4}");
                Console.WriteLine($"\t\tx2 = {x2,8:F4}");
            }
            else if (delta == 0)
            {
                x1 = -b / (2 * a);
                Console.WriteLine($"\n\tDelta = 0 → jeden pierwiastek rzeczywisty (podwójny):");
                Console.WriteLine($"\t\tx0 = {x1,8:F4}");
            }
            else
            {
                float czescRzeczywista = -b / (2 * a);
                float czescUrojona = (float)Math.Sqrt(-delta) / (2 * a);
                Console.WriteLine($"\n\tDelta = {delta,8:F4} < 0 → brak pierwiastków rzeczywistych.");
                Console.WriteLine($"\tPierwiastki zespolone:");
                Console.WriteLine($"\t\tx1 = {czescRzeczywista,8:F4} + {czescUrojona,8:F4}i");
                Console.WriteLine($"\t\tx2 = {czescRzeczywista,8:F4} - {czescUrojona,8:F4}i");
            }

            // Pauza
            Console.WriteLine("\n\n\tNaciśnij dowolny klawisz, aby wrócić...");
            Console.ReadKey();
        }
        static void ŚredniaPotegowa()
        {
            // Ustawienie wyglądu konsoli
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            Console.WriteLine("\n\t=== ŚREDNIA POTĘGOWA (UOGÓLNIONA) ===\n");

            ushort n;
            float p; // wykładnik potęgi
            float sumaPoteg = 0.0f;
            string tekstZaproszenia;

            // 1. Wczytaj liczbę elementów n > 0
            do
            {
                n = WczytajLiczbeNaturalna("Podaj liczbę elementów ciągu (n > 0)");
                if (n == 0)
                    Console.WriteLine("\n\tBŁĄD: Liczba elementów musi być większa od zera!");
            } while (n == 0);

            // 2. Wczytaj wykładnik potęgi p (p ≠ 0)
            do
            {
                p = WczytajLiczbeRzeczywista("Podaj wykładnik potęgi 'p' (p ≠ 0)");
                if (p == 0.0f)
                    Console.WriteLine("\n\tBŁĄD: Wykładnik potęgi nie może być równy 0!");
            } while (p == 0.0f);

            // 3. Wczytaj n liczb dodatnich (x > 0) — wymagane dla potęg ujemnych i pierwiastków
            for (int i = 1; i <= n; i++)
            {
                float x;
                do
                {
                    tekstZaproszenia = $"Podaj {i}. liczbę dodatnią (x{i} > 0)";
                    x = WczytajLiczbeRzeczywista(tekstZaproszenia);
                    if (x <= 0)
                        Console.WriteLine("\n\tBŁĄD: Liczba musi być dodatnia (x > 0)!");
                } while (x <= 0);

                // Dodaj x^p do sumy
                sumaPoteg += (float)Math.Pow(x, p);
            }

            // 4. Oblicz średnią potęgową
            float sredniaPotegowa = (float)Math.Pow(sumaPoteg / n, 1.0f / p);

            // 5. Wyświetl wynik
            Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ:");
            Console.WriteLine($"\tŚrednia potęgowa rzędu p = {p,6:F2} dla {n} liczb:");
            Console.WriteLine($"\t\t= {sredniaPotegowa,10:F6}");

            // 6. Pauza
            Console.WriteLine("\n\n\tNaciśnij dowolny klawisz, aby wrócić...");
            Console.ReadKey();
        }
        static void ŚredniaGeometryczna()
        {
            // Ustawienie wyglądu konsoli
            Console.BackgroundColor = ConsoleColor.DarkCyan;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            Console.WriteLine("\n\t=== ŚREDNIA GEOMETRYCZNA ===\n");

            ushort n;
            float iloczyn = 1.0f;
            string tekstZaproszenia;

            // 1. Wczytaj liczbę elementów n > 0
            do
            {
                n = WczytajLiczbeNaturalna("Podaj liczbę elementów ciągu (n > 0)");
                if (n == 0)
                    Console.WriteLine("\n\tBŁĄD: Liczba elementów musi być większa od zera!");
            } while (n == 0);

            // 2. Wczytaj n liczb dodatnich (x > 0) — wymagane dla pierwiastka
            for (int i = 1; i <= n; i++)
            {
                float x;
                do
                {
                    tekstZaproszenia = $"Podaj {i}. liczbę dodatnią (x{i} > 0)";
                    x = WczytajLiczbeRzeczywista(tekstZaproszenia);
                    if (x <= 0)
                        Console.WriteLine("\n\tBŁĄD: Liczba musi być dodatnia (x > 0)!");
                } while (x <= 0);

                // Mnożenie przez x (zabezpieczenie przed przepełnieniem)
                if (iloczyn > float.MaxValue / x)
                {
                    Console.WriteLine("\n\tBŁĄD: Przekroczono zakres float – iloczyn zbyt duży!");
                    Console.WriteLine("\n\tNaciśnij dowolny klawisz, aby wrócić...");
                    Console.ReadKey();
                    return;
                }
                iloczyn *= x;
            }

            // 3. Oblicz średnią geometryczną: (iloczyn)^(1/n)
            float sredniaGeometryczna = (float)Math.Pow(iloczyn, 1.0f / n);

            // 4. Wyświetl wynik
            Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ:");
            Console.WriteLine($"\tŚrednia geometryczna {n} liczb:");
            Console.WriteLine($"\t\t= {sredniaGeometryczna,10:F6}");

            // 5. Pauza
            Console.WriteLine("\n\n\tNaciśnij dowolny klawisz, aby wrócić...");
            Console.ReadKey();
        }
        static void CenaJednostkiPaszy()
        {
            // Ustawienie wyglądu konsoli
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Clear();

            Console.WriteLine("\n\t=== CENA JEDNOSTKI PASZY (ŚREDNIA WAŻONA) ===\n");

            ushort n;
            float sumaCeneWage = 0.0f;
            float sumaWagi = 0.0f;
            string tekstZaproszenia;

            // 1. Wczytaj liczbę składników n > 0
            do
            {
                n = WczytajLiczbeNaturalna("Podaj liczbę składników paszy (n > 0)");
                if (n == 0)
                    Console.WriteLine("\n\tBŁĄD: Liczba składników musi być większa od zera!");
            } while (n == 0);

            // Tabele do wyników (jak w PDF)
            Console.WriteLine("\n\tDANE WEJŚCIOWE:");
            Console.WriteLine("\n\tSkładnik\tWaga (kg)\tCena/kg (zł)\tCena całkowita (zł)");
            Console.WriteLine("\t--------\t---------\t------------\t-----------------");

            // 2. Wczytaj n składników: waga > 0, cena
            float[] wagi = new float[n];
            float[] ceny = new float[n];
            for (int i = 0; i < n; i++)
            {
                // Waga
                do
                {
                    tekstZaproszenia = $"Podaj wagę {i + 1}. składnika (w > 0 kg)";
                    wagi[i] = WczytajLiczbeRzeczywista(tekstZaproszenia);
                    if (wagi[i] <= 0)
                        Console.WriteLine("\n\tBŁĄD: Waga musi być dodatnia (w > 0)!");
                } while (wagi[i] <= 0);

                // Cena/kg
                ceny[i] = WczytajLiczbeRzeczywista($"Podaj cenę {i + 1}. składnika (zł/kg)");

                // Cena całkowita = waga * cena
                float cenaCalkowita = wagi[i] * ceny[i];
                Console.WriteLine($"\t  {i + 1,-8}\t{wagi[i],7:F1}\t\t{ceny[i],9:F2}\t\t{cenaCalkowita,14:F2}");

                // Sumy do średniej
                sumaCeneWage += cenaCalkowita;
                sumaWagi += wagi[i];
            }

            // 3. Oblicz cenę za 1kg: suma(cena_całkowita) / suma(wag)
            float cenaJednostkowa = (sumaWagi > 0) ? sumaCeneWage / sumaWagi : 0;

            // 4. Wyświetl wyniki (jak w PDF)
            Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ:");
            Console.WriteLine($"\tCena 1 kg mieszanki (średnia ważona) = {cenaJednostkowa,8:F2} zł/kg");

            // 5. Pauza i powrót
            Console.WriteLine("\n\n\tNaciśnij dowolny klawisz, aby wrócić...");
            Console.ReadKey();
        }
        static void KonwersjaSystemowLiczbowych()
        {
            // Ustawienie wyglądu konsoli
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            Console.WriteLine("\n\t=== KONWERSJA SYSTEMÓW LICZBOWYCH (p → q) ===\n");

            int p, q;
            string liczbaZnakowa;

            // 1. Wczytaj p (podstawa wejściowa, 2-36)
            do
            {
                p = (int)WczytajLiczbeNaturalna("Podaj podstawę p (2-36)");
                if (p < 2 || p > 36)
                    Console.WriteLine("\n\tBŁĄD: Podstawa musi być w zakresie 2-36!");
            } while (p < 2 || p > 36);

            // 2. Wczytaj liczbę znakową w p
            liczbaZnakowa = WczytajLancuchZnakow("Podaj liczbę w systemie p (znaki 0-9,A-Z)");
            if (!IsValidNumber(liczbaZnakowa, p))
            {
                Console.WriteLine("\n\tBŁĄD: Nieprawidłowe znaki dla podstawy p!");
                Console.WriteLine("\n\tNaciśnij dowolny klawisz...");
                Console.ReadKey();
                return;
            }

            // Etap 1: Konwersja do dziesiętnej
            long liczbaDziesietna = ConvertFromBase(liczbaZnakowa, p);

            // 3. Wczytaj q (podstawa wyjściowa, 2-36)
            do
            {
                q = (int)WczytajLiczbeNaturalna("Podaj podstawę q (2-36)");
                if (q < 2 || q > 36)
                    Console.WriteLine("\n\tBŁĄD: Podstawa musi być w zakresie 2-36!");
            } while (q < 2 || q > 36);

            // Etap 2: Konwersja do q
            string liczbaWQ = ConvertToBase(liczbaDziesietna, q);

            // Wyświetl wyniki
            Console.WriteLine("\n\n\tWYNIKI OBLICZEŃ:");
            Console.WriteLine($"\tLiczba w p={p}: {liczbaZnakowa}");
            Console.WriteLine($"\tLiczba dziesiętna: {liczbaDziesietna}");
            Console.WriteLine($"\tLiczba w q={q}: {liczbaWQ}");

            Console.WriteLine("\n\n\tNaciśnij dowolny klawisz, aby wrócić...");
            Console.ReadKey();
        }

        // Pomocnicze metody (dodaj je w regionie)
        static bool IsValidNumber(string num, int baseP)
        {
            foreach (char c in num.ToUpper())
            {
                if ((c < '0' || c > '9') && (c < 'A' || c > 'Z')) return false;
                int val = (c <= '9') ? c - '0' : c - 'A' + 10;
                if (val >= baseP) return false;
            }
            return true;
        }

        static long ConvertFromBase(string num, int baseP)
        {
            long result = 0;
            foreach (char c in num)
            {
                int val = char.IsDigit(c) ? c - '0' : c - 'A' + 10;
                result = result * baseP + val;
            }
            return result;
        }

        static string ConvertToBase(long num, int baseQ)
        {
            if (num == 0) return "0";
            string result = "";
            while (num > 0)
            {
                int rem = (int)(num % baseQ);
                char digit = (rem < 10) ? (char)('0' + rem) : (char)('A' + rem - 10);
                result = digit + result;
                num /= baseQ;
            }
            return result;
        }

        static string WczytajLancuchZnakow(string prompt)
        {
            Console.Write("\n\t" + prompt + ": ");
            return Console.ReadLine().Trim();
        }
        #endregion
    }

}