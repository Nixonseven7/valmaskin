List<string> votes = [];

while (true)
{

    Console.WriteLine("vilket parti vill du rösta på?");
    Console.WriteLine("1. kalle anka-partiet");
    Console.WriteLine("2. försten först");
    Console.WriteLine("3. heliga-partiet");
    Console.WriteLine("4. demon-partiet");
    Console.WriteLine("5. diktaturiska demokraterna");
    Console.WriteLine("6. blankt");


    string choice = Console.ReadLine();

    if (choice == "q")
    {
        break;
    }
    votes.Add(choice);

    Console.Clear();
}

// dum kod -->
// int kalleanka = 0;
// for (int i = 0; i < votes.count; i++)
// {
//     string vote = votes[i];
//     if (vote == "1")
//     {
//         kalleanka++;
//     }

// }

// Console.Writeline("kalle ankapartiet:" + kalleanka);

int kalleanka = 0;
int förstenförst = 0;
int heligapartiet = 0;
int demonpartiet = 0;
int diktaturiskademokraterna = 0;
int blankt = 0;

for (int i = 0; i < votes.Count; i++)
{
    string vote = votes[i];
    if (vote == "1")
    {
        kalleanka++;
    }

    else if (vote == "2")
    {
        förstenförst++;
    }
    else if (vote == "3")
    {
        heligapartiet++;
    }
    else if (vote == "4")
    {
        demonpartiet++;
    }
    else if (vote == "5")
    {
        diktaturiskademokraterna++;
    }
    else if (vote == "6")
    {
        blankt++;
    }

}

Console.WriteLine("kalle ankapartiet:" + kalleanka);
Console.WriteLine("försten först:" + förstenförst);
Console.WriteLine("heliga-partiet:" + heligapartiet);
Console.WriteLine("demonpartiet:" + demonpartiet);
Console.WriteLine("diktaturiska demokraterna:" + diktaturiskademokraterna);
Console.WriteLine("blankt:" + blankt);


Console.ReadLine();
