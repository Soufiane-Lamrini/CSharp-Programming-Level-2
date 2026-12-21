using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sauvegarder_un_objet_en_3_formats
{
    [Serializable]
    public class clsProduct
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
    internal class Program
    {


        static void Main(string[] args)
        {
            clsProduct product = 
                new clsProduct { Name = "Clavier", Price = 249.90, Quantity = 12 };


            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = new FileStream("Product.bin", FileMode.Create))
            {
                formatter.Serialize(stream, product);
            }


            // Deserialize the object back
            using (FileStream stream = new FileStream("Product.bin", FileMode.Open))
            {
                clsProduct deserializedProduct = (clsProduct)formatter.Deserialize(stream);
                Console.WriteLine($"Name: {deserializedProduct.Name}, " +
                    $"Price: {deserializedProduct.Price}, Quantity: {deserializedProduct.Quantity}");
            }

            XmlSerializer serializer = new XmlSerializer(typeof(clsProduct));
            using(TextWriter writer = new StreamWriter("product.xml"))
            {
                serializer.Serialize(writer, product);
            }

            // Deserialize the object back
            using (TextReader reader = new StreamReader("product.xml"))
            {
                clsProduct deserializedProduct = (clsProduct)serializer.Deserialize(reader);
                Console.WriteLine($"Name: {deserializedProduct.Name}, " +
                                   $"Price: {deserializedProduct.Price}, Quantity: {deserializedProduct.Quantity}");
            }

            DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(clsProduct));
            using (MemoryStream stream = new MemoryStream())
            {
                jsonSerializer.WriteObject(stream, product);
                string jsonString = System.Text.Encoding.UTF8.GetString(stream.ToArray());


                // Save the JSON string to a file (optional)
                File.WriteAllText("product.json", jsonString);
            }


            // Deserialize the object back
            using (FileStream stream = new FileStream("product.json", FileMode.Open))
            {
                clsProduct deserializedProduct = (clsProduct)jsonSerializer.ReadObject(stream);
                Console.WriteLine($"Name: {deserializedProduct.Name}, " +
                        $"Price: {deserializedProduct.Price}, Quantity: {deserializedProduct.Quantity}");
            }
        }
    }
}
