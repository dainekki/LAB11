using System.ComponentModel;
namespace LAB12
{
    public partial class Form1 : Form
    {
        BindingList<Contact> contacts = new BindingList<Contact>();
        BindingSource bindingSource = new BindingSource();

        DataGridView dgvContacts;
        Button btnAdd, btnDetails, btnDelete;
        Label lblStatus;
        public Form1()
        {
            InitializeComponent();
            this.Text = "Мои контакты";
            this.Size = new Size(600, 450);

            bindingSource.DataSource = contacts;

            contacts.Add(new Contact { Name = "Анна", City = "Минск", Phone = "+375291112233" });
            contacts.Add(new Contact { Name = "Иван", City = "Гродно", Phone = "+375332223344" });
            contacts.Add(new Contact { Name = "Мария", City = "Брест", Phone = "+375443334455" });

            dgvContacts = new DataGridView();
            dgvContacts.Dock = DockStyle.Top;
            dgvContacts.Height = 250;
            dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContacts.DataSource = bindingSource;
            dgvContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContacts.AllowUserToAddRows = false;
            this.Controls.Add(dgvContacts);

            btnAdd = new Button { Text = "Добавить", Location = new Point(20, 270), Width = 100 };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnDetails = new Button { Text = "Подробности", Location = new Point(130, 270), Width = 100 };
            btnDetails.Click += BtnDetails_Click;
            this.Controls.Add(btnDetails);

            btnDelete = new Button { Text = "Удалить", Location = new Point(240, 270), Width = 100 };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            lblStatus = new Label { Text = "Готово", Location = new Point(20, 320), AutoSize = true };
            this.Controls.Add(lblStatus);
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Form2 addForm = new Form2();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                contacts.Add(addForm.NewContact);
                lblStatus.Text = "Контакт успешно добавлен";
                MessageBox.Show("Контакт добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDetails_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Выберите контакт из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Contact selected = (Contact)dgvContacts.CurrentRow.DataBoundItem;

            Form3 detailsForm = new Form3(selected);
            detailsForm.Show();
            lblStatus.Text = "Открыта информация о контакте";
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Выберите контакт для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот контакт?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Contact selected = (Contact)dgvContacts.CurrentRow.DataBoundItem;
                contacts.Remove(selected);
                lblStatus.Text = "Контакт удален";
                MessageBox.Show("Контакт удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
