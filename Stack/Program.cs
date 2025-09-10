using System;

namespace Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
        // Vi opretter en ny tom stack af typen string 
        MyStack<string> species = new MyStack<string>();
        // Kan ses som stack[] tom, count = 0 

        // Her lægges der dog på stacken så der sker en (push)
            species.Push("Dogs");
        // stack [Dogs], count =1, Top = Dogs

        // Nu lægges cats igen push, samme princip.
            species.Push("Cats");
        // stack [Cats], count=2, top = Cats

        // Bunnies tilføjes på stacken, der sker push igen
            species.Push("Bunnies");
        // stack [Dogs, cats, Bunnies], count = 3, Top = Bunnies

        // Kigger på toppen men fjerne ikke(Peek) = Udskrift bliver Bunnies
            Console.WriteLine("Toppen er:" + species.Peek());

        //Spørg hvor mange elemnter der er, ved hjælp af count = 3 
            Console.WriteLine("Antal:" + species.Count);

        //Fjerner og retunerer øverste element ved hjælp af pop. Udskrift bliver Bunnies, men efter bliver vores stack[dogs, cats], count 2, top cats.
            Console.WriteLine("Pop:" + species.Pop());

        //Fjerner og retunerer næste øverste element ved hjælp af pop. Samme princip som før, så nu bliver count kun e og det er dogs
            Console.WriteLine("Pop:" + species.Pop());

        //Der bliver spurgt igen angående elementerne ergo count, her er antallet så kun 1
            Console.WriteLine("Antal:" + species.Count);

        //Kigger igen på toppen men peek, så bliver udskriften dogs, og stacken bliver [dofs], count=1, top= dogs
            Console.WriteLine("Toppen er:" + species.Peek());
        }
    }
}
