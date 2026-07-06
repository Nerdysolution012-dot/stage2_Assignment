using StudentRecordAPI.Model;

namespace StudentRecordAPI.Data
{
    public static class Seeder
    {
        public static void SeedData(AppDbContext context)
        {
            if (!context.Students.Any())
            {
                var students = new List<Student>
{
    new Student
    {
        FullName = "Adebayo Johnson",
        Email = "adebayo.johnson@example.com",
        Age = 22,
        EnrolmentDate = new DateTime(2024, 1, 15)
    },
    new Student
    {
        FullName = "Chioma Okafor",
        Email = "chioma.okafor@example.com",
        Age = 24,
        EnrolmentDate = new DateTime(2024, 2, 10)
    },
    new Student
    {
        FullName = "Tunde Balogun",
        Email = "tunde.balogun@example.com",
        Age = 21,
        EnrolmentDate = new DateTime(2024, 3, 5)
    },
    new Student
    {
        FullName = "Aisha Bello",
        Email = "aisha.bello@example.com",
        Age = 23,
        EnrolmentDate = new DateTime(2024, 4, 12)
    },
    new Student
    {
        FullName = "Emeka Nwosu",
        Email = "emeka.nwosu@example.com",
        Age = 25,
        EnrolmentDate = new DateTime(2024, 5, 20)
    },
    new Student
    {
        FullName = "Zainab Musa",
        Email = "zainab.musa@example.com",
        Age = 20,
        EnrolmentDate = new DateTime(2024, 6, 8)
    },
    new Student
    {
        FullName = "Daniel Adewale",
        Email = "daniel.adewale@example.com",
        Age = 26,
        EnrolmentDate = new DateTime(2024, 7, 18)
    },
    new Student
    {
        FullName = "Blessing Eze",
        Email = "blessing.eze@example.com",
        Age = 22,
        EnrolmentDate = new DateTime(2024, 8, 3)
    },
    new Student
    {
        FullName = "Samuel Ibrahim",
        Email = "samuel.ibrahim@example.com",
        Age = 27,
        EnrolmentDate = new DateTime(2024, 9, 14)
    },
    new Student
    {
        FullName = "Maryam Yusuf",
        Email = "maryam.yusuf@example.com",
        Age = 21,
        EnrolmentDate = new DateTime(2024, 10, 1)
    }
};

                context.Students.AddRange(students);
                context.SaveChanges();
            }
        }
    }
}
