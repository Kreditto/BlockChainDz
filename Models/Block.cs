namespace BlockChainDz.Models
{
    public class Block
    {
        //Номер блоку в ланцюжку
        public int Index { get; set; }
        //Подія, яка зберігається в блоці
        public string Data { get; set; }
        //Час створення блоку
        public DateTime Timestamp { get; set; }
        //Хеш попереднього блоку
        public string PreviousHash { get; set; }
        //Хеш цього блоку
        public string Hash { get; set; }
    }
}