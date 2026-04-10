static Semaphore semaphore = new Semaphore(1, 1);

static void Work(object id)
{
    Console.WriteLine($"Thread {id} чекає...");

    bool entered = false; // чи зайшли в семафор

    try
    {
        entered = semaphore.WaitOne(10000);

        if (entered)
        {
            Console.WriteLine($"Thread {id} зайшов");
            Thread.Sleep(2000);
        }
        else
        {
            Console.WriteLine($"Thread {id} НЕ дочекався доступу");
        }
    }
    finally
    {
        // ❗ Release викликаємо ТІЛЬКИ якщо зайшли
        if (entered)
        {
            Console.WriteLine($"Thread {id} виходить");
            semaphore.Release();
        }
    }
}