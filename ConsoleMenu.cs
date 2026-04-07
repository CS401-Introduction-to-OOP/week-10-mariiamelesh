namespace Practice10 {
	public class ConsoleMenu {
		private Party<Character> _party;
		private EventLog<Event> _events;

		public ConsoleMenu(Party<Character> party, EventLog<Event> events)
		{
			_party = party;
			_events = events;
		}

		public void Run() {
			
			while (true)
			{
				Console.WriteLine("\n--- Menu ---");
				Console.WriteLine("1. Show active characters");
				Console.WriteLine("2. Show characters by HP");
				Console.WriteLine("3. Show names");
				Console.WriteLine("4. Sort inventory by rarity");
				Console.WriteLine("5. Show hero info");
				Console.WriteLine("0. Exit");
				Console.Write("\nChoose action: ");

				var choice = Console.ReadLine();

				switch (choice)
				{
					case "1":
						ShowActiveCharacters();
						break;
					case "2":
						ShowCharactersByHP();
						break;
					case "3":
						ShowNames();
						break;
					case "4":
						Sort();
						break;
					case "5":
						ShowInfo();
						break;
					case "0":
						return;
					default:
						Console.WriteLine("No such option. Try again");
						break;
				}
				
			}
		}
		
		private void ShowActiveCharacters() {
			_party.GetActiveCharacters();
		}
		private void ShowCharactersByHP() {
			Console.WriteLine("Enter HP: ");
			double HP = double.Parse(Console.ReadLine());
			_party.GetLowHPCharacters(HP);
		}
		private void ShowNames() {
			_party.ShowCharacterNames();
		}
		private void Sort() {
			_hero.Inventory.SortByRarity();
		} 
		private void ShowInfo() {
			Console.WriteLine(_hero.GetHeroInfo());
		}
	}
}