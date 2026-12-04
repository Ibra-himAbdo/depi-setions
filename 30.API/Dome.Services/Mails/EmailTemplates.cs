
namespace Dome.Services.Mails;

public static class EmailTemplates
{
    public const string Default = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <meta name="color-scheme" content="light">
            <meta name="supported-color-schemes" content="light">
            <title>Email Notification</title>
        </head>
        <body style="
            margin: 0;
            padding: 40px 16px;
            background-color: #eef2ff;
            font-family: Arial, Helvetica, sans-serif;
            color: #1e293b;
        ">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td align="center">

                        <table role="presentation"
                               width="100%"
                               cellpadding="0"
                               cellspacing="0"
                               border="0"
                               style="
                                   max-width: 600px;
                                   background-color: #ffffff;
                                   border-radius: 12px;
                                   overflow: hidden;
                                   box-shadow: 0 8px 30px rgba(30, 64, 175, 0.08);
                               ">

                            <!-- Accent -->
                            <tr>
                                <td height="6" style="
                                    background-color: #4f46e5;
                                    background-image: linear-gradient(90deg, #2563eb, #7c3aed);
                                    font-size: 0;
                                    line-height: 6px;
                                ">&nbsp;</td>
                            </tr>

                            <!-- Body -->
                            <tr>
                                <td style="padding: 40px 36px;">

                                    <div style="
                                        font-size: 15px;
                                        line-height: 1.8;
                                        color: #475569;
                                        overflow-wrap: break-word;
                                    ">
                                        {{BODY}}
                                    </div>

                                </td>
                            </tr>

                            <!-- Bottom accent -->
                            <tr>
                                <td style="
                                    height: 4px;
                                    background-color: #e0e7ff;
                                    font-size: 0;
                                    line-height: 4px;
                                ">&nbsp;</td>
                            </tr>

                        </table>

                        <!-- Footer -->
                        <table role="presentation"
                               width="100%"
                               cellpadding="0"
                               cellspacing="0"
                               border="0"
                               style="max-width: 600px;">
                            <tr>
                                <td align="center" style="
                                    padding: 24px 12px;
                                    font-size: 12px;
                                    line-height: 1.7;
                                    color: #64748b;
                                ">
                                    This is an automated email.
                                    Please do not reply directly to this message.
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
            </table>
        </body>
        </html>
        """;
}
