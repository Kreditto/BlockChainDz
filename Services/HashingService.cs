using BlockChainDz.Models;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace BlockChainDz.Services
{
    public class HashingService
    {
        public string ComputeBlockHash(Block block)
        {
            // Формуємо рядок з усіх даних блоку (крім самого Hash)
            // Час переводимо у фіксований формат, щоб хеш не залежав від налаштувань мови в системі
            var timestamp = block.Timestamp.ToString("O", CultureInfo.InvariantCulture);
            var blockData = $"{block.Index}{timestamp}{block.Data}{block.PreviousHash}";
            return ComputeHash(blockData);
        }

        private string ComputeHash(string data)
        {
            // Використовуємо SHA256 для обчислення хешу
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(data);
                var hashBytes = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}