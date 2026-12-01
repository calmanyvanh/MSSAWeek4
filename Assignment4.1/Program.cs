/* 
Assignment4.1

Design a personal phone /address book using Dictionary collection. 
Write a person class to store details of person like : FirstName , LastName , Mobile Phone , Work Phone and Address.

Provide a grid to display all, add more, delete ( with confirmation message) and search by name.

Search should show details of person searched. You may use the key as name of person.

*/

using System.Runtime.InteropServices;
using System.Text;

public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MobilePhone { get; set; }
    public string WorkPhone { get; set; }
    public string Address { get; set; }

    public Person(int id, string firstName, string lastName, string mobilePhone, string workPhone, string address)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        MobilePhone = mobilePhone;
        WorkPhone = workPhone;
        Address = address;
    }

    public string PrintContact(Person p)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append($"| {p.Id,-10}");
        sb.Append($"| {p.FirstName,-20}");
        sb.Append($"| {p.LastName,-20}");
        sb.Append($"| {p.MobilePhone,-15}");
        sb.Append($"| {p.WorkPhone,-15}");
        sb.Append($"| {p.Address,-30}");

        sb.AppendLine();

        return sb.ToString();
    }

    public string PrintContactHeader(Dictionary<string, Person> contacts)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append($"| {"Id",-10}");
        sb.Append($"| {"First Name",-20}");
        sb.Append($"| {"Last Name",-20}");
        sb.Append($"| {"Mobile Phone",-15}");
        sb.Append($"| {"Work Phone",-15}");
        sb.Append($"| {"Address",-30}");

        sb.AppendLine();

        foreach (var contact in contacts)
        {
            sb.Append(PrintContact(contact.Value));
        }

        return sb.ToString();
    }

    public void AddContact(Dictionary<string, Person> contacts, Person p)
    {
        contacts.Add($"{p.FirstName} {p.LastName}", p);
    }
    public void DeleteContact(Dictionary<string, Person> contacts, string name)
    {
        if (contacts.ContainsKey(name))
        {
            contacts.Remove(name);
            Console.WriteLine($"Contact '{name}' has been deleted.");

            Console.ReadKey();
        }
        else
        {
            Console.WriteLine($"Contact '{name}' not found.");
            Console.ReadKey();
        }
    }

    public string SearchContact(Dictionary<string, Person> contacts, string name)
    {
        if (contacts.ContainsKey(name))
        {
            return PrintContact(contacts[name]);
        }
        else
        {
            return ($"Contact '{name}' not found.");
            
        }

    }





    static void Main(string[] args)
    {
        Dictionary<string, Person> contacts = new Dictionary<string, Person>();
        // Sample data
        contacts.Add("John Doe", new Person(1, "John", "Doe", "123-456-7890", "098-765-4321", "123 Main St"));
        contacts.Add("Jane Smith", new Person(2, "Jane", "Smith", "234-567-8901", "987-654-3210", "456 Elm St"));
        Person person = new Person(0, "", "", "", "", "");
        


        while(true)
        {
            Console.WriteLine(person.PrintContactHeader(contacts));
            Console.WriteLine();

            Console.WriteLine("Contact Menu:\n");
            Console.WriteLine("1. Add Contact");
            Console.WriteLine("2. Delete Contact");
            Console.WriteLine("3. Search Contact");
            Console.WriteLine("4. Exit");
            Console.WriteLine();
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    // Add contact
                    Console.Write("Enter First Name: ");
                    string firstName = Console.ReadLine();
                    Console.Write("Enter Last Name: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Enter Mobile Phone: ");
                    string mobilePhone = Console.ReadLine();
                    Console.Write("Enter Work Phone: ");
                    string workPhone = Console.ReadLine();
                    Console.Write("Enter Address: ");
                    string address = Console.ReadLine();
                    int newId = contacts.Count + 1;
                    Person newPerson = new Person(newId, firstName, lastName, mobilePhone, workPhone, address);
                    person.AddContact(contacts, newPerson);
                    Console.WriteLine($"Contact '{firstName} {lastName}' has been added.\n");
                    break;
                case "2":
                    // Delete contact
                    Console.Write("Enter the name of the contact to delete (First Last): ");
                    string nameToDelete = Console.ReadLine();
                    person.DeleteContact(contacts, nameToDelete);
                    break;
                case "3":
                    // Search contact
                    Console.Write("Enter the name of the contact to search (First Last): ");
                    string nameToSearch = Console.ReadLine();
                    string searchResult = person.SearchContact(contacts, nameToSearch);
                    Console.WriteLine(searchResult);
                    Console.ReadKey();
                    break;

                case "4":
                    // Exit
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.\n");
                    break;
            }
            Console.Clear();
        }


    }


}
