using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Services.Abstracts;

public interface ILoggerService
{
    void Info(string message);
    void Warn(string message);
    void Error(string message);
    void Error(string message, Exception ex);
    void Debug(string message);
    void Fatal(string message);
}