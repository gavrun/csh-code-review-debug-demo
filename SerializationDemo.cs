using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// SerializationDemo – Demonstrates JSON, XML, and binary serialization with common bugs
    /// 
    /// Topics: JSON via System.Text.Json; XML via XmlSerializer; binary serialization via BinaryFormatter; matching type names and types; [Serializable] attribute; parameterless ctor requirement
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Set breakpoints on the serialization and deserialization lines to catch exceptions
    /// - Inspect exception messages and inner exceptions for hints (e.g., missing ctor or attribute)
    /// - Hover variables or use Watch/Immediate window to inspect JSON strings or object states
    /// - Compare legacy vs modern methods side‑by‑side
    /// </summary>

    internal class SerializationDemo
    {
        public static void Run()
        {
            JsonSerialization();
            XmlSerialization();
            BinarySerializationLegacy();
            BinarySerializationMessagePack();
        }

        private static void JsonSerialization()
        {
            var person = new PersonJson { Name = "Alice", Age = 30 };

            try
            {
                string json = System.Text.Json.JsonSerializer.Serialize(person);
                Console.WriteLine(json);

                // BUG: PersonJson.Age declared as string, but JSON has a number field
                // TODO: change PersonJson.Age to int or use numeric literal in JSON
                // HINT: error 'Cannot convert' points to Age mismatch
                string faultyJson = @"{ ""Name"": ""Alice"", ""Age"": 30 }";
                var wrong = System.Text.Json.JsonSerializer.Deserialize<PersonJson>(faultyJson);
                Console.WriteLine(wrong.Name + ": " + wrong.Age);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Console.WriteLine("JSON error: " + ex.Message);
                // FIX: modify PersonJson.Age to int, or ensure JSON matches the declared string type
            }
        }

        private static void XmlSerialization()
        {
            var person = new PersonXml("Bob", 25);

            try
            {
                var xs = new System.Xml.Serialization.XmlSerializer(typeof(PersonXml));
                using var fs = System.IO.File.Create("person.xml");
                xs.Serialize(fs, person);
                Console.WriteLine("Wrote person.xml");

                fs.Position = 0;
                // BUG: PersonXml lacks a public parameterless constructor
                // TODO: add public PersonXml() before parameterized one
                var deserialized = (PersonXml)xs.Deserialize(fs);
                Console.WriteLine(deserialized.Name + ": " + deserialized.Age);
            }
            catch (System.InvalidOperationException ex)
            {
                Console.WriteLine("XML error: " + ex.GetBaseException().Message);
                // HINT: inner exception message often mentions missing default constructor
                // FIX: implement a public parameterless constructor in PersonXml
            }
        }

        private static void BinarySerializationLegacy()
        {
            var person = new PersonBin("Charlie", 40);

            try
            {
                using var ms = new System.IO.MemoryStream();
                var bf = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                // BUG: PersonBin is not marked [Serializable], so serialization fails
                bf.Serialize(ms, person);
            }
            catch (System.Runtime.Serialization.SerializationException ex)
            {
                Console.WriteLine("Binary error: " + ex.Message);
                // HINT: SYSLIB0011 warning means BinaryFormatter is obsolete :contentReference[oaicite:1]{index=1}
                // TODO: consider migrating away
                // FIX: add [Serializable] or better yet, use a modern serializer
            }
        }

        private static void BinarySerializationMessagePack()
        {
            var person = new PersonMsg("Dana", 28);

            try
            {
                // BUG: Missing MessagePack attribute on PersonMsg class
                byte[] bytes = MessagePack.MessagePackSerializer.Serialize(person);
                var copy = MessagePack.MessagePackSerializer.Deserialize<PersonMsg>(bytes);
                Console.WriteLine($"{copy.Name}, {copy.Age}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("MessagePack error: " + ex.Message);
                // HINT: MessagePack requires [MessagePackObject] or resolver config
                // TODO: annotate PersonMsg with [MessagePackObject] and members with [Key(n)]
                // FIX: add attributes or configure ContractlessStandardResolver :contentReference[oaicite:2]{index=2}
            }
        }

        private class PersonJson
        {
            public string Name { get; set; }
            public string Age { get; set; } // BUG: wrong type should be int to match actual JSON structure
        }

        private class PersonXml
        {
            // BUG: missing public parameterless constructor needed by XmlSerializer
            public PersonXml(string name, int age)
            {
                Name = name;
                Age = age;
            }

            public string Name { get; set; }
            public int Age { get; set; }
        }

        private class PersonBin
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public PersonBin(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }

        // BUG: PersonMsg missing annotations for MessagePack
        private class PersonMsg
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public PersonMsg(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }
    }
}
