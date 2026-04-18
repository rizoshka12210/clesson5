//1
// Person person = new ();


// System.Console.Write("Enter your Firstname: ");
// person.Firstname = Console.ReadLine();
// System.Console.Write("Enter your Lastname: ");
// person.Lastname = Console.ReadLine();
// System.Console.Write("Enter your Age: ");
// person.Age = int.Parse(Console.ReadLine());


// person.Print();


// class Person
// {
//     public string Firstname;
//     public string Lastname;
//     public int Age;

//     public void Print()
//     {
//         Console.WriteLine(@$"Firstname: {Firstname}
// Lastname: {Lastname}
// Age: {Age}");
//     }
// }


//2
// Post posts = new ();


// System.Console.Write("Enter your text: ");
// posts.Text = Console.ReadLine();
// System.Console.Write("Enter likes: ");
// posts.Likes = int.Parse(Console.ReadLine());
// System.Console.Write("Enter your comments: ");
// string comment = Console.ReadLine();
// posts.AddComment(comment);
// posts.GetInfo();
// class Post
// {
//     public string? Text;
//     public int Likes;
//     public List<string> Comments = new List<string>();
//     public void SetPost(string text)
//     {
//         Text = text;
//     }
//     public void AddLike()
//     {
//         Likes++;
//     }
//     public void AddComment(string comment)
//     {
//         Comments.Add(comment);  
//     }
//     public void GetInfo()
//     {
//         Console.WriteLine(@$"Text: {Text}
// Likes: {Likes}
// Comments: {string.Join(", ", Comments)}");

// }
// }



//3
// Player player = new ("Lionel Messi", 10, "Forward", "Paris Saint-Germain");
// player.GetInfo();
// player.ScoreGoal();
// player.AssistGoal();

// class Player
// {
//     public string? Name{get;set;}
//     public int Number{get;set;}
//     public string? Position{get;set;}
//     public string? Team{get;set;}
//     public Player(string name, int number, string position, string team)
//     {
//         Name = name;
//         Number = number;
//         Position = position;
//         Team = team;
//     }
//     public void ScoreGoal()
//     {
//         System.Console.WriteLine($"{Name} {Number} {Position} {Team} scored a goal!");
//     }
//     public void AssistGoal()
//     {
//         System.Console.WriteLine($"{Name} {Number} {Position} {Team} assisted a goal!");
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"{Name} {Number} {Position} {Team}");
//     }
// }


//4
// Employee person = new ("John", "Doe", 30, "Software Engineer", "$5000");
// person.GetInfo();
// person.SetSalary("$6000");
// person.GetSalary();
// class Employee
// {
//     public string? Firstname{get;set;}
//     public string? Lastname{get;set;}
//     public int Age{get;set;}
//     public string? Position{get;set;}
//     public string? Salary{get;set;}
//     public Employee(string firstname, string lastname, int age, string position, string salary)
//     {
//         Firstname = firstname; 
//         Lastname = lastname;
//         Age = age;
//         Position = position;
//         Salary = salary;
//     }
//     public void SetSalary(string salary)
//     {
//         Salary = salary;
//     }
//     public void GetSalary()
//     {
//         System.Console.WriteLine($"{Salary}");
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"{Firstname} {Lastname} {Age} {Position} {Salary}");
//     }
// }


//hometask
//1
// Person person = new ();
// System.Console.Write("Enter your Firstname: ");
// person.Firstname = Console.ReadLine();
// System.Console.Write("Enter your Lastname: ");  
// person.Lastname = Console.ReadLine();
// System.Console.Write("Enter your Age: ");
// person.Age = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Enter your Address: ");
// person.Address = Console.ReadLine();
// person.GetFullName();
// person.GetBirthYear();
// class Person
// {
//     public string? Firstname;
//     public string? Lastname;
//     public int Age;
//     public string? Address;
//     public void SetPerson(string firstname, string lastname, int age, string address)
//     {        
//         Firstname = firstname;
//         Lastname = lastname;
//         Age = age;
//         Address = address;
//     }
//     public void GetFullName()
//     {
//         System.Console.WriteLine($"{Firstname} {Lastname}");
//     }
//     public void GetBirthYear()
//     {
//         int birthYear =  2026 - Age;
//         System.Console.WriteLine($"{birthYear}");
//     }
// }

//2
// Rectangle rectangle = new (5, 10);
// System.Console.WriteLine($"Area: {rectangle.GetArea()}");
// class Rectangle
// {
//     public double Height { get; set; }
//     public double Width { get; set; }
//     public Rectangle(double height, double width)
//     {
//         Height = height;
//         Width = width;
//     }
//     public double GetArea()
//     {
//         return Height * Width;
//     }
// }

//3
// Student student = new ("Alice", 10, 98);
// student.GetAvarage();

// class Student
// {
//     public string? Name{get;set;}
//     public int GradeLevel{get;set;}
//     public int Score{get;set;}
//     public Student(string name, int gradeLevel, int score)
//     {
//         Name = name;
//         GradeLevel = gradeLevel;
//         Score = score;
//     }
//     public void GetAvarage()
//     {
//         System.Console.WriteLine($"{Name} {GradeLevel} {Score}");
//         if (Score >= 85)
//         {
//             System.Console.WriteLine("Excellent!");
//         }
//         else if (Score >= 70)
//         {
//             System.Console.WriteLine("Keep going!");
//         }
//         else if (Score >=71 && Score <= 84)
//         {
//             System.Console.WriteLine("Needs improvement.");
//         }
//         else
//         {
//             System.Console.WriteLine("Failed.");
//         }
//     }
// }

//4
// CAR car = new ("Toyota", "Camry", 2020, 50000, 50);
// car.GetInfo();
// car.Drive(100);
// car.AddFuel(20);
// class CAR 
// {
//     public string? Make { get; set; }
//     public string? Model { get; set; }
//     public int Year { get; set; }
//     public double Mileage { get; set; }
//     public double Fuel{get;set;}
//     public CAR(string make, string model, int year, double mileage, double fuel)
//     {
//         Make = make;
//         Model = model;
//         Year = year;
//         Mileage = mileage;
//         Fuel = fuel;
//     }
//     public void Drive(double distance)
//     {
//         double fuelConsumption = distance * 0.1;
//         if (Fuel >= fuelConsumption)
//         {
//             Mileage += distance;
//             Fuel -= fuelConsumption;
//             System.Console.WriteLine($"Drove {distance} km. Remaining fuel: {Fuel} liters.");
//         }
//         else
//         {
//             System.Console.WriteLine("Not enough fuel to drive.");
//         }
//     }
//     public void AddFuel(double amount)
//     {
//         Fuel += amount;
//         System.Console.WriteLine($"Added {amount} liters of fuel. Total fuel: {Fuel} liters.");
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine(@$"Make: {Make}
// Model: {Model}
// Year: {Year}
// Mileage: {Mileage}
// Fuel: {Fuel}");
//     }
// }