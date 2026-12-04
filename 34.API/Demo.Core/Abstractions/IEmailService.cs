using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Core.Abstractions;

public interface IEmailService
{
    Task SendAsync(IReadOnlyList<string> to, string subject, string body);
}
