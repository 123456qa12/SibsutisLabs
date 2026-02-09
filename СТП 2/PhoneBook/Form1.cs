using MyApp.Models;
using System.Text.Json;

namespace PhoneBook
{
    public partial class Form1 : Form
    {
        private TextBox nameTextBox;
        private TextBox phoneTextBox;
        private ListBox listBox;
        private static List<PhoneBookEntry> entries;
        private static int currentListBoxSelectedIndex;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Телефонная книга";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //Загрузка записей из json
            entries = LoadPhoneBook();
            SortByName();

            //Кнопки

            //Кнопка очистить
            Button clearButton = new Button();
            clearButton.Text = "Очистить";
            clearButton.Location = new Point(600, 50);
            clearButton.Size = new Size(120, 40);
            clearButton.Click += clearButton_Click;
            this.Controls.Add(clearButton);

            //Кнопка удалить
            Button deleteButton = new Button();
            deleteButton.Text = "Удалить";
            deleteButton.Location = new Point(600, 100);
            deleteButton.Size = new Size(120, 40);
            deleteButton.Click += deleteButton_Click;
            this.Controls.Add(deleteButton);

            //Кнопка изменить
            Button changeButton = new Button();
            changeButton.Text = "Изменить";
            changeButton.Location = new Point(600, 150);
            changeButton.Size = new Size(120, 40);
            changeButton.Click += changeButton_Click;
            this.Controls.Add(changeButton);

            //Кнопка найти
            Button findButton = new Button();
            findButton.Text = "Найти";
            findButton.Location = new Point(600, 200);
            findButton.Size = new Size(120, 40);
            findButton.Click += findButton_Click;
            this.Controls.Add(findButton);

            // Кнопка добавить
            Button addButton = new Button();
            addButton.Text = "Добавить";
            addButton.Location = new Point(600, 340);
            addButton.Size = new Size(120, 40);
            addButton.Click += addButton_Click;
            this.Controls.Add(addButton);

            // Список записей
            listBox = new ListBox();
            listBox.Location = new Point(20, 20);
            listBox.Size = new Size(500, 300);
            listBox.SelectionMode = SelectionMode.One;
            listBox.SelectedIndexChanged += (s, e) =>
            {
                currentListBoxSelectedIndex = listBox.SelectedIndex;
            };

                foreach (var entry in entries)
            {
                listBox.Items.Add(entry.getEntry());
            }

            this.Controls.Add(listBox);

            // Поле ввода ФИО
            nameTextBox = new TextBox();
            nameTextBox.Location = new Point(20, 350);
            nameTextBox.Size = new Size(250, 50);
            nameTextBox.PlaceholderText = "Введите ФИО...";
            this.Controls.Add(nameTextBox);

            // Поле ввода номера
            phoneTextBox = new TextBox();
            phoneTextBox.Location = new Point(320, 350);
            phoneTextBox.Size = new Size(200, 50);
            phoneTextBox.PlaceholderText = "Введите номер ...";
            this.Controls.Add(phoneTextBox);

        }

        //Из JSON в List
        public List<PhoneBookEntry> LoadPhoneBook()
        {
            string path = "C:\\Users\\Admin\\Desktop\\СТП\\Lab11\\PhoneBook\\entries.json";
            if (!File.Exists(path))
                return new List<PhoneBookEntry>();

            string json = File.ReadAllText(path);

            try
            {
                var phoneBook = JsonSerializer.Deserialize<List<PhoneBookEntry>>(json);
                return phoneBook ?? new List<PhoneBookEntry>();
            }
            catch (JsonException)
            {
                return new List<PhoneBookEntry>();
            }
        }

        //Из List в JSON
        public void SavePhoneBook()
        {
            string path = "C:\\Users\\Admin\\Desktop\\СТП\\Lab11\\PhoneBook\\entries.json";

            string json = JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true });

            // File.WriteAllText перезаписывает файл, старое содержимое удаляется
            File.WriteAllText(path, json);
        }

        //Кнопка очистить
        private void clearButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Точно стереть все записи?",
                "Очистить",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes) {
                listBox.Items.Clear();
                entries = new List<PhoneBookEntry>();
                SavePhoneBook();
            }
        }

        //Кнопка удалить
        private void deleteButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Точно удалить?",
                "Удалить",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                entries.RemoveAt(currentListBoxSelectedIndex);
                SortByName();
                listBox.Items.Clear();
                foreach (var a in entries)
                {
                    listBox.Items.Add(a.getEntry());
                }
                SavePhoneBook();
            }
        }
        //Кнопка изменить
        private void changeButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text;
            string phone = phoneTextBox.Text;

            entries[currentListBoxSelectedIndex].Name = name;
            entries[currentListBoxSelectedIndex].PhoneNumber = phone;

            SortByName();
            listBox.Items.Clear();
            foreach (var a in entries)
            {
                listBox.Items.Add(a.getEntry());
            }
            SavePhoneBook();
        }

        //Кнопка найти
        private void findButton_Click(object sender, EventArgs e)
        {

            string name = nameTextBox.Text;
            if (!string.IsNullOrWhiteSpace(name))
            {

                for (int i = 0; i < entries.Count; i++)
                {
                    if (entries[i].Name.Contains(name))
                    {
                        listBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        //Кнопка добавить
        private void addButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text;
            string phone = phoneTextBox.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || !phone.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Не все поля заполнены корректно!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                PhoneBookEntry entry = new PhoneBookEntry(name, phone);
                entries.Add(entry);
                SortByName();
                listBox.Items.Clear();
                foreach (var a in entries)
                {
                    listBox.Items.Add(a.getEntry());
                }
                SavePhoneBook();

            }

        }
        public static void SortByName()
        {
            if (entries == null || entries.Count == 0)
                return;

            entries.Sort((a, b) => string.Compare(a.Name, b.Name));

        }
    }
}
