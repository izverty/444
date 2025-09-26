using System;
static void M()
{
    Employee emp = new Employee("Tom", "Simpson", "Microsoft");
    emp.Display();
    Worker wk = new Worker("John", "Doe", "BIC", "Site A");
    wk.Display3();
    Eng eg = new Eng("Will", "Williams", "ITA", 2999);
    eg.Display4();
}
M();
abstract class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public Person(string fName, string lName)
    {
        FirstName = fName;
        LastName = lName;
    }
    public abstract void Display();
}
class Employee : Person
{
    public string Company { get; set; }
    public Employee(string fName, string lName, string comp)
    : base(fName, lName)
    {
        Company = comp;
    }
    public override void Display()
    {
        Console.WriteLine(FirstName + " " + LastName +" " +Company);
    }
}
class Worker : Employee
{
    public string Site { get; set; }
    public Worker(string fName, string lName, string comp, string site)
        : base(fName, lName, comp)
    {
        Site = site;
    }
    public void Display3()
    {
        Console.WriteLine(FirstName + " " + LastName + " " + Company + " " + Site);
    }
}
class Eng : Employee
{
    public int Pay { get; set; }
    public Eng(string fName, string lName, string comp, int pay)
        : base(fName, lName, comp)
    {
        Pay = pay;
    }
    public void Display4()
    {
        Console.WriteLine(FirstName + " " + LastName + " " + Company + " " + Pay);
    }
}

