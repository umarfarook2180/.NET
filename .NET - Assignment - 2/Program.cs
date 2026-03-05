using System;
using System.IO;
using System.Text.Json;
using Newtonsoft.Json;              // Newtonsoft.Json
using Assignment2_Mastery;

var book = new Book {
    Title = "Clean Code",
    Author = "Robert C. Martin",
    PublishedYear = 2008,
    Isbn = "978-0132350884"
};

Directory.CreateDirectory("outputs");

// 1) Newtonsoft.Json (defaults)
string newtonsoftJson = JsonConvert.SerializeObject(book, Formatting.Indented);

// 2) System.Text.Json (defaults: property names unchanged)
string sysTextDefault = System.Text.Json.JsonSerializer.Serialize(
    book, new JsonSerializerOptions { WriteIndented = true }
);

// 3) System.Text.Json with camelCase to show a difference
var camelOptions = new JsonSerializerOptions {
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};
string sysTextCamel = System.Text.Json.JsonSerializer.Serialize(book, camelOptions);

// Write all files
File.WriteAllText("outputs/newtonsoft.json", newtonsoftJson);
File.WriteAllText("outputs/systemtextjson_default.json", sysTextDefault);
File.WriteAllText("outputs/systemtextjson_camelcase.json", sysTextCamel);