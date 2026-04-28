using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Prakt16
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Student> studList = new List<Student>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e) //Кнопка добавить в список
        {
            string input = txtInput.Text.Trim();
            string groupText = comboBoxGroup.Text;
            lst_box.FontSize = 20;
            if (!string.IsNullOrEmpty(input) && !string.IsNullOrEmpty(groupText))
            {
                Student student = new Student("", "");
                student.Name = input;
                student.Group = groupText;

                var list = from temp in studList where temp.Name.ToLower() == input.ToLower() && temp.Group.ToLower() == groupText.ToLower() select temp;

                if (list.Count() == 0)
                {
                    lst_box.Items.Add(student.ToString());
                    studList.Add(student);

                    txtInput.Clear();
                    comboBoxGroup.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show("Такой студент уже есть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_lst(object sender, RoutedEventArgs e) //Кнопка очистить список
        {
            lst_box.Items.Clear();
            studList.Clear();
        }

        private void Sort_Click(object sender, RoutedEventArgs e) //Кнопка сортировать список
        {
            if (comboBoxSort.SelectedIndex == 0)
            {
                var sortedList = studList.OrderBy(x => x.Name).ToList();
                lst_box.Items.Clear();

                foreach (var item in sortedList)
                {
                    lst_box.Items.Add(item.ToString());
                }
            }
            else if (comboBoxSort.SelectedIndex == 1)
            {
                var sortedList = studList.OrderBy(x => x.Group).ToList();
                lst_box.Items.Clear();

                foreach (var item in sortedList)
                {
                    lst_box.Items.Add(item.ToString());
                }
            }
        }

        private void Filter_Click(object sender, RoutedEventArgs e) //Кнопка фильтрация списка
        {
            if (comboboxFilter.SelectedIndex == 0)
            {
                var list = from temp in studList where temp.Name.StartsWith("А") || temp.Name.StartsWith("а") select temp;
                lst_box.Items.Clear();
                foreach (var item in list)
                {
                    lst_box.Items.Add(item.ToString());
                }
            }
            else if (comboboxFilter.SelectedIndex == 1)
            {
                var list = from temp in studList where temp.Group.StartsWith("П") || temp.Group.StartsWith("п") select temp;
                lst_box.Items.Clear();
                foreach (var item in list)
                {
                    lst_box.Items.Add(item.ToString());
                }
            }
        }
        private void DelSelect_Click(object sender, RoutedEventArgs e) // Кнопка удалить выбранный элемент
        {
            if (lst_box.SelectedIndex != -1)
            {
                int index = lst_box.SelectedIndex;
                studList.RemoveAt(index);
                lst_box.Items.Clear();
                foreach (var item in studList)
                {
                    lst_box.Items.Add(item.ToString());
                }
            }
        }
    }
}
