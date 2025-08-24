using System;
using System.Reflection;

namespace FileSystemSimulation
{
    public class FileSystemDirectory
    {
        public static void Main()
        {
            List<string> strCommandFormat = new List<string>
            {
                "Cd /home",
                "Cd user",
                "Pwd",
                "Cd ..",
                "Pwd",
                "Cd ./projects/../Code",
                "Pwd"
            };

            Commands(strCommandFormat);

            Console.WriteLine(" ");

            List<string> strCommandFormats = new List<string>
            {
                "Cd /",
                "Cd home",
                "Cd ./user//",
                "Cd ../..",
                "Cd ../..",
                "Cd var/log",
                "Pwd",
                "Cd /etc/./nginx/../ssh",
                "Pwd",
                "Cd ..",
                "Pwd"
            };

            Commands(strCommandFormats);
        }

        public static void Commands(List<string> strCommandCount)
        {
            var strOutput = DirectoryNavigation(strCommandCount);
            foreach (var strCommand in strOutput)
            {
                Console.WriteLine(strCommand);
            }
        }

        public static List<string> DirectoryNavigation(List<string> strCommandCount)
        {
            List<string> lstCurrentPath = new List<string>();
            List<string> lstResultPath = new List<string>();

            foreach (string strCurrentVisit in strCommandCount)
            {
                if(strCurrentVisit.StartsWith("Cd"))
                {
                    string strPath = strCurrentVisit.Substring(3);
                    ChangedDirectoryPath(strPath, lstCurrentPath);
                }
                else if(strCurrentVisit.StartsWith("Pwd"))
                {
                    string strResult = string.Join("/", lstCurrentPath);
                    lstResultPath.Add(strResult);
                }
                else
                {
                    Console.WriteLine("Type a Correct CommandLine");
                }
            }
            return lstResultPath;
        }

        public static void ChangedDirectoryPath(string strPath, List<string> lstCurrentPath)
        {
            if (strPath.StartsWith("/"))
            {
                lstCurrentPath.Clear();
            }

            string[] strSplitCommands = strPath.Split("/");
            foreach (string strSplitPart in strSplitCommands)
            {

                if (strSplitPart == ".")
                {
                    continue;
                }

                else if (strSplitPart == "..")
                {
                    if (lstCurrentPath.Count > 0)
                    {
                        lstCurrentPath.RemoveAt(lstCurrentPath.Count - 1);
                    }
                }

                else
                {
                    lstCurrentPath.Add(strSplitPart);
                }
            }
        }
    }
}