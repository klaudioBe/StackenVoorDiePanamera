namespace ConsoleApp1;

public class AnimalShelter
{
    public static void Main()
    {
        List<Animal> animals = new List<Animal>();
        Animal aDoggy = new Animal("Jemairo", 69, "husky");
        Animal aFish = new Animal("Vissie", 2, "haai");
        Animal aCat = new Animal("Pspspsps", 3, "cat");
        Animal aSalamander = new Animal("Slitherie", 4, "salamander");
        Animal aVogel = new Animal("Rico", 5, "vogel");
        animals.Add(aDoggy);
        animals.Add(aFish);
        animals.Add(aCat);
        animals.Add(aSalamander);
        animals.Add(aVogel);
        foreach (var animal in animals)
        {
            if (animal.GetAge() > 3)
            {
                animal.PrintInfo();
            }
            else ;
        }

        Queue<Adoptant> adoptantWaitingList = new Queue<Adoptant>(); 
        Adoptant brent =  new Adoptant("Brent","Brent.vercruyssen@gmail.com",0475665733);
        Adoptant kobe = new Adoptant("Kobe", "Kobe.somseenhond@nogiets", 0434343433);
        Adoptant liam = new Adoptant("Liam", "Liam.jaja@gmail.com", 034934394);
        Adoptant carsten = new Adoptant("Carsten", "carsten.kastoe@gmail.com", 0475456);
        adoptantWaitingList.Enqueue(brent);
        adoptantWaitingList.Enqueue(kobe);
        adoptantWaitingList.Enqueue(liam);
        adoptantWaitingList.Enqueue(carsten);
        Adoptant nummer1 = adoptantWaitingList.Dequeue();
        
        Stack<string> lostAndFoundItems = new Stack<string>();
        lostAndFoundItems.Push("jas");
        lostAndFoundItems.Push("oma");
        lostAndFoundItems.Push("sleutel");
        foreach (String l in  lostAndFoundItems)
        {
            Console.WriteLine(l);
        }
    }
}