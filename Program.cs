class Program
{
    static void Main()
    {
        ContactManager manager = new ContactManager();

        Console.WriteLine("--- Добавляем новые контакты ---");
        manager.AddContact(new Contact
        {
            Name = "Иван Петров",
            Phone = "+79112223344",
            Email = "ivan@test.com"
        });

        manager.AddContact(new Contact
        {
            Name = "Анна Сидорова",
            Phone = "+79223334455",
            Email = "anna@test.com"
        });

        Console.WriteLine("--- Ищем контакт по имени 'Иван Петров' ---");
        Contact found = manager.FindContactByName("Иван Петров");
        if (found != null)
        {
            Console.WriteLine($"Найден: {found.Name}, Телефон: {found.Phone}, Email: {found.Email}");
        }

        Console.WriteLine("--- Весь список контактов ---");
        manager.DisplayAllContacts();
    }
}