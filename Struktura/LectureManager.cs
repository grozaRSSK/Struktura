namespace Struktura
{
    public struct Lecture
    {
        public string Subject { get; set; } // название предмета
        public string Lecturer { get; set; } // ФИО преподавателя
        public string Room { get; set; } // Аудитория
        public int Hours { get; set; } // Кол-во часов

        /// <summary>
        /// Конструктор для создания экземпляра 
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="lecturer"></param>
        /// <param name="room"></param>
        /// <param name="hours"></param>
        public Lecture(string subject, string lecturer, string room, int hours)
        {
            Subject = subject;
            Lecturer = lecturer;
            Room = room;
            Hours = hours;
        }

        /// <summary>
        /// Переопределение метода для строкового представления лекции
        /// </summary>
        /// <returns> Строковое представление лекции </returns>
        public override string ToString()
        {
            return $"{Subject} - {Lecturer} ({Room}) - {Hours} часов";
        }

        /// <summary>
        /// Метод для проверки предмета (только буквы, пробелы, точки, тире)
        /// </summary>
        /// <param name="subject"></param>
        /// <returns> true - если предмет валиден, false - если не валиден </returns>
        public static bool IsValidSubject(string subject)
        {
            if (string.IsNullOrEmpty(subject)) return false;

            for (int i = 0; i < subject.Length; i++)
            {
                char c = subject[i];
                if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-')
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Метод для проверки ФИО лектора (только буквы, пробелы, точки)
        /// </summary>
        /// <param name="lecturer"></param>
        /// <returns> true - если ФИО валидно, false - если не валидно </returns>
        public static bool IsValidLecturer(string lecturer)
        {
            if (string.IsNullOrEmpty(lecturer)) return false;

            for (int i = 0; i < lecturer.Length; i++)
            {
                char c = lecturer[i];
                if (!char.IsLetter(c) && c != ' ' && c != '.')
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Метод для проверки часов (положительное число)
        /// </summary>
        /// <param name="hours"></param>
        /// <returns> true - если количество часов валидно, false - если не валидно </returns>
        public static bool IsValidHours(int hours)
        {
            return hours > 0;
        }

        /// <summary>
        /// Метод для проверки валидности всех полей
        /// </summary>
        public bool IsFullyValid => IsValidSubject(Subject) && IsValidLecturer(Lecturer) && IsValidHours(Hours) && !string.IsNullOrEmpty(Room);
    }
    // Класс для управления лекциями
    public class LectureManager
    {
        private List<Lecture> _lectures;

        /// <summary>
        /// Конструктор менеджера лекций
        /// Инициализирует пустой список лекций
        /// </summary>
        public LectureManager()
        {
            _lectures = new List<Lecture>();
        }

        /// <summary>
        /// Добавление лекции с проверкой
        /// </summary>
        /// <param name="lecture"></param>
        /// <returns> true - если лекция добавлена, false - если лекция не прошла валидацию </returns>
        public bool AddLecture(Lecture lecture)
        {
            if (lecture.IsFullyValid)
            {
                _lectures.Add(lecture);
                return true;
            }
            return false;
        }
        /// <summary>
        /// Удаление лекции
        /// </summary>
        /// <param name="lecture"></param>
        public void RemoveLecture(Lecture lecture)
        {
            _lectures.Remove(lecture);
        }

        /// <summary>
        /// Получение копии лекций
        /// </summary>
        /// <returns> Копия списка всех лекций </returns>
        public List<Lecture> GetAllLectures()
        {
            return new List<Lecture>(_lectures);
        }

        /// <summary>
        /// Перегрузка метода
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="lecturer"></param>
        /// <param name="room"></param>
        /// <param name="hours"></param>
        /// <returns> true - если лекция добавлена, false - если лекция не прошла валидацию </returns>
        public bool AddLecture(string subject, string lecturer, string room, int hours)
        {
            var lecture = new Lecture(subject, lecturer, room, hours);
            return AddLecture(lecture);
        }

        /// <summary>
        /// Получение уникальных лекторов по аудитории
        /// </summary>
        /// <param name="room"></param>
        /// <returns> Список уникальных лекторов, преподающих в указанной аудитории </returns>
        public List<string> GetLecturersByRoom(string room)
        {
            var result = new List<string>();

            for (int i = 0; i < _lectures.Count; i++)
            {
                var lecture = _lectures[i];
                if (lecture.Room == room)
                {
                    bool found = false;
                    for (int j = 0; j < result.Count; j++)
                    {
                        if (result[j] == lecture.Lecturer)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        result.Add(lecture.Lecturer);
                    }
                }
            }
            return result;
        }
    }
}