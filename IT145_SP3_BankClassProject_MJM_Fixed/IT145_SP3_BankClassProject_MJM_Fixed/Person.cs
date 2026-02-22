/*
 * Program: Person Class
 * Purpose: Store info of a person
 * Author: Thomas Shampney
 * Date: 1/22/26
 */


using System;
using System.Collections.Generic;
using System.Text;

namespace IT145_SP3_BankClassProject
{

    internal class Person
    {
        private string firstName;
        private string lastName;
        private int age;

        public Person()
        {
            FirstName = "Blank";
            LastName = "Blank";
            Age = 0;
        }

        public Person(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        public string FirstName
        {
            get => firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("First name cannot be empty");
                firstName = value;
            }
        }

        public string LastName
        {
            get => lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Last name cannot be empty");
                lastName = value;
            }
        }

        public int Age
        {
            get => age;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Age cannot be negative");
                age = value;
            }
        }

        public string FullName => $"{FirstName} {LastName}";
    }
}
