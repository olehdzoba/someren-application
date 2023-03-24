using SomerenModel;
using System;
using System.Collections.Generic;

public class Database
{
    private List<Student> students;
    private List<Drink> drinks;
    

    public Database()
    {
        students = new List<Student>();
        drinks = new List<Drink>();
      
        InitializeData();  
    }

    public List<Student> GetStudents()
    {
        return students;
    }

    public List<Drink> GetDrinks()
    {
        return drinks;
    }

  
    private void InitializeData()
    {
        
    }
}
