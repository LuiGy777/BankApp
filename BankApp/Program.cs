using System;
using System.Collections.Generic;
using System.Linq;

namespace SimpleBank
{
    // Klasa reprezentująca klienta banku
    class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
    }

    class Program
    {
        // Inicjalizacja 5 klientów z początkowym stanem konta
        static List<Client> clients = new List<Client>
        {
            new Client { Id = 1, Name = "Jan", Balance = 1000m },
            new Client { Id = 2, Name = "Anna", Balance = 1500m },
            new Client { Id = 3, Name = "Piotr", Balance = 500m },
            new Client { Id = 4, Name = "Kasia", Balance = 2000m },
            new Client { Id = 5, Name = "Marek", Balance = 300m }
        };

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- SYSTEM BANKOWY ---");
                Console.WriteLine("Aktualny stan kont klientów:\n");
                ShowBalances();

                Console.WriteLine("\n-----------------------------");
                Console.WriteLine("Wpisz '0' jako ID nadawcy, aby wyjść z programu.\n");

                // Pobieranie nadawcy
                Console.Write("Wybierz ID nadawcy (od kogo): ");
                if (!int.TryParse(Console.ReadLine(), out int senderId) || senderId == 0)
                {
                    break; // Wyjście z programu
                }

                // Pobieranie odbiorcy
                Console.Write("Wybierz ID odbiorcy (do kogo): ");
                if (!int.TryParse(Console.ReadLine(), out int receiverId)) continue;

                if (senderId == receiverId)
                {
                    Console.WriteLine("\n[BŁĄD] Nie można wysłać przelewu do samego siebie!");
                    WaitForKey();
                    continue;
                }

                // Pobieranie kwoty
                Console.Write("Podaj kwotę przelewu: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
                {
                    Console.WriteLine("\n[BŁĄD] Wprowadzono nieprawidłową kwotę!");
                    WaitForKey();
                    continue;
                }

                // Przetwarzanie przelewu
                ProcessTransfer(senderId, receiverId, amount);
                WaitForKey();
            }
        }

        // Metoda wyświetlająca stan kont
        static void ShowBalances()
        {
            foreach (var client in clients)
            {
                Console.WriteLine($"ID: {client.Id} | {client.Name,-6} | Stan konta: {client.Balance} PLN");
            }
        }

        // Metoda walidująca i wykonująca przelew
        static void ProcessTransfer(int senderId, int receiverId, decimal amount)
        {
            // Wyszukiwanie klientów na liście
            var sender = clients.FirstOrDefault(c => c.Id == senderId);
            var receiver = clients.FirstOrDefault(c => c.Id == receiverId);

            // Walidacja 1: Czy klienci istnieją?
            if (sender == null || receiver == null)
            {
                Console.WriteLine("\n[BŁĄD] Nie znaleziono nadawcy lub odbiorcy o podanym ID.");
                return;
            }

            // Walidacja 2: Czy nadawca ma wystarczające środki? (Zabezpieczenie)
            if (sender.Balance < amount)
            {
                Console.WriteLine($"\n[BŁĄD] Odrzucono! Brak wystarczających środków. {sender.Name} ma na koncie tylko {sender.Balance} PLN.");
                return;
            }

            // Realizacja przelewu
            sender.Balance -= amount;
            receiver.Balance += amount;
            Console.WriteLine($"\n[SUKCES] Przelano {amount} PLN od {sender.Name} do {receiver.Name}.");
        }

        // Metoda pomocnicza zatrzymująca ekran
        static void WaitForKey()
        {
            Console.WriteLine("Wciśnij Enter, aby kontynuować...");
            Console.ReadLine();
        }
    }
}