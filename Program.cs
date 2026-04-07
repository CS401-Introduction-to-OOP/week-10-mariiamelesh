namespace Practice10 {
    public class Program {
        static void Main(string[] args) {
            var myParty = new Party<Character>();
            var c1 = new Character("Geralt", "Witcher");
            var c2 = new Character("Jaskier", "Bard");
            
            myParty.Add(c1);
            myParty.Add(c2);

            var myLog = new EventLog<Event>();

            var e1 = new Event(1, "Geralt got pinched in the swamp", EventType.Pinch, c1);
            e1.Apply();
            myLog.Add(e1);

            var e2 = new Event(2, "Jaskier found some gold by dancing", EventType.Dance, c2);
            e2.Apply();
            myLog.Add(e2);

            var menu = new ConsoleMenu(myParty, myLog);
            menu.Run();
        }
    }
}