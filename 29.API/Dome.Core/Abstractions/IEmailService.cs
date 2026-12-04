using System;
using System.Collections.Generic;
using System.Text;

namespace Dome.Core.Abstractions;

public interface IEmailService
{
    Task SendAsync(IReadOnlyList<string> to, string subject, string bady);
}
