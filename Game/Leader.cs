namespace Game
{
    public class Leader
    {
        public string Name { get; private set; }

        public Leader(string name)
        {
            Name = name;
        }

        public static string DefineLeader(Game game)
        {
            int index = Randomizer.Next(game.Players.Count);
            Player player = game.Players[index];
            game.Players.RemoveAt(index);
            game.Leader = new Leader(player.Name);
            return game.Leader.Name;
        }
    }
}
