namespace Practice10 {
	public class Party<T> : IEnumerable<T> where T : Character {
		private List<T> _characters = new List<T>();
		
		public IEnumerator<T> GetEnumerator() {
            foreach (var character in _characters) {
				yield return character;
        	}
        }

        IEnumerator IEnumerable.GetEnumerator() 
        {
            return GetEnumerator();
        }
		
		public IEnumerable<Character> GetActiveCharacters() {
			foreach (var character in _characters) {
				if (character.State == Active) {
					Console.WriteLine(character.GetInfo());
					yield return character;
				}
			}
		}
		
		public IEnumerable<Character> GetLowHPCharacters(double HP) {
			foreach (var character in _characters) {
				if (character.HP <= HP) {
					Console.WriteLine(character.GetInfo());
					yield return character;
				}
			}
		}
		
		public void ShowCharacterNames() {
			var names = _characters.Select(character => character.Name).ToList();
			foreach (var name in names) {
				Console.WriteLine(name);
			}
		}

	}
}