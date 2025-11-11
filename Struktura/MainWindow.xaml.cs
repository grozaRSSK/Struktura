using System;
using System.Collections.Generic;
using System.Media;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Struktura
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private LectureManager _lectureManager;
        private MediaPlayer mediaPlayer;
        private SoundPlayer soundPlayer = new SoundPlayer();
        public MainWindow()
        {
            InitializeComponent();
            _lectureManager = new LectureManager();
            InitializeSampleData();
            DisplayLectures();
            mediaPlayer = new MediaPlayer();
        }

        private void InitializeSampleData()  // инициализация  данных
        {
            _lectureManager.AddLecture("ЭВМ", "Губин А.Т.", "37", 72);
            _lectureManager.AddLecture("Физика", "Чулаева Г.Н.", "43", 130);
            _lectureManager.AddLecture("Химия", "Мазанова И.А.", "39", 92);
            _lectureManager.AddLecture("ОАиП", "Афанасьев Д.А.", "25", 136);
            _lectureManager.AddLecture("ОСиС", "Цвыгун В.Н.", "9", 84);
        }

        private void DisplayLectures() // обновление лекций
        {
            LecturesGrid.ItemsSource = _lectureManager.GetAllLectures();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e) // добавление лекции
        {
            string subject = SubjectTextBox.Text.Trim();
            string lecturer = LecturerTextBox.Text.Trim();
            string room = RoomTextBox.Text.Trim();
            string hoursText = HoursTextBox.Text.Trim();

            if (!Lecture.IsValidSubject(subject))
            {
                MessageBox.Show("Предмет должен содержать только буквы, пробелы, точки и тире");
                return;
            }

            if (!Lecture.IsValidLecturer(lecturer))
            {
                MessageBox.Show("ФИО лектора должно содержать только буквы, пробелы и точки");
                return;
            }

            if (!int.TryParse(hoursText, out int hours) || !Lecture.IsValidHours(hours))
            {
                MessageBox.Show("Введите корректное количество часов (положительное число)");
                return;
            }

            if (string.IsNullOrEmpty(room))
            {
                MessageBox.Show("Введите номер аудитории");
                return;
            }

            var lecture = new Lecture(subject, lecturer, room, hours);
            if (_lectureManager.AddLecture(lecture))
            {
                DisplayLectures();
                SubjectTextBox.Clear();
                LecturerTextBox.Clear();
                RoomTextBox.Clear();
                HoursTextBox.Clear();
            }


        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e) // удаление выбранной лекции
        {
            if (LecturesGrid.SelectedItem is Lecture selectedLecture)
            {
                _lectureManager.RemoveLecture(selectedLecture);
                DisplayLectures();
            }
            else
            {
                MessageBox.Show("Выберите лекцию для удаления");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e) // поиск лекторов
        {
            string roomNumber = SearchRoomTextBox.Text.Trim();

            if (string.IsNullOrEmpty(roomNumber))
            {
                MessageBox.Show("Введите номер аудитории");
                return;
            }

            var lecturers = _lectureManager.GetLecturersByRoom(roomNumber);

            if (lecturers.Count > 0)
            {
                string result = $"Лекторы в аудитории {roomNumber}:\n{string.Join("\n", lecturers)}";
                MessageBox.Show(result);
                SearchRoomTextBox.Clear();
            }
            else
            {
                MessageBox.Show($"В аудитории {roomNumber} лекторы не найдены");
                SearchRoomTextBox.Clear();
            }
        }


        private void ClearButton_Click(object sender, RoutedEventArgs e) // очистить
        {
            SubjectTextBox.Clear();
            LecturerTextBox.Clear();
            RoomTextBox.Clear();
            HoursTextBox.Clear();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e) // посхалка
        {
            try
            {
                soundPlayer.SoundLocation = @"C:\Users\исп-31\Desktop\Пр 8 Громов А. ИСП-31\Struktura\Struktura\Юдаев-А.Н.-начало.wav";
                soundPlayer.Load(); // Явно загружаем файл
                soundPlayer.Play(); // Проигрывает файл только один раз
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке аудио: {ex.Message}");
            }
        }
        private void Опрограмме_Click(object sender, RoutedEventArgs e) // о программе
        {
            MessageBox.Show("Выполнил Громов Андрей Васильевич, Вариант - 6, Реализовать расчет задачи: " +
            "\r\nЗаполнить таблицу на 5 предметов с полями: предмет, ФИО лектора, номер аудитории, кол - во часов в семестре.Вывести результат на экран." +
            "\r\nВывести список лекторов работающих в заданной аудитории. ");
        }
        private void Выход_Click(object sender, RoutedEventArgs e) // Выход
        {
            this.Close();
        }


    }
}
