namespace Practice10 {
	public enum State {
		Alive,
		Dead,
		Damaged
	}
	public class Character {
		public string Name {get; private set; }
		public string Class {get; private set; }
		public int Level {get; set; }
		public double HP {get; set; }
		public double Gold {get; set; }
		public State state {get; set; }

		public Character(string name, string characterClass) {
			Name = name;
			Class = characterClass;
			state = Alive;
			HP = 100;
			Gold = 10;
			Level = 1;
		}

	public string GetCharacterInfo() => $"Character {Name} (HP: {HP}, Class: {Class}, LVL: {Level}, Gold: {Gold}, State: {state})";

	}
}
