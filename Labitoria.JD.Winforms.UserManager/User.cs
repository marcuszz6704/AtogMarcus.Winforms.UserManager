using SQLite;

namespace Labitoria.JD.Winforms.UserManager
    
{
    public class User
    {
     
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [Indexed]
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
