using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (LibraryContext ctx = new LibraryContext())
            {
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n=== תפריט ניהול ספרייה ===");
                    Console.WriteLine("1. הוספת נושא חדש (Create)");
                    Console.WriteLine("2. להכניס למחיקה נושא לפי מזהה (Id)");
                    Console.WriteLine("3. הוספת משתמש חדש (עם פרמטרים אופציונליים)");
                    Console.WriteLine("4. הוספת השאלה חדשה");
                    Console.WriteLine("5. החזרת ספר (סגירת השאלה)");
                    Console.WriteLine("6. הוספת הזמנה חדשה");
                    Console.WriteLine("7. להכניס למחיקה משתמש לפי מזהה (Id)");
                    Console.WriteLine("8. שליפת השאלות עם משתמש וספר + תנאי");
                    Console.WriteLine("0. יציאה");
                    Console.Write("בחר אפשרות: ");

                    var choice = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            AddNewLibrarySubject(ctx);
                            break;
                        case "2":
                            Console.Write("הכנס מזהה נושא להכניס למחיקה: ");
                            if (int.TryParse(Console.ReadLine(), out int subjectId))
                            {
                                DeleteSubjectById(ctx, subjectId);
                            }
                            else
                            {
                                Console.WriteLine("מזהה לא תקין.");
                            }
                            break;
                        case "3":
                            AddNewUser(ctx);
                            break;
                        case "4":
                            AddNewLoan(ctx);
                            break;
                        case "5":
                            Console.Write("הכנס מזהה השאלה להחזרה: ");
                            if (int.TryParse(Console.ReadLine(), out int loanId))
                            {
                                ReturnLoan(ctx, loanId);
                            }
                            else
                            {
                                Console.WriteLine("מזהה לא תקין.");
                            }
                            break;
                        case "6":
                            AddNewReservation(ctx);
                            break;
                        case "7":
                            Console.Write("הכנס מזהה משתמש להכניס למחיקה: ");
                            if (int.TryParse(Console.ReadLine(), out int userIdToDelete))
                            {
                                DeleteUserById(ctx, userIdToDelete);
                            }
                            else
                            {
                                Console.WriteLine("מזהה לא תקין.");
                            }
                            break;
                        case "8":
                            GetActiveLoansWithUserAndBook(ctx, onlyActive: true);
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("להתראות!");
                            break;
                        default:
                            Console.WriteLine("בחירה לא תקינה, נסה שוב.");
                            break;
                    }
                }
            }

            PrintLoansSummaryWithNamedArgs(isReturnedFilter: false, maxRows: 5);
        }

        public static void GetActiveLoansWithUserAndBook(LibraryContext ctx, bool onlyActive = true, int minPages = 0)
        {
            try
            {
                var loans = ctx.Loans
                    .Include(l => l.User)
                    .Include(l => l.LibraryBook)
                    .Where(l => l.IsReturned == !onlyActive && l.LibraryBook.PageCont >= minPages)
                    .ToList();

                Console.WriteLine(onlyActive
                    ? $"=== השאלות פעילות (ספרים עם לפחות {minPages} עמודים) ==="
                    : $"=== השאלות שהוחזרו (ספרים עם לפחות {minPages} עמודים) ===");

                if (loans.Count == 0)
                {
                    Console.WriteLine("לא נמצאו השאלות התואמות לתנאי.");
                    return;
                }

                foreach (var loan in loans)
                {
                    Console.WriteLine(
                        $"השאלה #{loan.Id} | משתמש: {loan.User.FirstName} {loan.User.LastName} | " +
                        $"ספר: {loan.LibraryBook.Title} ({loan.LibraryBook.PageCont} עמ') | הערה: {loan.LibraryBook.Notes}"
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה בשליפת ההשאלות: {ex.Message}");
            }
        }

        public static void AddNewLibrarySubject(LibraryContext ctx)
        {
            try
            {
                Console.Write("הכנס את שם נושא הספרייה החדש: ");
                var subjectName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(subjectName))
                {
                    throw new ArgumentException("שם הנושא לא יכול להיות ריק.");
                }

                var newSubject = new LibrarySubject
                {
                    SubjectName = subjectName.Trim()
                };

                ctx.LibrarySubjects.Add(newSubject);
                ctx.SaveChanges();
                Console.WriteLine($"הנושא '{newSubject.SubjectName}' נוסף בהצלחה למסד הנתונים!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"שגיאת קלט: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"שגיאה בעדכון מסד הנתונים: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה כללית: {ex.Message}");
            }
        }

        public static void DeleteSubjectById(LibraryContext ctx, int id)
        {
            try
            {
                var subject = ctx.LibrarySubjects.Find(id);
                if (subject != null)
                {
                    Console.WriteLine($"הנושא '{subject.SubjectName}' נמצא — מכניס למחיקה...");
                    DeleteSubjectByObject(ctx, subject);
                }
                else
                {
                    Console.WriteLine($"הנושא עם מזהה {id} לא נמצא במסד הנתונים.");
                }
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"לא ניתן להכניס למחיקה את הנושא: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה בניסיון להכניס למחיקה: {ex.Message}");
            }
        }

        public static void DeleteSubjectByObject(LibraryContext ctx, LibrarySubject subject)
        {
            try
            {
                if (subject != null)
                {
                    ctx.LibrarySubjects.Remove(subject);
                    ctx.SaveChanges();
                    Console.WriteLine($"האובייקט '{subject.SubjectName}' הוכנס למחיקה ונמחק בהצלחה.");
                }
                else
                {
                    Console.WriteLine("האובייקט שהועבר ריק — לא הוכנס למחיקה.");
                }
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"שגיאה במחיקת האובייקט ממסד הנתונים: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה כללית במחיקה: {ex.Message}");
            }
        }

        public static void AddNewUser(LibraryContext ctx, string defaultDomain = "library.local")
        {
            try
            {
                Console.Write("הכנס שם פרטי: ");
                var firstName = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("הכנס שם משפחה: ");
                var lastName = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("הכנס אימייל (או השאר ריק לברירת מחדל): ");
                var email = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                {
                    throw new ArgumentException("שם פרטי ושם משפחה הם שדות חובה.");
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    email = $"{firstName.ToLower()}.{lastName.ToLower()}@{defaultDomain}";
                }

                var newUser = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email
                };

                ctx.Users.Add(newUser);
                ctx.SaveChanges();
                Console.WriteLine($"המשתמש {newUser.FirstName} {newUser.LastName} נוסף בהצלחה!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"שגיאת קלט: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"שגיאה בשמירת המשתמש למסד הנתונים: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה כללית: {ex.Message}");
            }
        }

        public static void DeleteUserById(LibraryContext ctx, int id)
        {
            var user = ctx.Users.Find(id);
            if (user != null)
            {
                Console.WriteLine($"המשתמש '{user.FirstName} {user.LastName}' נמצא — מכניס למחיקה...");
                DeleteUserByObject(ctx, user);
            }
            else
            {
                Console.WriteLine($"משתמש עם מזהה {id} לא נמצא.");
            }
        }

        public static void DeleteUserByObject(LibraryContext ctx, User user)
        {
            try
            {
                ctx.Users.Remove(user);
                ctx.SaveChanges();
                Console.WriteLine($"המשתמש '{user.FirstName} {user.LastName}' הוכנס למחיקה ונמחק בהצלחה.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"לא ניתן להכניס למחיקה משתמש שיש לו השאלות או הזמנות: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה במחיקת המשתמש: {ex.Message}");
            }
        }

        public static void AddNewLoan(LibraryContext ctx)
        {
            try
            {
                Console.Write("הכנס מזהה משתמש (UserId): ");
                bool validUser = int.TryParse(Console.ReadLine(), out int userId);

                Console.Write("הכנס מזהה ספר (LibraryBookId): ");
                bool validBook = int.TryParse(Console.ReadLine(), out int bookId);

                if (!validUser || !validBook)
                {
                    throw new FormatException("יש להזין מספרי מזהים שלמים ותקינים.");
                }

                var user = ctx.Users.Find(userId);
                var book = ctx.LibraryBooks.Find(bookId);

                if (user == null || book == null)
                {
                    Console.WriteLine("המשתמש או הספר לא נמצאו במסד הנתונים.");
                    return;
                }

                var newLoan = new Loan
                {
                    UserId = userId,
                    LibraryBookId = bookId,
                    LoanDate = DateTime.Now,
                    ReturnDate = null,
                    IsReturned = false
                };

                ctx.Loans.Add(newLoan);
                ctx.SaveChanges();
                Console.WriteLine("ההשאלה נרשמה בהצלחה!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"שגיאת פורמט: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"שגיאה ברישום ההשאלה: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה כללית: {ex.Message}");
            }
        }

        public static void ReturnLoan(LibraryContext ctx, int loanId)
        {
            var loan = ctx.Loans.Find(loanId);
            if (loan != null)
            {
                loan.IsReturned = true;
                loan.ReturnDate = DateTime.Now;
                ctx.SaveChanges();
                Console.WriteLine($"ההשאלה מספר {loanId} עודכנה כהוחזרה.");
            }
            else
            {
                Console.WriteLine("ההשאלה המבוקשת לא נמצאה.");
            }
        }

        public static void AddNewReservation(LibraryContext ctx, string initialStatus = "ממתין")
        {
            try
            {
                Console.Write("הכנס מזהה משתמש (UserId): ");
                bool validUser = int.TryParse(Console.ReadLine(), out int userId);

                Console.Write("הכנס מזהה ספר (LibraryBookId): ");
                bool validBook = int.TryParse(Console.ReadLine(), out int bookId);

                if (!validUser || !validBook)
                {
                    throw new FormatException("יש להזין מספרי מזהים שלמים ותקינים.");
                }

                var user = ctx.Users.Find(userId);
                var book = ctx.LibraryBooks.Find(bookId);

                if (user == null || book == null)
                {
                    Console.WriteLine("המשתמש או הספר לא נמצאו במסד הנתונים.");
                    return;
                }

                var newReservation = new Reservation
                {
                    UserId = userId,
                    LibraryBookId = bookId,
                    ReservationDate = DateTime.Now,
                    Status = initialStatus
                };

                ctx.Reservations.Add(newReservation);
                ctx.SaveChanges();
                Console.WriteLine("ההזמנה נוספה בהצלחה!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"שגיאת פורמט: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"שגיאה בהוספת ההזמנה: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה כללית: {ex.Message}");
            }
        }

        public static void PrintLoansSummaryWithNamedArgs(bool isReturnedFilter = false, int maxRows = 10)
        {
            using var ctx = new LibraryContext();

            var loans = ctx.Loans
                .Include(l => l.User)
                .Include(l => l.LibraryBook)
                .Where(l => l.IsReturned == isReturnedFilter)
                .Take(maxRows)
                .ToList();

            Console.WriteLine($"\n--- סיכום השאלות (הוחזר={isReturnedFilter}, עד {maxRows} שורות): {loans.Count} ---");
        }
    }
}