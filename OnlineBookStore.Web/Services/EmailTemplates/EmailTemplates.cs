namespace OnlineBookStore.Web.Services.EmailTemplates;

public static class EmailTemplates
{
   public static string Welcome(string name)
   {
     return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='UTF-8'>
            </head>
            <body style='margin:0;padding:0;background:#f4f6f9;font-family:Arial'>

                <div style='max-width:600px;margin:40px auto;background:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 10px 25px rgba(0,0,0,0.1)'>

                    <!-- HEADER -->
                    <div style='background:linear-gradient(135deg,#4f46e5,#06b6d4);padding:30px;text-align:center;color:white'>
                        <h1 style='margin:0;font-size:28px'>Welcome to BookNest 📚</h1>
                        <p style='margin:8px 0 0;font-size:14px;opacity:0.9'>Your personal world of books</p>
                    </div>

                    <!-- BODY -->
                    <div style='padding:30px;color:#333'>

                        <h2 style='margin-top:0'>Hi {name}, 👋</h2>

                        <p style='font-size:15px;line-height:1.6'>
                            We're excited to have you join <b>BookNest</b> — where stories come alive and every page opens a new journey.
                        </p>

                        <div style='background:#f8fafc;padding:15px;border-radius:10px;margin:20px 0'>
                            <p style='margin:0;font-size:14px'>
                                📖 Discover thousands of books<br/>
                                🛒 Easy and fast ordering<br/>
                                ❤️ Personalized reading experience
                            </p>
                        </div>

                        <div style='text-align:center;margin:30px 0'>
                            <a href='http://localhost:5000'
                            style='background:#4f46e5;color:white;padding:12px 25px;border-radius:8px;text-decoration:none;font-weight:bold'>
                                Start Exploring
                            </a>
                        </div>

                        <p style='font-size:14px;color:#666;line-height:1.6'>
                            If you have any questions, we're always here to help you on your reading journey.
                        </p>

                        <p style='margin-top:30px;font-size:14px'>
                            Happy Reading,<br/>
                            <b>The BookNest Team</b>
                        </p>

                    </div>

                    <!-- FOOTER -->
                    <div style='background:#f1f5f9;padding:15px;text-align:center;font-size:12px;color:#888'>
                        © {DateTime.UtcNow.Year} BookNest. All rights reserved.
                    </div>

                </div>

            </body>
            </html>";
    }

    public static string PasswordChanged()
    {
        return @"
        <html>
        <body style='font-family:Arial'>
            <h2>Password Updated 🔐</h2>
            <p>Your password was changed successfully.</p>
            <p>If this wasn't you, contact support immediately.</p>
        </body>
        </html>";
    }
}