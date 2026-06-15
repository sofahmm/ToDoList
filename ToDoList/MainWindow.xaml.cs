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

namespace ToDoList
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class TaskItem
        {
            public string Name;
            public string Priority;
            public bool IsCompleted;
            public string DisplayText => $"{(IsCompleted ? "[X]" : "[ ]")} {Name} ({Priority})";
        }
        private List<TaskItem> allTasks = new List<TaskItem>();
        public MainWindow()
        {
            InitializeComponent();

            allTasks.Add(new TaskItem { Name = "Купить продукты", Priority = "Высокий", IsCompleted = false });
            allTasks.Add(new TaskItem { Name = "Сделать уроки", Priority = "Низкий", IsCompleted = true });
            allTasks.Add(new TaskItem { Name = "Позвонить маме", Priority = "Высокий", IsCompleted = false });

            UpdateDisplay();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            string taskName = TaskNameTb.Text.Trim();//получаем название задачи

            if (string.IsNullOrWhiteSpace(taskName) == true)
            {
                MessageBox.Show("Введите название задачи", "Ошибка", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem selectedPriority = (ComboBoxItem)PriorityCmb.SelectedItem; //получаем выбранный приоритет
            string priority = selectedPriority.Content.ToString(); //преобразовываем приоритет в строку

            //создаем новую задачу
            TaskItem newTask = new TaskItem
            {
                Name = taskName,
                Priority = priority,
                IsCompleted = false
            };

            //добавляем новую задачу в список задач
            allTasks.Add(newTask);
            TaskNameTb.Clear();

            UpdateDisplay();

        }

        private void CompleteBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SortBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        //Тут получаем отфильтрованный список задач
        private List<TaskItem> GetFiltredTasks()
        {
            List<TaskItem> result = new List<TaskItem>();

            foreach (var task in allTasks)
            {
                if(FilterAllRbtn.IsChecked == true)
                    result.Add(task);
                else if(FilterHighRbtn.IsChecked == true && task.Priority == "Высокий")
                    result.Add(task);
                else if (FilterHighRbtn.IsChecked == true && task.Priority == "Средний")
                    result.Add(task);
                else if (FilterHighRbtn.IsChecked == true && task.Priority == "Низкий")
                    result.Add(task);
            }
            return result;
        }


        private void FilterAllRbtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {

            //применяем фильтр
            List<TaskItem> filteredTasks = GetFiltredTasks();

            //очищаем ListBox и заполняем
            TaskLb.Items.Clear();
            foreach (var task in filteredTasks)
            {
                TaskLb.Items.Add(task.DisplayText);
            }

            //обновление счетчика
        }
    }
}
