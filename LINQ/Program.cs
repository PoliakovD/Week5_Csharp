using System;
using System.Collections.Generic;
using System.Linq;
//using LINQ.myNew;


namespace LINQ;

class Program
{
    static void Main(string[] args)
    {
        string[] people = { "Bob", "Jill", "Jane", "Oliver", "Steve" };
        //
        // var seletedPeople =
        //     from p in people
        //     where p.StartsWith("J")
        //     orderby p
        //     select p;
        //
        // foreach (var p in seletedPeople)
        // {
        //     Console.WriteLine(p);
        // }
        //
        // var selectedPopleMethods
        //     = people.Where(p => p[0] == 'J').OrderBy(p => p);
        //
        // foreach (var p in selectedPopleMethods)
        // {
        //     Console.WriteLine(p);
        // }
        var peoples = new List<Person>
        {
            new Person("John", 12),
            new Person("Jane", 23),
            new Person("Mike", 24),
            new Person("Oliver", 15),
            new Person("Katey", 19)
        };
        //
        // var adultPeople = peoples.Where(p => p.Age >= 18);
        //
        // foreach (var person in adultPeople) Console.WriteLine(person);
        //
        // var names = peoples.Select(person => person.Name);
        //
        // foreach (var name in names) Console.WriteLine(name);
        //
        // var names2 = peoples.Select(person => "Hello, " +person.Name.ToUpper());
        //
        // foreach (var name in names2) Console.WriteLine(name);

        var students = new List<Student>
        {
            new Student("Jake"),
            new Student("Jane"),
            new Student("Mike"),
            new Student("Oliver"),
        };

        var courses = new List<Course>
        {
            new Course("C#"),
            new Course("Java"),
        };

        // var enrollmens = 
        //     from course in courses
        //     from student in students
        //     select new { Student = student, Course = course };
        //     //select new Enrollment(student, course);
        //
        // foreach (var enroll in enrollmens)
        //     Console.WriteLine($"Stud: {enroll.Student} -  {enroll.Course}");

        var companies = new List<Company>
        {
            new Company("Microsoft", new List<Person> { new Person("Tom", 17), new Person("Jake", 23) }),
            new Company("Google", new List<Person> { new Person("Tim", 17), new Person("Mike", 23) }),
        };

        // var emplyers = companies.SelectMany(c => c.Staff);
        //
        // foreach (var emp in emplyers)
        // {
        //     Console.WriteLine(emp);
        // }
        //
        // Console.WriteLine("\n Hard");
        // var emplyersHard = companies.Select(c => c.Staff);
        //
        // foreach (var emp in emplyersHard)
        // {
        //     foreach (var staff in emp)
        //         Console.WriteLine(staff);
        // }

        // var employesWithComany 
        //     = companies.SelectMany(c => c.Staff,(c,p)=>new{Name = p.Name, Company = c.Name});

        // foreach (var emp in employesWithComany)
        // {
        //     Console.WriteLine($"Name: {emp.Name} - {emp.Company}");
        // }


        // var employesWithComanyT 
        //     = companies.SelectMany(c => c.Staff,(c,p)=>new{Name = p.Name, Company = c.Name})
        //         .Where(emp=>emp.Name.StartsWith("T")&&emp.Company.StartsWith('M'));
        //
        // foreach (var emp in employesWithComanyT)
        //     Console.WriteLine($"Name: {emp.Name} - {emp.Company}");
        var secretPeople = new People("SecretTom", 23, new List<string> { "english", "german" });
        var multyLanguagePeople = new List<People>
        {
            new People("Tom", 23, new List<string> { "english", "german" }),
            new People("Bob", 27, new List<string> { "english", "french" }),
            new People("Sam", 29, new List<string> { "english", "spanish" }),
            new People("Sam", 32, new List<string> { "english", "spanish" }),
            new People("Sam", 59, new List<string> { "english", "spanish" }),
            new People("Alice", 24, new List<string> { "spanish", "german" }),
            new People("Alice", 34, new List<string> { "spanish", "german" }),
            new People("Alice", 74, new List<string> { "spanish", "german" }),
            new People("Alice", 44, new List<string> { "spanish", "german" }),
            secretPeople
        };
        var multyLanguagePeople2 = new List<People>
        {
            new People("Sam", 29, new List<string> { "english", "spanish" }),
            new People("Olga", 74, new List<string> { "spanish", "german" }),
            new People("Mira", 44, new List<string> { "spanish", "german" }),
            secretPeople
        };

        // class (Person person, string Language)

        //var people25 = multyLanguagePeople.Where(p => p.Age >= 25);
// var selectePople =
//     multyLanguagePeople.SelectMany(p => p.Languages, (people, lang) => new { Person = people, Language = lang })
//         .Where(newAnonimObject => newAnonimObject.Language == "english" && newAnonimObject.Person.Age >= 24)
//         .Select(AnonimObject => AnonimObject.Person);
//
//         foreach (var person in selectePople) Console.WriteLine(person);

        // var orderedPople = multyLanguagePeople.OrderBy(p => p.Name);
        //
        // foreach (var p in orderedPople) Console.WriteLine(p);
        //
        // var descOrderd = multyLanguagePeople.OrderByDescending(p => p.Name);
        //
        // foreach (var p in descOrderd) Console.WriteLine(p);
        // var descOrderdWithAge = 
        //     multyLanguagePeople.OrderBy(p => p.Name).ThenByDescending(p => p.Age);
        //
        // foreach (var p in descOrderdWithAge) Console.WriteLine(p);

        // var ageCompared = multyLanguagePeople.OrderBy(p => p,new AgeComarer());
        // foreach (var p in ageCompared) Console.WriteLine(p);

        string[] soft = { "Microsoft", "Google", "Apple" };
        string[] hard = { "Apple", "IBM", "Samsung" };

        // var raznost = soft.Except(hard);
        //
        // foreach (var raz in raznost) Console.WriteLine(raz);
        
        // var inter = hard.Intersect(soft);
        //
        // foreach (var inters in inter) Console.WriteLine(inters);
        string[] max = { "Microsoft", "Google", "Apple" ,"Apple", "IBM", "Samsung", "Google", "Google", };

        // var dist = max.Distinct();
        //
        // foreach (var d in dist) Console.WriteLine(d);
        
        // var unionSoft = soft.Union(hard);
        //
        // foreach (var un in unionSoft) Console.WriteLine(un);
        
        // var unionHard = soft.Concat(hard);
        //
        // foreach (var un in unionHard) Console.WriteLine(un);
        
        // var unionPeople = multyLanguagePeople.Union(multyLanguagePeople2);
        //
        // foreach (var un in unionPeople) Console.WriteLine(un);

        var personsNew = new myNew.Person[]
        {
            new ("Tom", "Microsoft"), new ("Sam", "Google"),
            new ("Bob", "JetBrains"), new ("Mike", "Microsoft"),
            new ("Tommigun", "Microsoft"), new ("Samuel", "Google"),
            
        };
        var companiesNew = new myNew.Company[]
        {
            new("Microsoft", "micro@micro.ru"),
            new("Google", "golang@.ru"),
            new("Oracle", "java@j.ru")
        };
        
        Console.WriteLine("\nJoin");
        
        var employeesNew
            = personsNew.Join(companiesNew, p => p.Company, c => c.CompanyName, (p, c)
                    => new {Name = p.Name, Company = p.Company, Contact = c.Contact });
        
        foreach (var employe in employeesNew)
        {
            Console.WriteLine($"{employe.Name} {employe.Company} - {employe.Contact}");
        }
        
        Console.WriteLine("\nLeft Join");
        var employeesNewLeftJoin
            = personsNew.LeftJoin(companiesNew, p => p.Company, c => c.CompanyName, (p, c) =>
            {
                string contact = c?.Contact ?? "No Company in this List";
                return new
                {
                    Name = p.Name, Company = p.Company, Contact = contact
                };
            });
        
        foreach (var employe in employeesNewLeftJoin)
        {
            Console.WriteLine($"{employe.Name} {employe.Company} - {employe.Contact??"NoCompany"}");
        }
        
        // foreach (var employe in employeesNew)
        // {
        //     Console.WriteLine($"{employe.Name} {employe.Company} - {employe.Contact}");
        // }
        //
        // var personnel = companiesNew.GroupJoin(personsNew,
        //     c => c.CompanyName, p => p.Company,
        //     (c, emp) => new { Name = c.CompanyName, CountEmployers = emp.Count() });
        //
        // foreach (var companyPersonell in personnel)
        //     Console.WriteLine($"Company: {companyPersonell.Name}  - {companyPersonell.CountEmployers} pcs.");
        //
        // var groupedByname 
        //     = multyLanguagePeople.GroupBy(x => x.Name,(name,group)
        //         =>new{Name = name, CountNames = group.Count(), AverageAge = group.Average(g=>g.Age)});
        //
        //     
        // foreach (var group in groupedByname) 
        //     Console.WriteLine($"Name: {group.Name}, Count: {group.CountNames}, Average Age: {group.AverageAge}");
        //
        // Console.WriteLine($"Max Age: {multyLanguagePeople.Max(x => x.Age)}");
        // Console.WriteLine($"Min Age: {multyLanguagePeople.Min(x => x.Age)}");
        //
        // Console.WriteLine($"Older than 50 - {multyLanguagePeople.Where(x => x.Age >= 50).Count()} pcs");
        //
        // Console.WriteLine($"first 2 people ");
        //
        // var firstTwo = multyLanguagePeople.Take(2);
        // foreach (var person in firstTwo) Console.WriteLine(person);
        //
        //
        // //multyLanguagePeople.Clear();
        // // Exception
        // var first = multyLanguagePeople.First();
        //
        // var last = multyLanguagePeople.Last();
        //
        // Console.WriteLine("First: " + first);
        //
        // // no Exception
        // //multyLanguagePeople.Clear();
        // var firstOrDefault = multyLanguagePeople.FirstOrDefault();
        // var lastOrDefault = multyLanguagePeople.LastOrDefault();
        //
        // Console.WriteLine("First or Default Value: " + firstOrDefault);
        //



        var selectedPeople = people.Where(s => s.Length == 3).OrderBy(s => s);
        
        
        
        
        
        // выполнение LINQ-запроса
        foreach (string s in selectedPeople)
            Console.WriteLine(s);
        
    }

    public record Person(string Name, int Age);

    public record Student(string Name);

    public record Course(string Title);

    //record Enrollment(Student Student, Course Course);
    public record People(string Name, int Age, List<string> Languages);

    public record Company(string Name, List<Person> Staff);

    public class AgeComarer : IComparer<People>
    {
        public int Compare(People? x, People? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (y is null) return 1;
            if (x is null) return -1;
            return x.Age.CompareTo(y.Age);
        }
    }
}