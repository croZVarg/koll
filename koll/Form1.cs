using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        List<School> schools = new List<School>();
        string filePath = "data.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(filePath))
            {
                School s1 = new School("Школа №1");
                s1.Add(new Student("Абаев Георгий", 7, 3.4));
                s1.Add(new Student("Иванов Иван", 3, 4.8));
                s1.Add(new Student("Петрова Анна", 10, 4.5));

                School s2 = new School("Гимназия №5");
                s2.Add(new Student("Сидоров Петр", 7, 4.9));
                s2.Add(new Student("Козлова Мария", 5, 3.9));

                schools.Add(s1);
                schools.Add(s2);
                SaveToFile();
            }
            else
            {
                LoadFromFile();
            }

            UpdateSchoolsComboBox();
        }

        private void UpdateSchoolsComboBox()
        {
            cbSchools.DataSource = null;
            cbSchools.DataSource = schools;
            if (schools.Count > 0)
            {
                cbSchools.SelectedIndex = 0;
                ShowCurrentSchoolStudents();
            }
        }

        private void ShowCurrentSchoolStudents()
        {
            School selectedSchool = cbSchools.SelectedItem as School;
            if (selectedSchool != null)
            {
                dgvMain.DataSource = null;
                dgvMain.DataSource = selectedSchool.listStudents;
            }
        }

        private void cbSchools_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowCurrentSchoolStudents();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ShowCurrentSchoolStudents();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            School selectedSchool = cbSchools.SelectedItem as School;
            if (selectedSchool == null) return;
                string fio = tbFio.Text;
                int grade = int.Parse(tbGrade.Text);
                double perf = double.Parse(tbPerf.Text);

                if (grade < 1 || grade > 11)
                {
                    MessageBox.Show("Класс должен быть от 1 до 11!");
                    return;
                }

                Student newSt = new Student(fio, grade, perf);
                selectedSchool.Add(newSt);
                ShowCurrentSchoolStudents();

                tbFio.Clear();
                tbGrade.Clear();
                tbPerf.Clear();
        }

        private void btnPass_Click(object sender, EventArgs e)
        {
            if (dgvMain.CurrentRow != null)
            {
                Student st = dgvMain.CurrentRow.DataBoundItem as Student;
                if (st != null)
                {
                    st.Pass();
                    dgvMain.Refresh();
                }
            }
        }

        private void SaveToFile()
        {
            List<string> lines = new List<string>();
            foreach (var school in schools)
            {
                foreach (var st in school.listStudents)
                {
                    lines.Add($"{school.Name};{st.FIO};{st.Grade};{st.Performance}");
                }
            }
            File.WriteAllLines(filePath, lines);
        }

        private void LoadFromFile()
        {
            if (!File.Exists(filePath)) return;

            schools.Clear();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length == 4)
                {
                    string schoolName = parts[0];
                    string fio = parts[1];
                    int grade = int.Parse(parts[2]);
                    double perf = double.Parse(parts[3]);
                    School school = schools.FirstOrDefault(s => s.Name == schoolName);
                    if (school == null)
                    {
                        school = new School(schoolName);
                        schools.Add(school);
                    }
                    school.Add(new Student(fio, grade, perf));
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveToFile();
            MessageBox.Show("Данные сохранены в файл!");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadFromFile();
            UpdateSchoolsComboBox();
            MessageBox.Show("Данные загружены из файла!");
        }

        private void dgvMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbFio_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPerf_TextChanged(object sender, EventArgs e)
        {

        }
    }

    }
}