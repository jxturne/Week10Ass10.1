namespace Week10Ass10._1
{
    internal class Program
    {
        //serialize and deserialize the book class with multiple objects using XML,JSON, and Binary formatters
        static void Main(string[] args)
        {
            string jsonpath = @"C:\Users\justi\MSSA Visual Studio Proj\repos\Week10Ass10.1\book.json";
            string xmlpath = @"C:\Users\justi\MSSA Visual Studio Proj\repos\Week10Ass10.1\book.xml";
            string binarypath = @"C:\Users\justi\MSSA Visual Studio Proj\repos\Week10Ass10.1\book.binary";

            book book1 = new book { Title = "Book 1", Author = "Author 1", PageCount = 100 };
            book book2 = new book { Title = "Book 2", Author = "Author 2", PageCount = 200 };
            book book3 = new book { Title = "Book 3", Author = "Author 3", PageCount = 300 };

            // Create a list of books
            List<book> books = new List<book> { book1, book2, book3 };

            //JSON Serialization - Multiple Objects
            string json = System.Text.Json.JsonSerializer.Serialize(books);
            System.IO.File.WriteAllText(jsonpath, json);
            Console.WriteLine("JSON: " + json);
            
            //JSON Deserialization
            string jsonFromFile = System.IO.File.ReadAllText(jsonpath);
            List<book> deserializedBooks = System.Text.Json.JsonSerializer.Deserialize<List<book>>(jsonFromFile);
            foreach (var book in deserializedBooks)
            {
                Console.WriteLine($"JSON: Title: {book.Title}, Author: {book.Author}, PageCount: {book.PageCount}");
            }

            // XML Serialization - Multiple Objects
            var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(List<book>));
            using (var fileStream = System.IO.File.Create(xmlpath))
            {
                xmlSerializer.Serialize(fileStream, books);
            }
            Console.WriteLine("XML saved to file");
            
            //XML Deserialization
            using (var fileStream = System.IO.File.OpenRead(xmlpath))
            {
                var deserializedBooksXml = (List<book>)xmlSerializer.Deserialize(fileStream);
                foreach (var book in deserializedBooksXml)
                {
                    Console.WriteLine($"XML: Title: {book.Title}, Author: {book.Author}, PageCount: {book.PageCount}");
                }
            }

            // Binary Serialization - Multiple Objects
            using (var fileStream = System.IO.File.Create(binarypath))
            {
                var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                binaryFormatter.Serialize(fileStream, books);
            }
            Console.WriteLine("Binary saved to file");
            
            //Binary Deserialization
            using (var fileStream = System.IO.File.OpenRead(binarypath))
            {
                var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                var deserializedBooksBinary = (List<book>)binaryFormatter.Deserialize(fileStream);
                foreach (var book in deserializedBooksBinary)
                {
                    Console.WriteLine($"Binary: Title: {book.Title}, Author: {book.Author}, PageCount: {book.PageCount}");
                }
            }
        }
    }
}
