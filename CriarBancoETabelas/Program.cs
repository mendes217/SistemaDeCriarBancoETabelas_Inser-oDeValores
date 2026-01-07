using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace teste
{
    public static class Conexao
    {
       private static string connection= "Data Source=DESKTOP-OTU2M0A\\SQLEXPRESS;" +
        "Integrated Security=True;" +
        "TrustServerCertificate=True;";

        public static string Master => connection + "Initial Catalog=master;";
        public static string Banco (string name) =>connection + $"Initial Catalog={name};";

    }
    public class  Criacao
    {
        public const string name = "fim_Era";
        public const string tabela = "pessoas";

        public void CCC()
        {
            Banco();
            Tabelas();
        }

      private static void Banco()
      {
            string sql = $@"IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{name}')
             CREATE DATABASE {name}";
            using (SqlConnection con = new SqlConnection(Conexao.Master))
            {
                try
                {

                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Banco criado com sucesso");
                    }

                }
                catch (SqlException erro)
                {

                    Console.WriteLine( erro);
                }
            }

      }
        private static void Tabelas()
        {
            string sql = $@"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '{tabela}')CREATE TABLE {tabela} (
            Id INT IDENTITY(1,1) PRIMARY KEY,
            Nome NVARCHAR(100) NOT NULL,
            Idade INT NOT NULL
            )";
            using (SqlConnection con = new SqlConnection(Conexao.Banco(name)))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Tabela criada com sucesso");
                    }
                }
                catch (SqlException erro)
                {
                    Console.WriteLine( erro);
                }
            }
        }

    }

    public class inserir
    {
        public const string name = "fim_Era";
        public void iii(string a, int b)
        {
            insert(a, b);
        }
        private void insert(string Nome, int Idade) 
        { 
            string str = "INSERT INTO pessoas (Nome, Idade)  Values (@Nome, @Idade)";
            using (SqlConnection con = new SqlConnection(Conexao.Banco(name)))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(str, con))
                    {
                        cmd.Parameters.AddWithValue("@Nome", Nome);
                        cmd.Parameters.AddWithValue("@Idade", Idade);
                        cmd.ExecuteNonQuery();

                    }
                    Console.WriteLine("Valores inserido com sucesso!");

                }
                catch (SqlException erro)
                {

                    Console.WriteLine( erro);
                }
            }
        }
    }
    public class program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Digite seu nome:"); 
            string a = Console.ReadLine();
            Console.WriteLine("Digite a sua Idade:"); 
            int b = int.Parse(Console.ReadLine());
            Criacao c = new Criacao();
            c.CCC();
            inserir i = new inserir();
            i.iii(a, b);
        }
    }
}
