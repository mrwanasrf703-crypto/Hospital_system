namespace ConsoleApp16
{

     class Program
    {

        List<Patient> patients = new List<Patient>();
        List<Doctor> doctors = new List<Doctor>();
        List<Nurse> nurses = new List<Nurse>();
        List<Appointment> appointments = new List<Appointment>();
        List<Room> rooms = new List<Room>();

        void AddPatient()
        {
            Console.Write("Enter patient name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter patient ID: ");
            int id = int.Parse(Console.ReadLine());

            patients.Add(new Patient(name, age, id));
        }

        void AddDoctor()
        {
            Console.Write("Enter doctor name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter doctor ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter specialty: ");
            string specialty = Console.ReadLine();
            doctors.Add(new Doctor(name, age, id, specialty));
        }

        void AddNurse() 
        {
            Console.Write("Enter nurse name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter nurse ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter department: ");
            string department = Console.ReadLine();
            nurses.Add(new Nurse(name, age, id, department));
        }

        void AddAppointment()
        {
            Console.Write("Enter patient ID: ");
            int patientID = int.Parse(Console.ReadLine());
            Console.Write("Enter doctor ID: ");
            int doctorID = int.Parse(Console.ReadLine());
            Console.Write("Enter appointment date and time (yyyy-MM-dd HH:mm): ");
            DateTime dateTime = DateTime.ParseExact(Console.ReadLine(), "yyyy-MM-dd HH:mm", null);
            Patient patient = patients.FirstOrDefault(p => p.PatientID == patientID);
            Doctor doctor = doctors.FirstOrDefault(d => d.EmployeeID == doctorID);
            if (patient != null && doctor != null)
            {
                appointments.Add(new Appointment(patient, doctor, dateTime));
                Console.WriteLine("Appointment added successfully.");
            }
            else
            {
                Console.WriteLine("Invalid patient or doctor ID.");
            }
        }

        void AddRoom()
        {
            Console.Write("Enter room number: ");
            int roomNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter department: ");
            string department = Console.ReadLine();
            Console.Write("Enter patient ID (or leave blank if none): ");
            string patientIDInput = Console.ReadLine();
            Patient patient = null;
            if (!string.IsNullOrEmpty(patientIDInput))
            {
                int patientID = int.Parse(patientIDInput);
                patient = patients.FirstOrDefault(p => p.PatientID == patientID);
                if (patient == null)
                {
                    Console.WriteLine("Invalid patient ID. Room will be added without a patient.");
                }
            }
            rooms.Add(new Room() { RoomNumber = roomNumber, Department = department, Patient = patient });
            Console.WriteLine("Room added successfully.");
        }
        static void Main(string[] args)
        {
            Program program = new Program();
            program.AddPatient();
            program.AddDoctor();
            program.AddNurse();
            program.AddAppointment();
            program.AddRoom();


            //---------------------------------------------------------
            Console.WriteLine("Hello, World!");
            Person p1 = new Patient("Ali", 25, 101);
            Person p2 = new Doctor("Sara", 40, 201, "Cardiology");
            Person p3 = new Nurse("Mona", 30, 301, "ER");
            Person p4 = new Doctor("Ahmed", 45, 202, "Neurology");
            Person p5 = new Patient("Omar", 35, 102);
            Person p6 = new Doctor("Layla", 38, 203, "Pediatrics");
            Person[] people = new Person[] { p1, p2, p3, p4, p5, p6 };

            foreach (Person person in people)
            {
                person.DisplayInfo();
                Console.WriteLine();
            }

            //--------------------------------------------------------
            List<Appointment> appointments = new List<Appointment>();
            appointments.Add(new Appointment((Patient)p1, (Doctor)p2, new DateTime(2026, 3, 5, 10, 0, 0)));
            appointments.Add(new Appointment((Patient)p1, (Doctor)p2, new DateTime(2026, 3, 6, 14, 0, 0)));
            appointments.Add(new Appointment((Patient)p5, (Doctor)p4, new DateTime(2026, 3, 7, 9, 0, 0)));
            appointments.Add(new Appointment((Patient)p5, (Doctor)p6, new DateTime(2026, 3, 8, 11, 0, 0)));
            foreach (Appointment app in appointments)
            {
                app.DisplayAppointmentInfo();
            }

            //----------------------------------------------------------------------
            List<Room> rooms = new List<Room>();
            rooms.Add(new Room() { RoomNumber = 101, Department = "Cardiology", Patient = (Patient)p1 });
            rooms.Add(new Room() { RoomNumber = 102, Department = "Neurology", Patient = (Patient)p5 });
            foreach (Room room in rooms)
            {
                room.DisplayRoomInfo();
            }
            //----------------------------------------------------------------------



        }

    }
}
