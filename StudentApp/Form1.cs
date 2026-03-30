using System;
using System.Windows.Forms;

namespace StudentApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Student student1 = new Student();
            Student student2 = new Student("Петр");
            Student student3 = new Student("Мария", 20);

            listBoxStudents.Items.Add(student1.PrintInfo());
            listBoxStudents.Items.Add(student2.PrintInfo());
            listBoxStudents.Items.Add(student3.PrintInfo());
        }

        public class Student
        {
            public string name;
            public int age;

            public Student() : this("Иван", 18)
            {
            }

            public Student(string name) : this(name, 18)
            {
            }

            public Student(string name, int age)
            {
                this.name = name;
                this.age = age;
            }

            public string PrintInfo()
            {
                return $"Имя: {name}, Возраст: {age}";
            }
        }
    }
}