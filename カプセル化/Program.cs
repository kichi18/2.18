// See https://aka.ms/new-console-template for more information
public class Employee
{
    public string EmployeeId { get; set; }
    public string Name { get; set; }

    static void Main()
    {
        Employee eid = new Employee();
        eid.EmployeeId = "E002";
        eid.Name = "田中花子";

        Console.WriteLine($"社員ID: {eid.EmployeeId}, 名前: {eid.Name}");
    }
}