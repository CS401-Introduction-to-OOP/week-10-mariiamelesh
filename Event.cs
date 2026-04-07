namespace Practice10 {
	public enum Type {
		Kill,
		Move,
		Break,
		Dance
	}

	public class Event {
		public int Turn {get; set; }
		public string Desc {get; set; }
		public Type type {get; set; }
		
	}
}