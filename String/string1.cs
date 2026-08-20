// // string and string manipulation 
// string text = "we will get placed soon in top ten companies";
// Console.WriteLine("The original string is: " + text);

// Console.WriteLine("1. the basic function of string are as under");
// Console.WriteLine("the lowercase conversion of the string is: " + text.ToLower());

// Console.WriteLine("the uppercase conversion of the string is: " + text.ToUpper());
// Concole.WriteLine("the length of the string is: " + text.Length);

// Console.WriteLine("the string contains the word 'placed' is: " + text.Contains("placed"));

// Console.WriteLine("the string starts with 'we' is: " + text.StartsWith("we"));
// Console.WriteLine("the string ends with 'companies' is: " + text.EndsWith("companies"));

// Console.WriteLine("*****************************************");
// Console.writeLine("2. the string manipulation functions are as under");
// Console.WriteLine("the substring of the string is: " + text.Substring(0, 10));
// Console.WriteLine("the string after removing the word 'placed' is: " + text.Remove(14, 6)); 


// // trim trimstart trimend
// Console.WriteLine("the string after trimming the spaces is: " + text.Trim());
// Console.WriteLine("the string after trimming the spaces from start is: " + text.TrimStart());
// Console.WriteLine("the string after trimming the spaces from end is: " + text.TrimEnd());

// // indexstart indexend
// Console.WriteLine("the index of the word 'placed' is: " + text.IndexOf("placed"));
// Console.WriteLine("the last index of the word 'companies' is: " + text.LastIndexOf("companies"));

// String Basics


string text = "We will get placed soon in top ten companies";

Console.WriteLine("Original string: " + text);

Console.WriteLine("Lowercase: " + text.ToLower());

Console.WriteLine("Uppercase: " + text.ToUpper());

Console.WriteLine("Length: " + text.Length);

Console.WriteLine("Contains 'placed': " + text.Contains("placed"));

Console.WriteLine("Starts with 'We': " + text.StartsWith("We"));

Console.WriteLine("Ends with 'companies': " + text.EndsWith("companies"));