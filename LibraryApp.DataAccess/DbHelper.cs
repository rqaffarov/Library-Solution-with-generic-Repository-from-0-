using System.Configuration;

namespace LibraryApp.DataAccess
{
    public static class DbHelper
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["LibraryConn"].ConnectionString;
    }
}