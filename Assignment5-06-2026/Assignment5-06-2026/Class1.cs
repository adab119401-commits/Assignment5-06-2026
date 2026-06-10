using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Assignment5_06_2026
{
    public class StudentRegistration
    {
        string _firstName;
        string _lastName;
        int _age;
        string _gender;
        string _email;
        string _phoneNumber;
        string _address;
        string _studentID;
        string _course;
        string _department;
        string _year;

        public StudentRegistration(string FirstName, string LastName, int Age, string Gender, string email, string PhoneNumber, string Address, string StudentID, string Course, string Department, string Year)
        {
            _firstName = FirstName;
            _lastName = LastName;
            _age = Age;
            _gender = Gender;
            _email = email;
            _phoneNumber = PhoneNumber;
            _address = Address;
            _studentID = StudentID;
            _course = Course;
            _department = Department;
            _year = Year;
        }

        public StudentRegistration()
        {
        }

        public void RegisterStudent()
        {
            Console.WriteLine("STUDENT REGISTRATION");
            Console.WriteLine("*******************************************************************************************");
            Console.WriteLine("Welcome to the Student Registration Page");
            Console.WriteLine("*******************************************************************************************");
            Console.WriteLine("What is your FirstName?");
            _firstName = Console.ReadLine();
            Console.WriteLine("What is your LastName?");
            _lastName = Console.ReadLine();
            Console.WriteLine("How old are you?");
            _age = int.Parse(Console.ReadLine());
            Console.WriteLine("What is your gender?");
            _gender = Console.ReadLine();
            Console.WriteLine("Please enter your email address");
            _email = Console.ReadLine();
            Console.WriteLine("Please enter your phone number");
            _phoneNumber = Console.ReadLine();
            Console.WriteLine("Please enter your home address");
            _address = Console.ReadLine();
            Console.WriteLine("What is your Student ID number?");
           _studentID = Console.ReadLine();
            Console.WriteLine("What course are you studying?");
            _course = Console.ReadLine();
            Console.WriteLine("What department are you in?");
            _department = Console.ReadLine();
            Console.WriteLine("What year are you in?");
            _year = Console.ReadLine();
        }
        public void DisplayStudentDetails()
            {
            Console.WriteLine("STUDENT REGISTRATION");
            Console.WriteLine("==========================================================================================");
            Console.WriteLine("==========================================================================================");
            Console.WriteLine("These are your details");
            Console.WriteLine("==========================================================================================");
            Console.WriteLine("==========================================================================================");
            Console.WriteLine($"FirstName: {_firstName}");
            Console.WriteLine($"LastName: {_lastName}");
            Console.WriteLine($"Age : {_age}");
            Console.WriteLine($"Gender: {_gender}");
            Console.WriteLine($"Email address: {_email}");
            Console.WriteLine($"Phone number: {_phoneNumber}");
            Console.WriteLine($"Home address: {_address}");
            Console.WriteLine($"Student ID number: {_studentID}");
            Console.WriteLine($"Course  studying: {_course}");
            Console.WriteLine($"Department : {_department}");
            Console.WriteLine($"Year : {_year}");
}
    }
}
