namespace PeopleApp.Models
{
    public struct Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public override string ToString() => $"{Name} ({Age})";

        public Person(string name, int age) : this()
        {
            Name = name;
            Age = age;
        }
    }
}
