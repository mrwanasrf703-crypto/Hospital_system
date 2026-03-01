using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    class Patient : Person 
    {
        public int PatientID { get; set; }
        public Patient(string name, int age, int patientID) : base(name, age)
        {
            PatientID = patientID;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Patient ID: {PatientID}, Name: {Name}, Age: {Age}");
        }

    }

    class Employee : Person
    {
        public int EmployeeID { get; set; }
        public Employee(string name, int age, int employeeID) : base(name, age)
        {
            EmployeeID = employeeID;
        }
        public override void DisplayInfo()
        {
             Console.WriteLine($"Employee ID: {EmployeeID}, Name: {Name}, Age: {Age}");
        }
    }

    class Doctor : Employee
    {
        public string Specialty { get; set; }
        public Doctor(string name, int age, int employeeID, string specialty) : base(name, age, employeeID)
        {
            Specialty = specialty;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Doctor ID: {EmployeeID}, Name: {Name}, Age: {Age}, Specialty: {Specialty}");
        }
    }

    class Nurse : Employee
    {
        public string Department { get; set; }
        public Nurse(string name, int age, int employeeID, string department) : base(name, age, employeeID)
        {
            Department = department;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Nurse ID: {EmployeeID}, Name: {Name}, Age: {Age}, Department: {Department}");
        }
    }


    class Appointment 
    {
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime AppointmentDate { get; set; }
        public Appointment(Patient patient, Doctor doctor, DateTime appointmentDate)
        {
            Patient = patient;
            Doctor = doctor;
            AppointmentDate = appointmentDate;
        }
        public void DisplayAppointmentInfo()
        {
            Console.WriteLine($"Appointment for {Patient.Name} with Dr. {Doctor.Name} on {AppointmentDate}");
        }
    }

    class Room
    {
        public int RoomNumber { get; set; }
        public string Department { get; set; }
        public Patient Patient { get; set; } 

        public Room(int roomNumber, string department)
        {
            RoomNumber = roomNumber;
            Department = department;
            Patient = null;
        }

        public Room()
        {
        }

        public void AssignPatient(Patient p)
        {
            Patient = p;
        }

        public void DisplayRoomInfo()
        {
            if (Patient != null)
                Console.WriteLine($"Room {RoomNumber} ({Department}) assigned to {Patient.Name}");
            else
                Console.WriteLine($"Room {RoomNumber} ({Department}) is empty");
        }
    }
}
