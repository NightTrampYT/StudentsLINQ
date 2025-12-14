namespace StudentsLINQ;

public class Program
{
    
    
    public static void Main()
    {
        string[] groups = [];
        List<Student> students = new List<Student>
        {
            new Student {Age = 29, GroupID = "Сигма", Mark = 76},
            new Student {Age = 23, GroupID = "Бета", Mark = 78},
            new Student {Age = 25, GroupID = "Бета", Mark = 85},
            new Student {Age = 24, GroupID = "Альфа", Mark = 83},
            new Student {Age = 26, GroupID = "Сигма", Mark = 78},
            new Student {Age = 27, GroupID = "Сигма", Mark = 90},
            new Student {Age = 26, GroupID = "Бета", Mark = 87},
            new Student {Age = 21, GroupID = "Альфа", Mark = 67},
            new Student {Age = 20, GroupID = "Омега", Mark = 97},
        };

        foreach (var student in students)
        {
            if (!groups.Contains(student.GroupID))
            {
                Student[] groupStudents = students.Where(s => s.GroupID == student.GroupID).ToArray();
                Console.WriteLine($"Группа {student.GroupID}");
                Console.WriteLine($"- Количество студентов: {groupStudents.Length}");
                Console.WriteLine($"- Средний возраст: {groupStudents.Sum(s => s.Age)/groupStudents.Length}");
                Console.WriteLine($"- Максимальный балл: {groupStudents.Max(s => s.Mark)}\n");
            }
        }
    }
}