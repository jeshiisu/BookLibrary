using System;
using System.IO;
using System.Text.Json;

namespace BookLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WELCOME TO YOUR PERSONAL BOOK LIBRARY!");

            Console.WriteLine("1. Fantasy");
            Console.WriteLine("2. Science Fiction");
            Console.WriteLine("3. Romance");
            Console.WriteLine("4. Biography");
            Console.WriteLine("5. Exit");

            Console.Write("Pick your choice genre: ");
            string choice = Console.ReadLine() ?? "";

            while (choice != "5")
            {
                if (choice == "1")
                {
                    Console.WriteLine();
                    Console.WriteLine("Fantasy Books:");
                    Console.WriteLine("1. Fantastic Beasts and Where to Find Them");
                    Console.WriteLine("2. City of Bones");
                    Console.WriteLine("3. The Hobbit");
                    Console.WriteLine("4. Inkheart");
                    Console.WriteLine("5. Exit");

                    Console.WriteLine("Your Choose Book: ");
                    int bookChoice = Convert.ToInt32(Console.ReadLine());

                    switch (bookChoice)
                    {
                        case 1:
                            Console.WriteLine();
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Fantastic Beasts and Where to Find Them");
                            Console.WriteLine("Author: J.K. Rowling");
                            Console.WriteLine("Genre: Fantasy");
                            Console.WriteLine("Year Published: 2001");
                            Console.WriteLine("Description: Leading by Newt Scamander, a guide to the magical creatures in the Harry Potter universe.");
                            Console.WriteLine();
                            break;

                        case 2:
                            Console.WriteLine();
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: City of Bones");
                            Console.WriteLine("Author: Cassandra Clare");
                            Console.WriteLine("Genre: Fantasy");
                            Console.WriteLine("Year Published: 2007");
                            Console.WriteLine("Description: The first book in The Mortal Instruments series, following Clary Fray as she discovers the world of Shadowhunters.");
                            Console.WriteLine();
                            break;

                        case 3:
                            Console.WriteLine();
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: The Hobbit");
                            Console.WriteLine("Author: J.R.R. Tolkein");
                            Console.WriteLine("Genre: Fantasy");
                            Console.WriteLine("Year Published: 1937");
                            Console.WriteLine("Description: The adventures of Bilbo Baggins, a hobbit who is swept into an epic quest by the wizard Gandalf.");
                            Console.WriteLine();
                            break;

                        case 4:
                            Console.WriteLine();
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Inkheart");
                            Console.WriteLine("Author: Cornelia Funke");
                            Console.WriteLine("Genre: Fantasy");
                            Console.WriteLine("Year Published: 2003");
                            Console.WriteLine("Description: A young girl discovers that her father has the ability to bring characters from books to life.");
                            Console.WriteLine();
                            break;

                        case 5:
                            Console.WriteLine("Exiting Fantasy Books...");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;

                    }
                }

                else if (choice == "2")
                {
                    Console.WriteLine();
                    Console.WriteLine("Science Fiction Books:");
                    Console.WriteLine("1. Dune");
                    Console.WriteLine("2. Ender's Game");
                    Console.WriteLine("3. The Martian");
                    Console.WriteLine("4. Ready Player One");
                    Console.WriteLine("5. Exit");
                    Console.WriteLine("Book Choice: ");
                    int bookChoice = Convert.ToInt32(Console.ReadLine());
                    switch (bookChoice)
                    {
                        case 1:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Dune");
                            Console.WriteLine("Author: Frank Herbert");
                            Console.WriteLine("Genre: Science Fiction");
                            Console.WriteLine("Year Published: 1965");
                            Console.WriteLine("Description: Set in the distant future amidst a huge interstellar empire, where a young nobleman becomes embroiled in a complex struggle over a vital spice.");
                            break;

                        case 2:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Ender's Game");
                            Console.WriteLine("Author: Orson Scott Card");
                            Console.WriteLine("Genre: Science Fiction");
                            Console.WriteLine("Year Published: 1985");
                            Console.WriteLine("Description: A young boy is trained to become a military leader in a future where Earth is under threat from an alien species.");
                            break;

                        case 3:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: The Martian");
                            Console.WriteLine("Author: Andy Weir");
                            Console.WriteLine("Genre: Science Fiction");
                            Console.WriteLine("Year Published: 2011");
                            Console.WriteLine("Description: An astronaut becomes stranded on Mars and must rely on his ingenuity to survive.");
                            break;


                        case 4:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Ready Player One");
                            Console.WriteLine("Author: Ernest Cline");
                            Console.WriteLine("Genre: Science Fiction");
                            Console.WriteLine("Year Published: 2011");
                            Console.WriteLine("Description: In a future where the real world is in decline, players immerse themselves in a virtual reality game called the OASIS.");
                            break;
                        case 5:
                            Console.WriteLine("Exiting Science Fiction Books...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }

                else if (choice == "3")
                {
                    Console.WriteLine();
                    Console.WriteLine("Romance Books:");
                    Console.WriteLine("1. Pride and Prejudice");
                    Console.WriteLine("2. The Notebook");
                    Console.WriteLine("3. Me Before You");
                    Console.WriteLine("4. Outlander");
                    Console.WriteLine("5. Exit");
                    Console.WriteLine("Book Choice: ");
                    int bookChoice = Convert.ToInt32(Console.ReadLine());
                    switch (bookChoice)
                    {
                        case 1:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Pride and Prejudice");
                            Console.WriteLine("Author: Jane Austen");
                            Console.WriteLine("Genre: Romance");
                            Console.WriteLine("Year Published: 1813");
                            Console.WriteLine("Description: A classic novel that explores the themes of love, reputation, and class in early 19th century England.");
                            break;
                        case 2:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: The Notebook");
                            Console.WriteLine("Author: Nicholas Sparks");
                            Console.WriteLine("Genre: Romance");
                            Console.WriteLine("Year Published: 1996");
                            Console.WriteLine("Description: A romantic drama that tells the story of a young couple who fall in love during the early years of World War II.");
                            break;
                        case 3:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Me Before You");
                            Console.WriteLine("Author: Jojo Moyes");
                            Console.WriteLine("Genre: Romance");
                            Console.WriteLine("Year Published: 2012");
                            Console.WriteLine("Description: A heart-wrenching story about a young woman who becomes a caregiver for a man left paralyzed after an accident.");
                            break;
                        case 4:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Outlander");
                            Console.WriteLine("Author: Diana Gabaldon");
                            Console.WriteLine("Genre: Romance/Time Travel");
                            Console.WriteLine("Year Published: 1991");
                            Console.WriteLine("Description: A historical romance that follows a World War II nurse who is transported back in time to 18th century Scotland.");
                            break;
                        case 5:
                            Console.WriteLine("Exiting Romance Books...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
                else if (choice == "4")
                {
                    Console.WriteLine();
                    Console.WriteLine("Biography Books:");
                    Console.WriteLine("1. The Diary of a Young Girl");
                    Console.WriteLine("2. Long Walk to Freedom");
                    Console.WriteLine("3. Steve Jobs");
                    Console.WriteLine("4. Nelson Mandela");
                    Console.WriteLine("5. Exit");
                    Console.WriteLine("Book Choice: ");
                    int bookChoice = Convert.ToInt32(Console.ReadLine());
                    switch (bookChoice)
                    {
                        case 1:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: The Diary of a Young Girl");
                            Console.WriteLine("Author: Anne Frank");
                            Console.WriteLine("Genre: Biography");
                            Console.WriteLine("Year Published: 1947");
                            Console.WriteLine("Description: A firsthand account of the Holocaust through the eyes of a young Jewish girl hiding from the Nazis.");
                            break;
                        case 2:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Long Walk to Freedom");
                            Console.WriteLine("Author: Nelson Mandela");
                            Console.WriteLine("Genre: Biography");
                            Console.WriteLine("Year Published: 1994");
                            Console.WriteLine("Description: A memoir of Nelson Mandela's life, detailing his struggle against apartheid and his journey to becoming South Africa's first Black president.");
                            break;
                        case 3:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Steve Jobs");
                            Console.WriteLine("Author: Walter Isaacson");
                            Console.WriteLine("Genre: Biography");
                            Console.WriteLine("Year Published: 2011");
                            Console.WriteLine("Description: A comprehensive biography of Steve Jobs, detailing his life and impact on the technology industry.");
                            break;
                        case 4:
                            Console.WriteLine("Book Information");
                            Console.WriteLine("Title: Nelson Mandela");
                            Console.WriteLine("Author: Richard Stengel");
                            Console.WriteLine("Genre: Biography");
                            Console.WriteLine("Year Published: 2013");
                            Console.WriteLine("Description: A detailed account of Nelson Mandela's life, focusing on his role in the fight against apartheid and his presidency.");
                            break;
                        case 5:
                            Console.WriteLine("Exiting Biography Books...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }

                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
                Console.Write("Pick your choice genre: ");
                choice = Console.ReadLine() ?? "";
            }
        }
    }
}
