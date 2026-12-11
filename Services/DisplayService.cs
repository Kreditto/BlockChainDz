using BlockChainDz.Models;

namespace BlockChainDz.Services
{
    public static class DisplayService
    {
        //Виводить інформацію про блок.
        public static void DisplayBlock(Block block, BlockChain blockChain)
        {
            Console.WriteLine($"Index: {block.Index}");
            Console.WriteLine($"Data:   {block.Data}");
            Console.WriteLine($"Timestamp: {block.Timestamp:dd.MM.yyyy HH:mm:ss.fff}");
            Console.WriteLine($"PreviousHash: {block.PreviousHash}");
            Console.WriteLine($"Hash:   {block.Hash}");
            Console.WriteLine($"Hash valid: {(blockChain.IsBlockHashValid(block) ? "yes" : "NO")}");
            Console.WriteLine(new string('-', 80));
        }

        //Виводить усі блоки блокчейна.
        public static void DisplayChain(BlockChain blockChain)
        {
            Console.WriteLine($"Blockchain ({blockChain.Chain.Count} blocks):");
            Console.WriteLine(new string('-', 80));
            foreach (var block in blockChain.Chain) { DisplayBlock(block, blockChain); }
        }

        public static void DisplayBlocks(List<Block> blocks, BlockChain blockChain)
        {
            foreach (var block in blocks) { DisplayBlock(block, blockChain); }
        }

        //Виводить результат перевірки блокчейна.
        public static void DisplayValidation(BlockChain blockChain)
        {
            var result = blockChain.IsValid();
            if (result.isValid)
            { Console.WriteLine("Blockchain is VALID."); }
            else
            {
                Console.WriteLine("Blockchain is DAMAGED!");
                Console.WriteLine($"First invalid block: #{result.firstInvalidIndex}");
                Console.WriteLine($"Reason: {result.reason}");
            }
        }
    }
}