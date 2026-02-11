namespace Exercices;

public class Connection : IDisposable
{
    public static int connectionCounter;
    private int connectionNumber;

    public Connection()
    {
        connectionNumber = ++connectionCounter;
        Console.WriteLine("Connexion ouverte : {0}", connectionNumber);
    }

    public void Send(string msg)
    {
        if(isDisposed) throw new ObjectDisposedException(nameof(Connection));
        
        Console.WriteLine("Envoi sur {0} : {1}", connectionNumber, msg);
    }
    
    private bool isDisposed;
    public void Dispose()
    {
        if (!isDisposed)
        {
            Console.WriteLine("Connexion fermée : {0}", connectionNumber);
            isDisposed = true;
        }
    }

    ~Connection()
    {
        Dispose();
    }
}