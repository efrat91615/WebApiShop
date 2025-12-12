using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Services;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text.Json;
using Zxcvbn;

namespace Services
{
    public class PasswordService
    {
    public Password CheckPassword(Password password)
        {
            var result = Zxcvbn.Core.EvaluatePassword(password.ThePassword);
            password.Level=result.Score;
            return password;
        }
    }
}
