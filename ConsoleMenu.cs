using System;

namespace Practice10 {
    public class ConsoleMenu {
        private Party<Character> _party;
        private EventLog<Event> _events;

        public ConsoleMenu(Party<Character> party, EventLog<Event> events) {
            _party = party;
            _events = events;
        }

        public void Run() {
            while (true) {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Active heroes");
                Console.WriteLine("2. Low HP heroes");
                Console.WriteLine("3. Names only");
                Console.WriteLine("4. Events by type");
                Console.WriteLine("5. All events");
				Console.WriteLine("6. Sort events");
                Console.WriteLine("0. Exit");
                
                var input = Console.ReadLine();
                if (input == "0") break;

                if (input == "1") {
                    foreach (var c in _party.GetActiveCharacters()) 
                        Console.WriteLine(c.GetCharacterInfo());
                }
                else if (input == "2") {
                    Console.Write("Enter HP: ");
                    double.TryParse(Console.ReadLine(), out double h);
                    foreach (var c in _party.GetLowHPCharacters(h)) 
                        Console.WriteLine(c.GetCharacterInfo());
                }
                else if (input == "3") {
                    _party.ShowCharacterNames();
                }
                else if (input == "4") {
                    Console.WriteLine("0-Kill, 1-Pinch, 2-Dance");
                    int.TryParse(Console.ReadLine(), out int t);
                    foreach (var e in _events.GetEventByType((EventType)t))
                        Console.WriteLine($"{e.Turn}: {e.Desc}");
                }
                else if (input == "5") {
                    foreach (var e in _events)
                        Console.WriteLine($"{e.Turn}: {e.Desc} ({e.Type})");
                }
				else if (input == "6") {
                    Console.WriteLine("\n--- Latest Events First ---");
					_events.ShowSortedEvents();
				}
			}
		}
	}
}