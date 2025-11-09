namespace DbTool.Shared;
public class SqlConnParam {
    public string Server { get; set; }
    public string Database { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }

    public SqlConnParam() {
        string connstr = $"Server={Server};Database={Database};User Id={Username};Password={Password};TrustServerCertificate=True;";
    }
}
    
/*
    string connectionString = "Server={0};Database={1};User Id={2};Password={3};TrustServerCertificate=True;";
*/