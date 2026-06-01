using System.Configuration;

public static class DbConfig
{
    public static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["MedListDB"].ConnectionString;
}
