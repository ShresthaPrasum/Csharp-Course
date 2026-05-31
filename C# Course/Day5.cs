using System;
using System.Collections.Generic;
using System.Numerics;

public class Day5
{

    private enum Resources
    {
        Stone,
        Water,
        Money,
        Gold
    } 
    public void NestedLoop()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                for (int k = 0; k < 10; k++)
                {
                    for (int l = 0; l < 10; l++)
                    {
                        for (int q = 0; q < 10; q++)
                        {
                            for (int w = 0; w < 10; w++)
                            {
                                for (int e = 0; e < 10; e++)
                                {                              
                                    Console.WriteLine($"{j},{k},{l},{q},{w},{e}");                                  
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public void Dictionary()
    {
        Dictionary<Resources, string> resourcesAmount = new Dictionary<Resources, string>(){ 
            { Resources.Stone, "300Kg" },
            {Resources.Money, "$100000"},
            {Resources.Water, "5L"} 
        };

        resourcesAmount.Add(Resources.Gold, "10Kg");

        foreach (Resources resources in resourcesAmount.Keys)
        {
            Console.WriteLine($"{resources} : {resourcesAmount[resources]}");
        }

        Console.WriteLine(resourcesAmount[Resources.Stone]);
    }

    /* private void Awake() {

        [Serializable] public class ResourceTypeAmount {
            public ResourceType resourceType;
            public int amount;

        }

        [SerializeField] private List<ResourceTypeAmount> resourceTypeAmountList;

        resourceTypeAmountDictionary = new Dictionary<ResourceType, int>();

        foreach (ResourceTypeAmount resourceTypeAmount in resourceTypeAmountList) {
        resourceTypeAmountDictionary[resourceTypeAmount.resourceType] = resourceTypeAmount. amount;

        }

        Debug.Log("Dictionary:");
        foreach (ResourceType resourceType in resourceTypeAmountDictionary. Keys) {
        Debug. Log(resourceType + ": " + resourceTypeAmountDictionary[resourceType]);

        }
    */
 
    public void functionparams()
    {
        PrintName("Nigga","Nigga1","Nigga2");
    }

    private static void PrintName(params string[] name)
    {
        foreach (string Name in name)
        {
            Console.Write(Name+"\n"); // Or Name+Environment.NewLine;
        }
    }

    public void OptionalParameters()
    {
        void SpawnEnemy(string type, int hp = 100, bool isBoss = false)
        {
            Console.WriteLine($"Spawning {type} with {hp}hp. Boss: {isBoss}");
        }

        SpawnEnemy("Goblin");              // hp=100, isBoss=false (defaults used)
        SpawnEnemy("Orc", 200);           // hp=200, isBoss=false
        SpawnEnemy("Dragon", 500, true);  // hp=500, isBoss=true
    }

    public void Struct()
    {
        Player player = new Day5.Player { name = "Alex", health = 100, speed = 5, position = (0, 0, 0) };

        Console.Write(player.name);
    }

    public struct Player
    {
        public int health = 100;
        public int speed;
        public (int, int, int) position;
        public string name;

        public Player(string Name, int Speed, (int, int, int) Position)
        {
            name = Name;
            speed = Speed;
            position = Position ;
        }
      
    }
}

