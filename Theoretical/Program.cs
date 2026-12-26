namespace Theoretical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q1 Abstraction
            //a) What is Abstraction in Object - Oriented Programming?
            // it's the behavior of hiding the implementation from the user only showing the essential features
            //b) Why is abstraction considered one of the four pillars of OOP?
            // becuz it's hiding the implementation from the user only showing the essential features
            // so this reduces the complexity and increase maintainability and security , promotes flexibility ;
            
            // Q2 Abstract Classes vs.Interfaces

            //a) What is the difference between an Abstract Class and an Interface?

            // Abstract Classes
            // 1)can be inhertited .
            // 2) has fields, properities , abstract and concrete methods .
            // 3) can implement interfaces and inherite class 
            // 4) can have constructors;
            // 5) we use it when the relastion is (is-a) ;

            // Interface
            // 1)can be implemented ;
            // 2)has properities , abstract and concrete methods(from C#8) ;
            // 3)we use it when we want to add a behavior;
            // 4)we can be implemente more than one ;

            //b) When would you choose an Interface instead of an Abstract Class?
            // when the thing i need to add is just a abehavior not having an is-a relationship and 
            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //no . yes .
        }
    }
}
