using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace FileSystem;

class Program
{
    static void Main(string[] args)
    {
        // // DriveInfo[] drives = DriveInfo.GetDrives();
        // //
        // // foreach (DriveInfo drive in drives)
        // // {
        // //     Console.WriteLine($"Название: {drive.Name}");
        // //     Console.WriteLine($"Тип: {drive.DriveType}");
        // //     if (drive.IsReady)
        // //     {
        // //         Console.WriteLine($"Объем диска: {drive.TotalSize}");
        // //         Console.WriteLine($"Свободное пространство: {drive.TotalFreeSpace}");
        // //         Console.WriteLine($"Метка диска: {drive.VolumeLabel}");
        // //     }
        // //     Console.WriteLine();
        // // }
        //
        // //Directory DirectoryInfo
        //
        // // string dirName = "C:\\";
        // // // если папка существует
        // // if (Directory.Exists(dirName))
        // // {
        // //     Console.WriteLine("Подкаталоги:");
        // //     string[] dirs = Directory.GetDirectories(dirName);
        // //     foreach (string s in dirs)
        // //     {
        // //         Console.WriteLine(s);
        // //     }
        // //     Console.WriteLine();
        // //     Console.WriteLine("Файлы:");
        // //     string[] files = Directory.GetFiles(dirName);
        // //     foreach (string s in files)
        // //     {
        // //         Console.WriteLine(s);
        // //     }
        // // }
        //
        // // string path = @"C:\SomeDir";
        // // string subpath = @"program\avalon";
        // //
        // // var dirInfo = new DirectoryInfo(path);
        // //
        // // if (!dirInfo.Exists)
        // // {
        // //     dirInfo.Create();
        // // }
        // // dirInfo.CreateSubdirectory(subpath);
        //
        // // string dirName = "C:\\Program Files";
        // //
        // // DirectoryInfo dirInfo = new DirectoryInfo(dirName);
        // //
        // // Console.WriteLine($"Название каталога: {dirInfo.Name}");
        // // Console.WriteLine($"Полное название каталога: {dirInfo.FullName}");
        // // Console.WriteLine($"Время создания каталога: {dirInfo.CreationTime}");
        // // Console.WriteLine($"Корневой каталог: {dirInfo.Root}");
        //
        // // string oldPath = @"C:\SomeDir";
        // // string newPath = @"C:\SomeFolder";
        // //
        // // var dirInfo = new DirectoryInfo(oldPath);
        // //
        // // if (dirInfo.Exists && !Directory.Exists(newPath))
        // // {
        // //     dirInfo.MoveTo(newPath);
        // //     // или так
        // //     // Directory.Move(oldPath, newPath);
        // // }
        //
        //
        // //File FileInfo
        // var path = @"C:\.editorconfig";
        // FileInfo fileInfo = new FileInfo(path);
        // if (fileInfo.Exists)
        // {
        //     Console.WriteLine($"Имя файла: {fileInfo.Name}");
        //     Console.WriteLine($"Время создания: {fileInfo.CreationTime}");
        //     Console.WriteLine($"Размер: {fileInfo.Length}");
        //     
        //     fileInfo.Delete();
        //     
        //     // альтернатива с помощью класса File
        //     // File.Delete(path);
        // }
        //
        // string oldpath =  @"C:\OldDir\content.txt";
        // string newPath = @"C:\NewDir\index.txt";
        // FileInfo fileInf = new FileInfo(oldpath);
        // if (fileInf.Exists)
        // {
        //     fileInf.MoveTo(newPath);       
        //     // альтернатива с помощью класса File
        //     // File.Move(path, newPath);
        //     
        //     fileInf.CopyTo(newPath, true);      
        //     // альтернатива с помощью класса File
        //     // File.Copy(path, newPath, true);
        // }
        //  File.Move(newPath, oldpath);
        //

        //string fileName = "Test.txt";
        //
        // using (var fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Write))
        // {
        //     // получаем данные для записи в файл
        //     Console.WriteLine("Enter the data to write to the file:");
        //     string writeText = "writed text";
        //     // преобразуем строку в массив байт
        //     byte[] writeBytes = Encoding.Default.GetBytes(writeText);
        //     // записываем данные в файл
        //     fs.Write(writeBytes, 0, writeBytes.Length);
        //     Console.WriteLine("Information recorded!");
        // }
        //
        // FileStream filestream = null;
        // try
        // {
        //      filestream = new FileStream(fileName,
        //         FileMode.Open, FileAccess.Read,
        //         FileShare.Read);
        //
        //     byte[] readBytes = new byte[(int)filestream.Length];
        //     // считываем данные из файла
        //     filestream?.Read(readBytes, 0, readBytes.Length);
        //     // преобразуем байты в строку
        //     Console.WriteLine(Encoding.Default.GetString(readBytes));
        // }
        // catch (IOException e)
        // {
        //     Console.WriteLine(e.Message);
        // }
        // finally
        // {
        //     filestream?.Close();
        // }

        // string fileName = "Test.txt";
        //
        // using (FileStream fs = new FileStream(fileName,
        //            FileMode.Append))
        // {
        //     using (StreamWriter sw = new StreamWriter(fs,
        //                Encoding.Unicode))
        //     {
        //         Console.WriteLine("Enter the data to write to the file:");
        //         // записываем данные в файл
        //         sw.WriteLine("Console.ReadLine();");
        //         sw.Write("Writed text");
        //         sw.WriteLine("Writelined Text");
        //         sw.WriteLine("Writelined Text");
        //
        //         Console.WriteLine("\nData recorded!");
        //     }
        // }
        //
        // using (FileStream fs = new FileStream(fileName,
        //            FileMode.Open))
        // {
        //     using (StreamReader sr =
        //            new StreamReader(fs,
        //                Encoding.Unicode))
        //     {
        //         // выводим результат на консоль
        //         Console.WriteLine($"Data read from the file:\n");
        //         Console.WriteLine(sr.ReadToEnd()); // получаем
        //         // все данные из файла
        //     }
        // }
        //

        //string filePath = "test.dat";

        // using (FileStream fileStream = new FileStream(filePath,
        //            FileMode.OpenOrCreate))
        // {
        //     using (BinaryWriter  bw =
        //            new BinaryWriter(fileStream,
        //                Encoding.Unicode))
        //     {
        //        
        //         string writeText = " writed Text";
        //         double pi = 3.1415926;
        //         int number = 1256;
        //         // запись данных в файл
        //         
        //         bw.Write(writeText);
        //         bw.Write(pi);
        //         bw.Write(number);
        //         
        //         Console.WriteLine("\nData recorded!");
        //     }
        // }


        // using (FileStream fs = new FileStream(filePath,
        //            FileMode.Open))
        // {
        //     using (BinaryReader br =
        //            new BinaryReader(fs,
        //                Encoding.Unicode))
        //     { 
        //         // получаем данные из файла
        //         Console.WriteLine($"Data read from the file:\n");
        //         Console.WriteLine(br.ReadString());
        //         Console.WriteLine(br.ReadDouble());
        //         Console.WriteLine(br.ReadInt32());
        //         
        //     }
        // }

        // var allText = File.ReadAllText("Test.txt");
        //
        // Console.WriteLine(allText);
        //
        // allText += "\n NEW";

        // File.WriteAllText(filePath, allText);


        var persons = new List<Person>
        {
            new("Olga", 17, 125.54),
            new("Mike", 25, 500.12),
            new("Jack", 25, 500.12),
            new("Олег", 25, 500.12),
        };

        // SavePersons(persons);
        //
        // var personsLoaded =  LoadPersons();
        // foreach (Person person in personsLoaded)
        //     Console.WriteLine(person);
        
        // SavePersonsToBinary(persons);
        // var peresonsBin = LoadPersonsFromBinary();
        
        SavePersonsToJson(persons);
        var peresonsJson = LoadPersonsFromJson() ?? new List<Person>();
        foreach (Person person in peresonsJson)
            Console.WriteLine(person);
    }

