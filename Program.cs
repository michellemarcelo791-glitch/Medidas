double m, cm, km;
Console.Write("entre com a medida (em metros):");
m = Convert.ToDouble(Console.ReadLine());
cm = m * 100;
km = m / 1000;

Console.WriteLine("---equival~encia---");
Console.WriteLine($"{cm:N4} cm");
Console.WriteLine($"{m:N4} m");
Console.WriteLine($"{km:N4} km");
