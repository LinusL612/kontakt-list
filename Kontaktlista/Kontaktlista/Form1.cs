using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;
using System.ComponentModel.DataAnnotations;

namespace Kontaktlista
{
    public partial class Form1 : Form
    {
        // lista av kontakter
        private List<Contact> contacts = new List<Contact>();

        // Håller reda på om vi lägger till eller redigerar en kontakt
        private string currentAction = string.Empty;

        string folderPath;
        string filePath;

        public Form1()
        {
            InitializeComponent();
            ListNumberBox.Enabled = false;

            // gör sökfältet mer användarvänligt
            folderPath = Path.Combine(Application.StartupPath, "Data");
            filePath = Path.Combine(folderPath, "listItems.txt");

            // läser in kontakter från filen när appen startar
            LoadContacts();


            // sparar kontakter när appen stängs
            this.FormClosing += Form1_FormClosing;

        }

        public class Contact // en class som innehåller alla engenskaper som en kontakt har
        {
            public string ID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string PhoneNumber { get; set; }
            public bool IsFavorite { get; set; } = false;
            public string Email { get; set; }

            public override string ToString() // hur kontakten visas i listboxen
            {
                return $"{ID} - {FirstName} {LastName} ({PhoneNumber}) - {Email} {IsFavorite}";
            }
        }
        private void SaveContacts() // sparar kontakterna i en textfil i en mapp som heter Data i projektmappen, skapar mappen och filen om de inte finns
        {
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            List<string> lines = new List<string>();
            foreach (var c in contacts)
            {
                lines.Add($"{c.ID}|{c.FirstName}|{c.LastName}|{c.PhoneNumber}|{c.Email}|{c.IsFavorite}");
            }

            File.WriteAllLines(filePath, lines);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            currentAction = "Add";
        }

        private void ButtonEdit_Click(object sender, EventArgs e) // gör så man kan redigera en kontakt
        {
            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a contact to edit.");
                return;
            }
            currentAction = "Edit";
            Contact selected = contacts[listBox1.SelectedIndex];
            ListNumberBox.Text = selected.ID;
            FirstNameBox.Text = selected.FirstName;
            LastNameBox.Text = selected.LastName;
            PhoneNumberBox.Text = selected.PhoneNumber;
            EmailBox.Text = selected.Email;
        }

        private void ButtonConfirm_Click(object sender, EventArgs e) // en funktion så att du inte gör fel sak
        {
            if (!ValidateInput()) return; // Validera att alla fält är ifyllda innan vi fortsätter

            bool FirstNameIsValid = Regex.IsMatch(FirstNameBox.Text, @"^[a-zA-Z\-]*?$");
            bool LastNameIsValid = Regex.IsMatch(LastNameBox.Text, @"^[a-zA-Z\-]*?$");
            bool PhoneNUmberIsValid = Regex.IsMatch(PhoneNumberBox.Text, @"^[0-9-]*?$");

            if (FirstNameIsValid && LastNameIsValid && PhoneNUmberIsValid)
            {

                if (currentAction == "Add")
                {
                    // kollar om det redan finns en kontakt med samma info
                    var duplicate = FindDuplicate(FirstNameBox.Text, LastNameBox.Text, PhoneNumberBox.Text, EmailBox.Text);

                    if (duplicate != null)
                    {
                        // Om en dubblett hittas, fråga användaren vad de vill göra
                        var result = MessageBox.Show(
                            "This contact already exists.\n\nDo you want to add a duplicate?",
                            "Duplicate Found",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.No)
                        {
                            // ersätt den befintliga kontakten med den nya informationen
                            duplicate.FirstName = FirstNameBox.Text;
                            duplicate.LastName = LastNameBox.Text;
                            duplicate.PhoneNumber = PhoneNumberBox.Text;
                            duplicate.Email = EmailBox.Text;
                            StatusLabel.Text = "Duplicate replaced.";
                            RefreshList();
                            SaveContacts();
                            ClearInputFields();
                            return;
                        }
                        else if (result == DialogResult.Cancel)
                        {
                            StatusLabel.Text = "Cancelled.";
                            return;
                        }
                        // om användaren väljer "Yes" så fortsätter vi och lägger till en ny kontakt trots att det är en dubblett
                    }

                    // lägger till kontakt i listan
                    int nextNumber = contacts.Count + 1;
                    Contact newContact = new Contact
                    {
                        ID = nextNumber.ToString(),
                        FirstName = FirstNameBox.Text,
                        LastName = LastNameBox.Text,
                        PhoneNumber = PhoneNumberBox.Text,
                        Email = EmailBox.Text
                    };

                    contacts.Add(newContact);
                    StatusLabel.Text = "Contact added successfully.";
                    ClearInputFields();
                }
                // om vi redigerar en kontakt så uppdateras den valda kontaktens info
                else if (currentAction == "Edit") 
                {
                    int selectedIndex = listBox1.SelectedIndex;

                    // kollar om det redan finns en kontakt med samma info (förutom den som redigeras)
                    if (selectedIndex >= 0)
                    {
                        Contact edited = contacts[selectedIndex];
                        edited.ID = ListNumberBox.Text;
                        edited.FirstName = FirstNameBox.Text;
                        edited.LastName = LastNameBox.Text;
                        edited.PhoneNumber = PhoneNumberBox.Text;
                        edited.Email = EmailBox.Text;
                        StatusLabel.Text = "Contact edited successfully.";
                        ClearInputFields();
                    }
                }
            }
            else
            {
                MessageBox.Show("First Name and Last Name should only contain letters. Phone Numbers should only contain numbers from 0-9");
            }
            RefreshList();
            currentAction = string.Empty;
        }