    [Serializable]
    public class Person
    {
        public string FirstName { get; set; }

        public int Age { get; set; }
        public double Salary { get; set; }

        [NonSerialized] const string Planet = "Earth";

        public Person(string FirstName, int Age, double Salary)
        {
            this.FirstName = FirstName;
            this.Age = Age;
            this.Salary = Salary;
        }

        public override string ToString()
        {
            return $"{this.FirstName} {this.Age} {this.Salary}";
        }
    }

    public static void SavePersons(List<Person> persons)
    {
        string personsPath = "personsBin.bin";
        using (FileStream fileStream =
               new FileStream(personsPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
        {
            using (BinaryWriter streamWriter = new BinaryWriter(fileStream))
            {
                streamWriter.Write(persons.Count);
                foreach (Person person in persons)
                {
                    streamWriter.Write(person.FirstName);
                    streamWriter.Write(person.Age);
                    streamWriter.Write(person.Salary);
                }
            }
        }
    }

    public static void SavePersonsToJson(List<Person> persons)
    {
        string personsPath = "persons.json";
        string json = JsonSerializer.Serialize(persons,new JsonSerializerOptions()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        });
        File.WriteAllText(personsPath, json);
    }
    public static void SavePersonsToBinary(List<Person> persons)
    {
        string personsPath = "persons.bin";
#pragma warning disable SYSLIB0011


        BinaryFormatter binFormat = new BinaryFormatter();

        try
        {
            using (Stream fStream =
                   File.Create("persons.bin"))
            {
                binFormat.Serialize(fStream, persons);
            }

            Console.WriteLine("BinarySerialize OK!\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }


#pragma warning restore SYSLIB0011
    }

    public static List<Person> LoadPersons()
    {
        string personsPath = "persons.bin";
        using (FileStream fileStream = new FileStream(personsPath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            List<Person> result = new List<Person>();
            using (BinaryReader streamReader = new BinaryReader(fileStream))
            {
                var contPersons = streamReader.ReadInt32();
                for (int i = 0; i < contPersons; i++)
                {
                    var name = streamReader.ReadString();
                    var age = streamReader.ReadInt32();
                    var salary = streamReader.ReadDouble();
                    result.Add(new(name, age, salary));
                }

                ;
                return result;
            }
        }
    }

    public static List<Person> LoadPersonsFromBinary()
    {
        string personsPath = "personsBin.bin";

#pragma warning disable SYSLIB0011
        BinaryFormatter binFormat = new BinaryFormatter();
        var result = new List<Person>();
        try
        {
            using (Stream fStream =
                   File.OpenRead("test.bin"))
            {
                result = (List<Person>)binFormat.Deserialize(fStream);
            }
            
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        return result;


#pragma warning restore SYSLIB0011
    }

    public static List<Person>? LoadPersonsFromJson()
    {
        string personsPath = "persons.json";
        return JsonSerializer.Deserialize<List<Person>>(File.ReadAllText(personsPath));
    }
}