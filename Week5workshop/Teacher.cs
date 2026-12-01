namespace Week5workshop;

class Teacher
    {
        public string Name { get; set; }

        public Teacher(string name)
        {
            Name = name;
        }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        public void SalaryInfo()
        {
            Console.WriteLine("Teacher salary information.");
        }
    }

    class NepaliTeacher : Teacher
    {
        public NepaliTeacher(string name) : base(name)
        {
        }

        public override void Teaching()
        {
            Console.WriteLine("Teacher teaches in Nepali");
        }
    }

    class EnglishTeacher : Teacher
    {
        public EnglishTeacher(string name) : base(name)
        {
        }

        // Teaching() is inherited without overriding.
    }

    