        // rensar alla inputfält
        private void ClearInputFields()
        {
            ListNumberBox.Clear();
            FirstNameBox.Clear();
            LastNameBox.Clear();
            PhoneNumberBox.Clear();
            EmailBox.Clear();
        }

        // kollar så att inga fält är tomma
        private bool ValidateInput()
        {
            if (
                string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneNumberBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Please fill in all fields before continuing.");
                return false;
            }
            return true;
        }

        // gör så att kontaktens valda information blir printad i inputfälten
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                Contact selected = contacts[listBox1.SelectedIndex];
                ListNumberBox.Text = selected.ID;
                FirstNameBox.Text = selected.FirstName;
                LastNameBox.Text = selected.LastName;
                PhoneNumberBox.Text = selected.PhoneNumber;
                EmailBox.Text = selected.Email;
            }
        }

        private void ButtonDelete_Click_1(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            // kollar så att en kontakt är vald innan den tas bort
            if (index >= 0)
            {
                // bekräftelse innan kontakt tas bort
                var result = MessageBox.Show("Are you sure you want to delete this contact?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    contacts.RemoveAt(index);
                    RefreshList();
                    StatusLabel.Text = "Contact deleted successfully.";
                }
            }
            else
            {
                MessageBox.Show("Please select a contact to delete.");
            }
        }

        private void ListClearButton_Click(object sender, EventArgs e)
        {
            // bekräftelse innan alla kontakter tas bort
            contacts.Clear();
            ClearInputFields();
            RefreshList();
            StatusLabel.Text = "List cleared successfully.";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveContacts(); // spara kontakter när appen stängs
        }
        private void buttonFavorite_Click_1(object sender, EventArgs e) // gör så man kan ha favorit
        {
            int index = listBox1.SelectedIndex;
            if (index < 0) return;

            // hittar den valde kontakt i listan baserat på den sorterade ordningen i listboxen
            Contact selectedContact = contacts.OrderByDescending(x => x.IsFavorite).ToList()[index];

            selectedContact.IsFavorite = !selectedContact.IsFavorite;

            SaveContacts();
            RefreshList();

            // återväljer contact som var vald innan 
            int newIndex = contacts
                .OrderByDescending(x => x.IsFavorite)
                .ToList()
                .IndexOf(selectedContact);

            if (newIndex >= 0)
                listBox1.SelectedIndex = newIndex;
        }
        private void RefreshList() // uppdaterar listboxen så att favoriter är längst upp och att det står en stjärna bredvid favoriter
        {
            int oldIndex = listBox1.SelectedIndex;

            var sorted = contacts.OrderByDescending(c => c.IsFavorite).ToList();

            listBox1.Items.Clear();

            foreach (var c in sorted) // lägger till en stjärna bredvid favoriter
            {
                string display = c.IsFavorite
                    ? $"⭐ {c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}"
                    : $"{c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}"; 

                listBox1.Items.Add(display);
            }
            // försöker återvälja den kontakt som var vald innan uppdateringen, om den fortfarande finns
            if (oldIndex >= 0 && oldIndex < listBox1.Items.Count)
                listBox1.SelectedIndex = oldIndex;
        }
        private void LoadContacts() // läser in kontakter från textfilen 
        {
            if (!File.Exists(filePath)) return;

            contacts.Clear();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines) // delar upp varje rad i textfilen i delar med '|'
            {
                string[] parts = line.Split('|');

                if (parts.Length >= 5)
                {
                    Contact contact = new Contact
                    {
                        ID = parts[0],
                        FirstName = parts[1],
                        LastName = parts[2],
                        PhoneNumber = parts[3],
                        Email = parts.Length == 6 ? parts[4] : "",
                        IsFavorite = parts.Length == 6 ? bool.Parse(parts[5]) : bool.Parse(parts[4])
                    };
                    contacts.Add(contact);
                }
            }

            RefreshList();
        }
        private Contact FindDuplicate(string firstName, string lastName, string phone, string email) // letar efter dubletter
        { 
            return contacts.FirstOrDefault(c =>
                c.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) &&
                c.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase) &&
                c.PhoneNumber == phone &&
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
        private void RefreshListFiltered(string filter) // filtrerad uppdaterad lista efter favoriter
        {
            listBox1.Items.Clear();

            var sorted = contacts
                .OrderByDescending(c => c.IsFavorite)
                .ToList();

            foreach (var c in sorted) // lägger till en stjärna bredvid favoriter och filtrerar efter sökordet i alla kontaktens egenskaper
            {
                string fullText = $"{c.FirstName} {c.LastName} {c.PhoneNumber} {c.Email}".ToLower();

                if (fullText.Contains(filter.ToLower())) // om sökordet finns i någon av kontaktens egenskaper så visas den i listan
                {
                    string display = c.IsFavorite
                        ? $"⭐ {c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}"
                        : $"{c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}";

                    listBox1.Items.Add(display);
                }
            }
        }
        private void SearchBox_TextChanged(object sender, EventArgs e) // sök egenskap i listan
        {
            string filter = SearchBox.Text;
            if (string.IsNullOrWhiteSpace(filter))
            {
                RefreshList();
            }
            else
            {
                RefreshListFiltered(filter);
            }
        }
        private void numbersortB_Click(object sender, EventArgs e) // sorterar efter nummer när klickat
        {
            contacts = contacts.OrderByDescending(c => c.IsFavorite)
                   .ThenBy(c => c.PhoneNumber)
                   .ToList();
            RefreshList();
        }
        private void namesortB_Click(object sender, EventArgs e) // Sorterar efter namn när klickat
        {
            contacts = contacts.OrderByDescending(c => c.IsFavorite)
                   .ThenBy(c => c.FirstName)
                   .ThenBy(c => c.LastName)
                   .ToList();
            RefreshList();
        }
    }
}