namespace servis.Models
{
    public class Student 
    {
        public int Id{ get;set;}
        public string name {get;set;}
        public  int vize {get;set;}
        public int final {get;set;}

        public double Average=>(vize*0.4)+(final*0.6);
    }
}