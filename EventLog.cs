using System.Collections;
using System.Collections.Generic;

namespace Practice10 {
	public class EventLog<T> : IEnumerable<T> where T : Event {
		private List<T> _events = new List<T>();
		public void Add(T e) => _events.Add(e);

		public IEnumerator<T> GetEnumerator() {
			foreach (var e in _events) yield return e;
		}
		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

		public IEnumerable<T> GetEventByType(EventType t) {
			foreach (var e in _events) {
				if (e.Type == t) yield return e;
			}
		}
		public void ShowSortedEvents() {
			var sorted = _events.OrderByDescending(e => e.Turn);
			
			foreach (var e in sorted) {
				Console.WriteLine($"Turn {e.Turn}: {e.Desc}");
			}
		}
	}
}