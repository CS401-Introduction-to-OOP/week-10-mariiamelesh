using System.Collections;
using System.Collections.Generic;

namespace Practice10 {
    public class Party<T> : IEnumerable<T> where T : Character {
        private List<T> _characters = new List<T>();
        public void Add(T c) => _characters.Add(c);
        
        public IEnumerator<T> GetEnumerator() {
            foreach (var c in _characters) yield return c;
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public IEnumerable<T> GetActiveCharacters() {
			var activeCharacters = _characters.Where(c => c.CurrentState != State.Dead).ToList();
            foreach (var c in activeCharacters) {
                yield return c;
            }
        }

        public IEnumerable<T> GetLowHPCharacters(double h) {
            foreach (var c in _characters) {
                if (c.HP <= h) yield return c;
            }
        }

        public void ShowCharacterNames() {
            foreach (var c in _characters) Console.WriteLine(c.Name);
        }
    }
}