using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Application.Interfaces;

public interface ILogger
{
    void Info(string msg);
    void Error(string msg);
    void Warn(string msg);
}