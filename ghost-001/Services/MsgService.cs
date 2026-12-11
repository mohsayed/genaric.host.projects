using System;

namespace ghost_001.Services;

public interface IMsgService
{
    void SayHellow();
}

public class MsgService : IMsgService
{
    public void SayHellow()
    {
        Console.WriteLine("Hellow there !!!");
    }
}
