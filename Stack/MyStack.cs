using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack
{
    // Løsningen/koden er baseret på List<T> og exceptions 
    public class MyStack<T>
    {
        // Liste tl at gemme vores elementer 
        private List<T> _items; // private felt da der sker en indkapsling så ingen udefor klassen kan kalde feltet

        // Vores constructor til at initialiserer listen
        public MyStack() // Her oprettes en tom stack 
        {
            _items = new List<T>(); // Vores interne liste initialiseres 
        }

        // vores metoder kommer nu 

        // Vi tilføjer et element øverst ergo sidst i listen 
        public void Push(T item)
        {
            _items.Add(item);  // List<T> udvider bagfra hvis det bliver nødvendigt 
        }

        // Vi fjerner og retunerer det øverste element 
        public T Pop()
        {
            if (_items.Count == 0) // "Beskytter" med operation der kan ske på en tom stack 
            {
                // invalid(...) er korrekt da operationen er ugyldig her. ( Stakken her er tom)
                throw new InvalidOperationException("Stakken er tom");
            }

            // Vores index her for øverster ergo "sidste" element. 
            int lastIndex = _items.Count - 1;
            // Her gemmes værdien så den kan retuneres
            T topItem = _items[lastIndex];
            // Fjernes fra listen og for sidste plads. 
            _items.RemoveAt(lastIndex);

            // Vores element returneres 
            return topItem;
        }

        // Her retunerer vi det øverste element uden at fjerne det 
        public T Peek()
        {
            // samme princip som i vores pop. 
            if (_items.Count == 0)
            {
                throw new InvalidOperationException("Stakken er tom");
            }
            // Her returneres sidste element (til toppen) 
            return _items[_items.Count - 1];

        }
        // Antal elementer i stakken ( her det kun get, det antal elementer i stakken) 
        public int Count
        {
            //Ingen set her da koden ikke rigtig kan "sætte" et tilfældigt tal og "snyde" vores stack. 
            get { return _items.Count; }
        }

    }
}
