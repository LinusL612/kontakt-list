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
        // Store all contacts
        private List<Contact> contacts = new List<Contact>();

        // Track if adding or editing
        private string currentAction = string.Empty;

        string folderPath;
        string filePath;

        public Form1()
        {
            InitializeComponent();
            ListNumberBox.Enabled = false;

            // Make a "Data" folder next to your .exe
            folderPath = Path.Combine(Application.StartupPath, "Data");
            filePath = Path.Combine(folderPath, "listItems.txt");

            // Load saved items at startup (if any)
            LoadContacts();


            // Save automatically when closing
            this.FormClosing += Form1_FormClosing;

        }

        // Define Contact Class
        public class Contact
        {
            public string ID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string PhoneNumber { get; set; }
            public bool IsFavorite { get; set; } = false;
            public string Email { get; set; }

            public override string ToString()
            {
                return $"{ID} - {FirstName} {LastName} ({PhoneNumber}) - {Email} {IsFavorite}";
            }
        }
        private void SaveContacts()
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

        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            // Ensure a contact is selected
            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a contact to edit.");
                return;
            }
            // Set action to Edit and populate fields
            currentAction = "Edit";
            Contact selected = contacts[listBox1.SelectedIndex];
            ListNumberBox.Text = selected.ID;
            FirstNameBox.Text = selected.FirstName;
            LastNameBox.Text = selected.LastName;
            PhoneNumberBox.Text = selected.PhoneNumber;
            EmailBox.Text = selected.Email;
        }

        private void ButtonConfirm_Click(object sender, EventArgs e)
        {
            //Make sure no fields are empty or false
            if (!ValidateInput()) return;

            bool FirstNameIsValid = Regex.IsMatch(FirstNameBox.Text, @"^[a-zA-Z\-]*?$");
            bool LastNameIsValid = Regex.IsMatch(LastNameBox.Text, @"^[a-zA-Z\-]*?$");
            bool PhoneNUmberIsValid = Regex.IsMatch(PhoneNumberBox.Text, @"^[0-9-]*?$");

            if (FirstNameIsValid && LastNameIsValid && PhoneNUmberIsValid)
            {

                if (currentAction == "Add")
                {
                    // Check for duplicates
                    var duplicate = FindDuplicate(FirstNameBox.Text, LastNameBox.Text, PhoneNumberBox.Text, EmailBox.Text);

                    if (duplicate != null)
                    {
                        // Ask user how to handle duplicate
                        var result = MessageBox.Show(
                            "This contact already exists.\n\nDo you want to add a duplicate?",
                            "Duplicate Found",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.No)
                        {
                            // Replace old contact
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
                        // If Yes → continue and add duplicate normally
                    }

                    // No duplicate → add new contact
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

                else if (currentAction == "Edit")
                {
                    int selectedIndex = listBox1.SelectedIndex;

                    //Check if contact is selected
                    if (selectedIndex >= 0)
                    {
                        //Edit contact info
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
                //Error message
                MessageBox.Show("First Name and Last Name should only contain letters. Phone Numbers should only contain numbers from 0-9");
            }
            //Refresh list and reset action
            RefreshList();
            currentAction = string.Empty;
        }

        //Clear text fields function
        private void ClearInputFields()
        {
            ListNumberBox.Clear();
            FirstNameBox.Clear();
            LastNameBox.Clear();
            PhoneNumberBox.Clear();
            EmailBox.Clear();
        }

        //Validate input fields function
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

        // Fill fields when selecting a contact from the list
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
            //Check if contact is selected
            if (index >= 0)
            {
                //Confirm deletion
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
                //Error message
                MessageBox.Show("Please select a contact to delete.");
            }
        }

        private void ListClearButton_Click(object sender, EventArgs e)
        {
            //Clear entire contact list
            contacts.Clear();
            ClearInputFields();
            RefreshList();
            StatusLabel.Text = "List cleared successfully.";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveContacts(); // Auto-save before app closes
        }
        private void buttonFavorite_Click_1(object sender, EventArgs e) // Toggle favorite status
        {
            int index = listBox1.SelectedIndex;
            if (index < 0) return;

            Contact selectedContact = contacts.OrderByDescending(x => x.IsFavorite).ToList()[index];

            selectedContact.IsFavorite = !selectedContact.IsFavorite;

            SaveContacts();
            RefreshList();

            // Reselect the contact after sorting 
            int newIndex = contacts
                .OrderByDescending(x => x.IsFavorite)
                .ToList()
                .IndexOf(selectedContact);

            if (newIndex >= 0)
                listBox1.SelectedIndex = newIndex;
        }
        private void RefreshList() // Refresh contact list display in listbox
        {
            int oldIndex = listBox1.SelectedIndex;

            var sorted = contacts.OrderByDescending(c => c.IsFavorite).ToList();

            listBox1.Items.Clear();

            foreach (var c in sorted)
            {
                string display = c.IsFavorite
                    ? $"⭐ {c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}"
                    : $"{c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}"; 

                listBox1.Items.Add(display);
            }

            if (oldIndex >= 0 && oldIndex < listBox1.Items.Count)
                listBox1.SelectedIndex = oldIndex;
        }
        private void LoadContacts() // Load contacts from file
        {
            if (!File.Exists(filePath)) return;

            contacts.Clear();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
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
        private Contact FindDuplicate(string firstName, string lastName, string phone, string email) // Find duplicate contacts in listbox
        { 
            return contacts.FirstOrDefault(c =>
                c.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) &&
                c.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase) &&
                c.PhoneNumber == phone &&
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
        private void RefreshListFiltered(string filter) // Filtered search function
        {
            listBox1.Items.Clear();

            var sorted = contacts
                .OrderByDescending(c => c.IsFavorite)
                .ToList();

            foreach (var c in sorted) 
            {
                string fullText = $"{c.FirstName} {c.LastName} {c.PhoneNumber} {c.Email}".ToLower();

                if (fullText.Contains(filter.ToLower())) 
                {
                    string display = c.IsFavorite
                        ? $"⭐ {c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}"
                        : $"{c.ID} - {c.FirstName} {c.LastName} ({c.PhoneNumber}) - {c.Email}";

                    listBox1.Items.Add(display);
                }
            }
        }
        private void SearchBox_TextChanged(object sender, EventArgs e) // Search functionality in textbox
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
        private void numbersortB_Click(object sender, EventArgs e) // Sort by number when clicked
        {
            contacts = contacts.OrderByDescending(c => c.IsFavorite)
                   .ThenBy(c => c.PhoneNumber)
                   .ToList();
            RefreshList();
        }
        private void namesortB_Click(object sender, EventArgs e) // Sort by name when clicked
        {
            contacts = contacts.OrderByDescending(c => c.IsFavorite)
                   .ThenBy(c => c.FirstName)
                   .ThenBy(c => c.LastName)
                   .ToList();
            RefreshList();
        }
    }
}