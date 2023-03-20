using SomerenModel;
using System;
using System.Security.Policy;
using System.Windows.Forms;

namespace SomerenUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            //# 1. create a new form for drinks

            //# 2. select query to the database and fill the list view inside new form

            //# 3. count number of orders for a specific drink to determine have many of them were sold

            //# 4. create a column "Stock status" in list view and fill it with appropriate value (depending an stock quantity)

            //# 5. create a menu button called "Drinks Supplies" that points new form

            //# 6. add three buttons: add, delete, and edit

            ApplicationConfiguration.Initialize();
            Application.Run(new SomerenUI());
        }
    }
}