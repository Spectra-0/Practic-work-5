using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public enum LogLevel
{
    INFO,
    WARNING,
    ERROR
}

public class Logger
{
    private static Logger instance;
    private static object lockObj = new object();
    private LogLevel currentLevel;
    private string logPath;
    private object fileLock = new object();

    private Logger()
    {
        try
        {
            if (File.Exists("config.txt"))
            {
                string[] lines = File.ReadAllLines("config.txt");
                foreach (string line in lines)
                {
                    string[] parts = line.Split('=');
                    if (parts[0] == "level")
                    {
                        if (parts[1] == "INFO") currentLevel = LogLevel.INFO;
                        if (parts[1] == "WARNING") currentLevel = LogLevel.WARNING;
                        if (parts[1] == "ERROR") currentLevel = LogLevel.ERROR;
                    }
                    if (parts[0] == "path")
                    {
                        logPath = parts[1];
                    }
                }
            }
            else
            {
                currentLevel = LogLevel.INFO;
                logPath = "log.txt";
            }
        }
        catch
        {
            currentLevel = LogLevel.INFO;
            logPath = "log.txt";
        }
    }

    public static Logger GetInstance()
    {
        lock (lockObj)
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }
    }

    public void SetLevel(LogLevel level)
    {
        lock (lockObj)
        {
            currentLevel = level;
        }
    }

    public void Log(string msg, LogLevel level)
    {
        if (level >= currentLevel)
        {
            try
            {
                lock (fileLock)
                {
                    using (StreamWriter w = File.AppendText(logPath))
                    {
                        string time = DateTime.Now.ToString();
                        w.WriteLine(time + " [" + level + "] " + msg);
                    }
                }
            }
            catch
            {
            }
        }
    }

    public void LogToConsole(string msg, LogLevel level)
    {
        if (level >= currentLevel)
        {
            Console.WriteLine(DateTime.Now + " [" + level + "] " + msg);
        }
    }
}

public class LogReader
{
    private string path;

    public LogReader(string path)
    {
        this.path = path;
    }

    public void ReadAll()
    {
        try
        {
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
        }
        catch
        {
        }
    }

    public void ReadErrors()
    {
        try
        {
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    if (line.Contains("[ERROR]"))
                    {
                        Console.WriteLine(line);
                    }
                }
            }
        }
        catch
        {
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Logger log1 = Logger.GetInstance();
        Logger log2 = Logger.GetInstance();

        if (log1 == log2)
        {
            Console.WriteLine("Один и тот же объект");
        }

        log1.SetLevel(LogLevel.INFO);

        for (int i = 0; i < 3; i++)
        {
            int num = i;
            Thread t = new Thread(() =>
            {
                Logger l = Logger.GetInstance();
                l.Log("Поток " + num + " инфо", LogLevel.INFO);
                l.Log("Поток " + num + " варнинг", LogLevel.WARNING);
                l.Log("Поток " + num + " ошибка", LogLevel.ERROR);
                l.LogToConsole("Поток " + num + " в консоль", LogLevel.INFO);
            });
            t.Start();
            t.Join();
        }

        Console.WriteLine("\nВсе логи:");
        LogReader reader = new LogReader("log.txt");
        reader.ReadAll();

        Console.WriteLine("\nТолько ошибки:");
        reader.ReadErrors();

        Console.ReadLine();
    }
}