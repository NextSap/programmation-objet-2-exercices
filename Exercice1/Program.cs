// Exercice 1 (Connection.cs)

using Exercices;

try
{
/*
Connection connection1 = new Connection();
Connection connection2 = connection1;

connection1.Dispose();
connection2.Send("message");
*/
/*
Connection connection3 = new Connection();
connection3.Dispose();
connection3.Dispose();
*/
/*
Connection[] t = new Connection[2];
for (int i = 0; i < 2; i++)
{
    // Instancie un objet connection, exécute le code à l'intérieur du bloc avant d'appeler Dispose()
    using (Connection c = new Connection())
    {
        t[i] = c;
    }
}

t[0].Send("test");
*/
/*
Connection[] t = new Connection[2];
for (int i = 0; i < 2; i++)
{
    Connection c = new Connection();
    t[i] = c;
    t[i].Dispose();
}

t[0].Send("test");
*/
}
catch (ObjectDisposedException disposedException)
{
    Console.WriteLine("Exception triggered : {0}", disposedException.Message);
}