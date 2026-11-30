using Assignment5;

Book book = new Book();

// Q1: private field accessed from outside the class
// Console.WriteLine(book.password);
// ERROR CS0122: 'Book.password' is inaccessible due to its protection level.
// Why: 'private' members are visible only inside the class that declares them (Book).
Console.WriteLine("Q1: book.password does NOT compile (private is accessible only inside Book).");

// Q2: internal field -> compiles, because Main is in the same assembly as Book
Console.WriteLine($"Q2: copiesInStock = {book.copiesInStock} (compiles: internal = same assembly)");

// Q3: public field
book.Title = "C# Basics";
Console.WriteLine($"Q3: Title = {book.Title}");

// Q4: enum property
book.Genre = Genre.Science;
Console.WriteLine($"Q4: Genre = {book.Genre}");

// Q5: underlying int values
Console.WriteLine($"Q5: Fiction = {(int)Genre.Fiction}, NonFiction = {(int)Genre.NonFiction}, Science = {(int)Genre.Science}");

// Q6: int -> enum
int genreNumber = 1;
Genre fromNumber = (Genre)genreNumber;
Console.WriteLine($"Q6: {fromNumber}");

// Q7: enum -> string
Genre genre = Genre.Fiction;
string genreString = genre.ToString();
Console.WriteLine($"Q7: {genreString}");

// Q8: string -> enum with Enum.Parse
string genreText = "Science";
Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
Console.WriteLine($"Q8: {parsed}");

// Q9: Enum.TryParse with an invalid value
string invalidText = "Mystery";
if (Enum.TryParse(invalidText, out Genre result))
    Console.WriteLine($"Q9: {result}");
else
    Console.WriteLine("Q9: Unknown genre");
