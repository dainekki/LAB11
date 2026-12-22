using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form3 : Form
    {
        public Form3(Contact contact)
        {
            InitializeComponent();
            lblName.Text = "Имя: " + contact.Name;
            lblCity.Text = "Город: " + contact.City;
            lblPhone.Text = "Телефон: " + contact.Phone;
        }
    }
}
