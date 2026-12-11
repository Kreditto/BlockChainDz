using BlockChainDz.Models;

namespace BlockChainDz.Services
{
    public class BlockChain
    {
        public List<Block> Chain { get; private set; }
        private readonly HashingService _hashingService;

        public BlockChain()
        {
            Chain = new List<Block>();
            _hashingService = new HashingService();
        }

        // ----------------------------------------  рівень 1

        public Block AddBlock(string data)
        {
            var block = new Block
            {
                Index = Chain.Count,
                Data = data,
                Timestamp = DateTime.Now,
                // У першого блоку попереднього немає, тому PreviousHash = "0"
                PreviousHash = Chain.Count == 0 ? "0" : Chain.Last().Hash
            };
            block.Hash = _hashingService.ComputeBlockHash(block);
            Chain.Add(block);
            return block;
        }

        // ----------------------------------------  рівень 2

        // Пошук блоку за його Index
        public Block FindByIndex(int index) { return Chain.FirstOrDefault(b => b.Index == index); }

        // Пошук подій за текстом у Data (без урахування регістру)
        public List<Block> FindByData(string text)
        {
            return Chain
                .Where(b => b.Data.Contains(text, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Чи правильний хеш у конкретного блоку 
        public bool IsBlockHashValid(Block block)
        { return block.Hash == _hashingService.ComputeBlockHash(block); }

        // ----------------------------------------  рівень 3

        // Повертає: чи валідний ланцюг, номер першого неправильного блоку (або -1) і причину
        public (bool isValid, int firstInvalidIndex, string reason) IsValid()
        {
            for (int i = 0; i < Chain.Count; i++)
            {
                var currentBlock = Chain[i];

                // Перевірка хешу поточного блоку
                if (currentBlock.Hash != _hashingService.ComputeBlockHash(currentBlock))
                {
                    return (false, currentBlock.Index, "Hash does not match block data (data was changed)");
                }

                // Перевірка зв'язку з попереднім блоком
                var expectedPreviousHash = i == 0 ? "0" : Chain[i - 1].Hash;
                if (currentBlock.PreviousHash != expectedPreviousHash)
                {
                    return (false, currentBlock.Index, "PreviousHash does not match hash of previous block");
                }
            }
            return (true, -1, null);
        }
    }
}