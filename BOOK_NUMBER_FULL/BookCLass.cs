using System;
using System.IO;
using System.Threading;
using MXM_COLOR_FREAMWORK;

namespace BOOK_NUMBER_FULL
{
    internal class BookCLass
    {
        static string[] name = new string[100];
        static string[] number = new string[100];
        static ConsoleColor Color_now = ConsoleColor.Gray;
        static void Main()
        {
            Start_Pro();
        }
        static void Start_Pro()
        {
            draw_menu();
            Console.ForegroundColor = Color_now;           
            ConsoleKeyInfo SELECT_BY_NUMBER = Console.ReadKey();
            Console.Clear();
            switch (SELECT_BY_NUMBER.Key)
            {
                case ConsoleKey.D1:
                    ADD();
                    break;
                case ConsoleKey.D2:
                    Remove();
                    break;
                case ConsoleKey.D3:
                    Edit();
                    break;
                case ConsoleKey.D4:
                    Found();
                    break;
                case ConsoleKey.D5:
                    Show_All();
                    break;
                case ConsoleKey.D6:
                    Color();
                    break;
                case ConsoleKey.D7:
                    Save_File();
                    break;
                case ConsoleKey.D8:
                    Read_Data();
                    break;
                case ConsoleKey.D9:
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("NOT FOUND THIS KEY");
                    break;
            }
            Thread.Sleep(1200);
            Console.ResetColor();
            Console.Clear();
            Start_Pro();
        }
        static void draw_menu()
        {
            MXM_color_CLASS.WriteColor("----------------WELCOME TO BOOK NUMBER----------------");
            MXM_color_CLASS.WriteColor("1- Add New Number  \n2- Delete Name or Number \n3- Edit Name or Number \n4- Serch By Name or Number\n5- View All Data \n6- Color \n7- Save In Text File \n8- Read Data From Text File \n9- Exit");
            MXM_color_CLASS.WriteColor("Press Key Number");
        }
        static void ADD()
        {
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == null)
                {
                    Console.Write("Add name  : ");
                    name[i] = Console.ReadLine();
                    Console.Write("Add Number : ");
                    number[i] = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Added successfully");
                    return;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("You've Reached Your Limit ");
        }
        static void Remove()
        {
            Console.WriteLine("What Name Remove Want Or Number?");
            string Remove_Name = Console.ReadLine();
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == Remove_Name || Remove_Name == number[i])
                {
                    name[i] = null;
                    number[i] = null;
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Delete Successfully");
                    return;
                }
            }
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Not Found");
        }
        static void Edit()
        {
            Console.WriteLine("What Name Or Number Want Edit?");
            string Edit_Name = Console.ReadLine();
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == Edit_Name || Edit_Name == number[i])
                {
                    Console.Write("Add name  : ");
                    name[i] = Console.ReadLine();
                    Console.Write("Add Number : ");
                    number[i] = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Edit successfully");
                    break;
                }
            }
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Not Found");
        }
        static void Found()
        {
            bool Not_Found = true;
            Console.WriteLine("What Name Or Number Want Found?");
            string Found_Name = Console.ReadLine();
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == Found_Name || Found_Name == number[i])
                {
                    Console.WriteLine("name : " + name[i] + " phone " + number[i]);
                    Not_Found = false;
                    break;
                }
            }
            if (Not_Found)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine("Not Found This Name !");
            }
            Console.ResetColor();
            Console.WriteLine("Found Other Name ? Y/N");
            ConsoleKeyInfo click = Console.ReadKey();
            Console.Clear();
            if (click.Key == ConsoleKey.Y)
            {
                Found();
            }
            Console.WriteLine("Okay Wait....");
        }
        static void Show_All()
        {
            bool not_found_data = true;
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] != null)
                {
                    Console.WriteLine((i + 1) + "- name : " + name[i] + " phone " + number[i]);
                    not_found_data = false;
                }
            }
            if(not_found_data)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("NO Data!");
            }
            Thread.Sleep(4000);
        }
        static void Save_File()
        {
            try
            {
                Console.WriteLine(@"Enter the Path : like(e:\\namefile)");
                Console.Write("Path : ");
                string file_path_save = Console.ReadLine() + ".txt";
                FileStream the_new_file = new FileStream(file_path_save, FileMode.OpenOrCreate, FileAccess.ReadWrite);

                StreamWriter wirte_halper = new StreamWriter(the_new_file);
                for (int i = 0; i < name.Length; i++)
                {
                    if (name[i] != null)
                    {
                        wirte_halper.WriteLine((i + 1) + "- name : " + name[i] + " phone " + number[i]);
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("The Save Data Is done!");
                wirte_halper.Close();
                the_new_file.Close();
            }
            catch (DirectoryNotFoundException)
            {

                Console.WriteLine("Directory Not Found !!!");
            }
        }
        static void Color()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("1-Red ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("2-Blue ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("3-Green");
            Console.ResetColor();
            switch (Console.ReadLine())
            {
                case "1":
                    Color_now = Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "2":
                    Color_now = Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case "3":
                    Color_now = Console.ForegroundColor = ConsoleColor.Green;
                    break;
            }
        }
        static void Read_Data()
        {
            try
            {
                Console.WriteLine("DO YOU WANT RESTART DATA?  \n y/n");
                ConsoleKeyInfo click = Console.ReadKey();
                Console.Clear();
                if (click.Key == ConsoleKey.Y)
                {
                    Console.WriteLine(@"enter the path : like (E:\\filename.text)");
                    Console.Write("path : ");
                    string file_path = Console.ReadLine();
                    foreach (string name_num in File.ReadLines(file_path))
                    {
                        for (int h = 0; h < name.Length; h++)
                        {
                            if (name[h] == null)
                            {
                                string[] data_form_file = name_num.Split(' ');
                                name[h] = data_form_file[3];
                                number[h] = data_form_file[5];
                                break;
                            }
                        }
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The Read Data Is Done ");
                }
                else if (click.Key == ConsoleKey.N)
                {
                    return;
                }
            }
            catch (FileNotFoundException)
            {

                Console.WriteLine("NOT found This file!!!");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("You can't add null path");
            }
        }
    }
}

