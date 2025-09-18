
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Kursova
{
    public class Institution
    {
        public string Name { get; set; }
        public List<Group<string>> Groups { get; set; }

        public Institution(string name)
        {
            Name = name;
            Groups = new List<Group<string>>();
        }

        public void AddGroup(Group<string> group)
        {
            Groups.Add(group);
        }

        public void SortGroupsByName()
        {
            Groups = Groups.OrderBy(g => g.GroupName).ToList();
        }

        public void SortGroupsByStudentCount()
        {
            Groups = Groups.OrderBy(g => g.Students.Count).ToList();
        }

        public override string ToString()
        {
            return $"Institution: {Name}, Groups: {Groups.Count}";
        }
    }

    public class Group<T> where T : class
    {
        public string GroupName { get; set; }
        public List<Student> Students { get; set; }
        public T AdditionalInfo { get; set; }

        public Group(string groupName, T additionalInfo)
        {
            GroupName = groupName;
            Students = new List<Student>();
            AdditionalInfo = additionalInfo;
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void RemoveStudent(Student student)
        {
            Students.Remove(student);
        }

        public override string ToString()
        {
            return $"Group: {GroupName}, Students: {Students.Count}";
        }
    }

    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string StudentId { get; set; }

        public Student(string firstName, string lastName, string studentId)
        {
            FirstName = firstName;
            LastName = lastName;
            StudentId = studentId;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName} (ID: {StudentId})";
        }
    }
}
