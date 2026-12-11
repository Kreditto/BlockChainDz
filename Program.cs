using BlockChainDz.Services;

var blockChain = new BlockChain();

// ----------------------------------------  рівень 1
// Створюємо 5 блоків з різними подіями 
blockChain.AddBlock("User Ivan registered");
blockChain.AddBlock("Ivan bought a laptop for 25000 UAH");
blockChain.AddBlock("User Olena registered");
blockChain.AddBlock("Ivan transferred 200 UAH to Olena");
blockChain.AddBlock("Olena bought a book for 350 UAH");

DisplayService.DisplayChain(blockChain);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Select an option:");
    Console.WriteLine("1. Display Chain");
    Console.WriteLine("2. Find Block by Index");
    Console.WriteLine("3. Find Events by Text");
    Console.WriteLine("4. Validate Chain (IsValid)");
    Console.WriteLine("5. Tamper Data in 2nd Block and Validate");
    Console.WriteLine("6. Exit");
    var enter = Console.ReadLine();
    Console.WriteLine();

    switch (enter)
    {
        case "1":
            DisplayService.DisplayChain(blockChain);
            break;
        // ----------------------------------------  рівень 2
        case "2":
            Console.Write("Enter block Index: ");
            if (!int.TryParse(Console.ReadLine(), out var index))
            {
                Console.WriteLine("Index must be a number.");
                break;
            }
            var block = blockChain.FindByIndex(index);
            if (block == null)
            { Console.WriteLine($"Block #{index} not found. Available indexes: 0-{blockChain.Chain.Count - 1}."); }
            else
            { DisplayService.DisplayBlock(block, blockChain); }
            break;

        case "3":
            Console.Write("Enter text to search: ");
            var text = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Search text cannot be empty.");
                break;
            }
            var found = blockChain.FindByData(text);
            Console.WriteLine($"Found {found.Count} block(s) with \"{text}\":");
            Console.WriteLine(new string('-', 80));
            DisplayService.DisplayBlocks(found, blockChain);
            break;

        // ----------------------------------------  рівень 3
        case "4":
            DisplayService.DisplayValidation(blockChain);
            break;

        case "5":
            var secondBlock = blockChain.Chain[1]; // другий блок має Index 1 (нумерація з 0)
            Console.WriteLine("Validation BEFORE tampering:");
            DisplayService.DisplayValidation(blockChain);
            Console.WriteLine();

            Console.WriteLine($"Changing Data in block #{secondBlock.Index}:");
            Console.WriteLine($"  Old: {secondBlock.Data}");
            secondBlock.Data = "Ivan bought a laptop for 1 UAH";
            Console.WriteLine($"  New: {secondBlock.Data}");
            Console.WriteLine();

            Console.WriteLine("Validation AFTER tampering:");
            DisplayService.DisplayValidation(blockChain);
            break;

        case "6":
            return;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}