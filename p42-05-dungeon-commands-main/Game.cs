
// Игра целиком: карта, игрок, монстры, предметы на полу, торговец.
// Главный метод — Execute: выполняет одну команду игрока.

public class Game
{
    public GameMap Map { get; }
    public Player Player { get; }
    public Monster[] Monsters { get; }
    public FloorItem[] Loot { get; }
    public Shop Shop { get; }
    public int Turn { get; private set; }
    public bool IsWon { get; private set; }

    public bool IsOver => IsWon || !Player.IsAlive;

    public Game()
    {
        Map = new GameMap(Levels.MapRows);
        Player = new Player(Levels.StartX, Levels.StartY);
        Monsters = Levels.CreateMonsters();
        Loot = Levels.CreateLoot();
        Shop = new Shop(Levels.CreateGoods());
    }

    // Выполнение команды игрока.
    public string Execute(string line)
    {
        if (IsOver)
            return "Игра окончена.";

        string word = Commands.Word(line);
        int number = Commands.Number(line);
        string message;

        switch (word)
        {
            case "w": message = Actions.Move(this, 0, -1); break;
            case "s": message = Actions.Move(this, 0, 1); break;
            case "a": message = Actions.Move(this, -1, 0); break;
            case "d": message = Actions.Move(this, 1, 0); break;

            case "use": message = Actions.UseItem(this, number); break;
            case "buy": message = Actions.Buy(this, number); break;
            case "rest": message = Rest(); break;
            case "sell": message = Actions.Sell(this, number); break;

            case "monsters": return MonstersText();

            case "i": return Renderer.BagText(Player);
            case "shop": return Renderer.ShopText(Shop);
            case "help": return Commands.Help;

            default:
                return "Неизвестная команда. Введите help.";
        }

        Turn++;

        if (!IsWon)
        {
            string attacks = MonstersTurn();

            if (attacks != "")
                message += " " + attacks;
        }

        if (!Player.IsAlive)
            message += " Вы погибли.";

        return message;
    }

    // Отдых: восстановление 2 HP.
    private string Rest()
    {
        Player.Heal(2);

        return "Вы отдохнули. Здоровье: " +
               Player.Health + ".";
    }

    // Список живых монстров.
    private string MonstersText()
    {
        string text = "Монстры: ";
        bool found = false;

        for (int i = 0; i < Monsters.Length; i++)
        {
            Monster monster = Monsters[i];

            if (!monster.IsAlive)
                continue;

            if (found)
                text += "; ";

            text += monster.Name + " (" +
                    monster.X + ", " + monster.Y + ") " +
                    monster.Health + " HP";

            found = true;
        }

        if (!found)
            return "Монстров не осталось.";

        return text + ".";
    }

    // Ход монстров.
    private string MonstersTurn()
    {
        string message = "";

        for (int i = 0; i < Monsters.Length; i++)
        {
            Monster monster = Monsters[i];

            if (!monster.IsAlive)
                continue;

            if (!IsNextToPlayer(monster))
                continue;

            if (message != "")
                message += " ";

            message += Combat.MonsterAttacks(monster, Player);
        }

        return message;
    }

    // Проверка соседства монстра с игроком.
    private bool IsNextToPlayer(Monster monster)
    {
        int dx = Math.Abs(monster.X - Player.X);
        int dy = Math.Abs(monster.Y - Player.Y);

        return dx + dy == 1;
    }

    // Поиск живого монстра.
    public Monster FindMonsterAt(int x, int y)
    {
        for (int i = 0; i < Monsters.Length; i++)
        {
            Monster monster = Monsters[i];

            if (monster.IsAlive &&
                monster.X == x &&
                monster.Y == y)
                return monster;
        }

        return null;
    }

    // Поиск предмета на полу.
    public FloorItem FindLootAt(int x, int y)
    {
        for (int i = 0; i < Loot.Length; i++)
        {
            FloorItem loot = Loot[i];

            if (!loot.IsTaken &&
                loot.X == x &&
                loot.Y == y)
                return loot;
        }

        return null;
    }

    // Победа игрока.
    public void Win()
    {
        IsWon = true;
    }
}
