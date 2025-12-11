using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class ContactManager
{
    private List<Contact> contacts = new List<Contact>();
    private string filePath = "contacts.json";

    public ContactManager()
    {
        LoadContacts();
    }

    // Метод для добавления контакта
    public void AddContact(Contact contact)
    {
        contact.Id = contacts.Count + 1;
        contacts.Add(contact);
        SaveContacts();
        Console.WriteLine($"Контакт '{contact.Name}' добавлен.");
    }

    // Метод для поиска контакта по имени
    public Contact FindContactByName(string name)
    {
        return contacts.Find(c => c.Name == name);
    }

    // Метод для отображения всех контактов
    public void DisplayAllContacts()
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("Список контактов пуст.");
            return;
        }
        foreach (var contact in contacts)
        {
            Console.WriteLine($"ID: {contact.Id}, Имя: {contact.Name}, Телефон: {contact.Phone}, Email: {contact.Email}");
        }
    }

    // Метод для загрузки контактов из файла
    private void LoadContacts()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            contacts = JsonSerializer.Deserialize<List<Contact>>(json) ?? new List<Contact>();
            Console.WriteLine($"Загружено {contacts.Count} контактов из файла.");
        }
        else
        {
            Console.WriteLine("Файл контактов не найден. Создан пустой список контактов.");
        }
    }

    // Метод для сохранения контактов в файл
    private void SaveContacts()
    {
        string json = JsonSerializer.Serialize(contacts, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
}