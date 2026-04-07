namespace Practice10 {
	public class EventLog<T> : IEnumerable<T> where T : Event {
		private List<T> _events = new List<T>();
		public IEnumerator<T> GetEnumerator() {
            foreach (var character in _characters) {
				yield return character;
        	}
        }

        IEnumerator IEnumerable.GetEnumerator() 
        {
            return GetEnumerator();
        }
		
		public IEnumerable<Event> GetEventByType(Type type) {
			var events = new List<Event>();
			foreach (var e in _events) {
				if (e.Type == type) {
					yield return e;
				}
			}
		}
	}
}