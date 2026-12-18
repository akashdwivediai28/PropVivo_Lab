// int attendance = 78;
// if(attendance >= 75)
// {
//     Console.WriteLine("Eligible for exam");
// }
// else
// {
//     Console.Writeine("Attendance Shortage");
// }

// // ternary shorthand
// string status = (attendance >= 75) ? "Pass":"Detained";
// Console.WriteLine("You are" + status);  

// // String interpolation ($"")
// var name = "<your-name>";
// Console.WriteLine($"Hello{name}");

// for(int i = 1; i<=3; i++)
// {
//     Console.WriteLine($"Attempt{i}");
// }

// var battery = 10;
// while(battery > 0)

// string[] squads = {"Quantum Compilers", "Stark Stacks", "Binary Marvels", "Vibranium Core"};
// foreach(var squad in squads)
// {
//     Console.WriteLine(squad);
// }

Console.Write("Enter your name:");
string?name = Console.ReadLine();

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthYear);

Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old");