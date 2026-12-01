using System; 
 
namespace UniversityITHelpDesk 
{ 
    // ========================= 
    // DATA MODELS 
    // ========================= 
    public class SupportTicket 
    { 
        public string TicketId { get; private set; } 
        public string Requester { get; private set; } 
        public string Issue { get; private set; } 
        public string Priority { get; private set; } 
        public DateTime DateCreated { get; private set; } 
 
        public SupportTicket(string ticketId, string requester, string issue, string priority) 
        { 
            TicketId = ticketId; 
            Requester = requester; 
            Issue = issue; 
            Priority = priority; 
            DateCreated = DateTime.Now; 
        } 
 
        public override string ToString() 
        { 
            return $"{TicketId} | {Requester} | {Issue} | {Priority} | {DateCreated:g}"; 
        } 
    } 
 
    public class Equipment 
    { 
        public string AssetId { get; private set; } 
        public string Name { get; private set; } 
        public string Location { get; private set; } 
        public string Status { get; private set; } 
 
        public Equipment(string assetId, string name, string location, string status) 
        { 
            AssetId = assetId; 
            Name = name; 
            Location = location; 
            Status = status; 
        } 
 
        public override string ToString() 
        { 
            return $"{AssetId} | {Name} | {Location} | {Status}"; 
        } 
    } 
 
    // ========================= 
    // CUSTOM STACK ADT 
    // LIFO: Last-In, First-Out 
    // ========================= 
    public class CustomStack<T> 
    { 
        private T[] items; 
        private int top; 
 
        public CustomStack(int capacity = 50) 
        { 
            items = new T[capacity]; 
            top = -1; 
        } 
 
        public bool IsEmpty => top == -1; 
 
        public void Push(T item) 
        { 
            if (top == items.Length - 1) 
                Resize(); 
 
            items[++top] = item; 
        } 
 
        public T Pop() 
        { 
            if (IsEmpty) 
                throw new InvalidOperationException("The activity stack is empty."); 
 
            T item = items[top]; 
            items[top] = default(T); 
            top--; 
            return item; 
        } 
 
        public T Peek() 
        { 
            if (IsEmpty) 
                throw new InvalidOperationException("The activity stack is empty."); 
 
            return items[top]; 
        } 
 
        public void Display() 
        { 
            if (IsEmpty) 
            { 
                Console.WriteLine("No completed activities recorded."); 
                return; 
            } 
 
            Console.WriteLine("\n--- Recent Activity (Newest First) ---"); 
            for (int i = top; i >= 0; i--) 
                Console.WriteLine(items[i]); 
        } 
 
        private void Resize() 
        { 
            T[] larger = new T[items.Length * 2]; 
            Array.Copy(items, larger, items.Length); 
            items = larger; 
        } 
    } 
 
    // ========================= 
    // CUSTOM QUEUE ADT 
    // FIFO: First-In, First-Out 
    // ========================= 
    public class CustomQueue<T> 
    { 
        private T[] items; 
        private int front; 
        private int rear; 
        private int count; 
 
        public CustomQueue(int capacity = 50) 
        { 
            items = new T[capacity]; 
            front = 0; 
            rear = -1; 
            count = 0; 
        } 
 
        public int Count => count; 
        public bool IsEmpty => count == 0; 
 
        public void Enqueue(T item) 
        { 
            if (count == items.Length) 
                Resize(); 
 
            rear = (rear + 1) % items.Length; 
            items[rear] = item; 
            count++; 
        } 
 
        public T Dequeue() 
        { 
            if (IsEmpty) 
                throw new InvalidOperationException("The regular ticket queue is empty."); 
 
            T item = items[front]; 
            items[front] = default(T); 
            front = (front + 1) % items.Length; 
            count--; 
            return item; 
        } 
 
        public void Display() 
        { 
            if (IsEmpty) 
            { 
                Console.WriteLine("No regular tickets are waiting."); 
                return; 
            } 
 
            Console.WriteLine("\n--- Regular Tickets (Oldest First) ---"); 
            for (int i = 0; i < count; i++) 
            { 
                int index = (front + i) % items.Length; 
                Console.WriteLine(items[index]); 
            } 
        } 
 
        private void Resize() 
        { 
            T[] larger = new T[items.Length * 2]; 
 
            for (int i = 0; i < count; i++) 
                larger[i] = items[(front + i) % items.Length]; 
 
            items = larger; 
            front = 0; 
            rear = count - 1; 
        } 
    } 
 
    // ========================= 
    // CUSTOM PRIORITY QUEUE ADT 
    // Binary max-heap: higher priority is removed first 
    // ========================= 
    public class CustomPriorityQueue<T> 
    { 
        private class Entry 
        { 
            public T Item; 
            public int Priority; 
 
            public Entry(T item, int priority) 
            { 
                Item = item; 
                Priority = priority; 
            } 
        } 
 
        private Entry[] heap; 
        private int count; 
 
        public CustomPriorityQueue(int capacity = 50) 
        { 
            heap = new Entry[capacity]; 
            count = 0; 
        } 
 
        public int Count => count; 
        public bool IsEmpty => count == 0; 
 
        public void Enqueue(T item, int priority) 
        { 
            if (count == heap.Length) 
                Resize(); 
 
            heap[count] = new Entry(item, priority); 
            HeapifyUp(count); 
            count++; 
        } 
 
        public T Dequeue() 
        { 
            if (IsEmpty) 
                throw new InvalidOperationException("The priority queue is empty."); 
 
            T result = heap[0].Item; 
            count--; 
 
            if (count > 0) 
            { 
                heap[0] = heap[count]; 
                HeapifyDown(0); 
            } 
 
            heap[count] = null; 
            return result; 
        } 
 
        public void Display() 
        { 
            if (IsEmpty) 
            { 
                Console.WriteLine("No urgent tickets are waiting."); 
                return; 
            } 
 
            Console.WriteLine("\n--- Urgent Tickets (Highest Priority First) ---"); 
            for (int i = 0; i < count; i++) 
                Console.WriteLine($"Priority {heap[i].Priority}: {heap[i].Item}"); 
        } 
 
        private void HeapifyUp(int index) 
        { 
            while (index > 0) 
            { 
                int parent = (index - 1) / 2; 
                if (heap[parent].Priority >= heap[index].Priority) 
                    break; 
 
                Swap(parent, index); 
                index = parent; 
            } 
        } 
 
        private void HeapifyDown(int index) 
        { 
            while (true) 
            { 
                int left = 2 * index + 1; 
                int right = 2 * index + 2; 
                int largest = index; 
 
                if (left < count && heap[left].Priority > heap[largest].Priority) 
                    largest = left; 
 
                if (right < count && heap[right].Priority > heap[largest].Priority) 
                    largest = right; 
 
                if (largest == index) 
                    break; 
 
                Swap(index, largest); 
                index = largest; 
            } 
        } 
 
        private void Swap(int first, int second) 
        { 
            Entry temp = heap[first]; 
            heap[first] = heap[second]; 
            heap[second] = temp; 
        } 
 
        private void Resize() 
        { 
            Entry[] larger = new Entry[heap.Length * 2]; 
            Array.Copy(heap, larger, heap.Length); 
            heap = larger; 
        } 
    } 
 
    // ========================= 
    // CUSTOM SET ADT 
    // Stores unique equipment asset IDs 
    // ========================= 
    public class CustomSet<T> 
    { 
        private T[] items; 
        private int count; 
 
        public CustomSet(int capacity = 20) 
        { 
            items = new T[capacity]; 
            count = 0; 
        } 
 
        public int Count => count; 
 
        public bool Add(T item) 
        { 
            if (Contains(item)) 
                return false; 
 
            if (count == items.Length) 
                Resize(); 
 
            items[count++] = item; 
            return true; 
        } 
 
        public bool Contains(T item) 
        { 
            for (int i = 0; i < count; i++) 
            { 
                if (Equals(items[i], item)) 
                    return true; 
            } 
            return false; 
        } 
 
        public bool Remove(T item) 
        { 
            for (int i = 0; i < count; i++) 
            { 
                if (Equals(items[i], item)) 
                { 
                    items[i] = items[count - 1]; 
                    items[count - 1] = default(T); 
                    count--; 
                    return true; 
                } 
            } 
            return false; 
        } 
 
        public CustomSet<T> Union(CustomSet<T> other) 
        { 
            CustomSet<T> result = new CustomSet<T>(count + other.count + 1); 
            for (int i = 0; i < count; i++) 
                result.Add(items[i]); 
            for (int i = 0; i < other.count; i++) 
                result.Add(other.items[i]); 
            return result; 
        } 
 
        public CustomSet<T> Intersection(CustomSet<T> other) 
        { 
            CustomSet<T> result = new CustomSet<T>(); 
            for (int i = 0; i < count; i++) 
                if (other.Contains(items[i])) 
                    result.Add(items[i]); 
            return result; 
        } 
 
        public CustomSet<T> Difference(CustomSet<T> other) 
        { 
            CustomSet<T> result = new CustomSet<T>(); 
            for (int i = 0; i < count; i++) 
                if (!other.Contains(items[i])) 
                    result.Add(items[i]); 
            return result; 
        } 
 
        public void Display() 
        { 
            if (count == 0) 
            { 
                Console.WriteLine("(empty)"); 
                return; 
            } 
 
            for (int i = 0; i < count; i++) 
                Console.WriteLine("- " + items[i]); 
        } 
 
        private void Resize() 
        { 
            T[] larger = new T[items.Length * 2]; 
            Array.Copy(items, larger, items.Length); 
            items = larger; 
        } 
    } 
 
    // ========================= 
    // CUSTOM MAP / DICTIONARY ADT 
    // Uses hashing + linear probing for collision handling 
    // ========================= 
    public class CustomMap<TKey, TValue> 
    { 
        private class Entry 
        { 
            public TKey Key; 
            public TValue Value; 
            public bool IsDeleted; 
 
            public Entry(TKey key, TValue value) 
            { 
                Key = key; 
                Value = value; 
                IsDeleted = false; 
            } 
        } 
 
        private Entry[] table; 
        private int count; 
 
        public CustomMap(int capacity = 101) 
        { 
            table = new Entry[capacity]; 
            count = 0; 
        } 
 
        public int Count => count; 
 
        public bool Add(TKey key, TValue value) 
        { 
            if (key == null) 
                throw new ArgumentNullException(nameof(key)); 
 
            if (count >= table.Length * 0.7) 
                Resize(); 
 
            int index = GetIndex(key); 
            int firstDeleted = -1; 
 
            for (int checkedSlots = 0; checkedSlots < table.Length; checkedSlots++) 
            { 
                Entry current = table[index]; 
 
                if (current == null) 
                { 
                    int target = firstDeleted >= 0 ? firstDeleted : index; 
                    table[target] = new Entry(key, value); 
                    count++; 
                    return true; 
                } 
 
                if (current.IsDeleted) 
                { 
                    if (firstDeleted < 0) 
                        firstDeleted = index; 
                } 
                else if (Equals(current.Key, key)) 
                { 
                    return false; 
                } 
 
                index = (index + 1) % table.Length; 
            } 
 
            if (firstDeleted >= 0) 
            { 
                table[firstDeleted] = new Entry(key, value); 
                count++; 
                return true; 
            } 
 
            return false; 
        } 
 
        public bool TryGetValue(TKey key, out TValue value) 
        { 
            int index = GetIndex(key); 
 
            for (int checkedSlots = 0; checkedSlots < table.Length; checkedSlots++) 
            { 
                Entry current = table[index]; 
 
                if (current == null) 
                    break; 
 
                if (!current.IsDeleted && Equals(current.Key, key)) 
                { 
                    value = current.Value; 
                    return true; 
                } 
 
                index = (index + 1) % table.Length; 
            } 
 
            value = default(TValue); 
            return false; 
        } 
 
        public bool Remove(TKey key) 
        { 
            int index = GetIndex(key); 
 
            for (int checkedSlots = 0; checkedSlots < table.Length; checkedSlots++) 
            { 
                Entry current = table[index]; 
 
                if (current == null) 
                    return false; 
 
                if (!current.IsDeleted && Equals(current.Key, key)) 
                { 
                    current.IsDeleted = true; 
                    count--; 
                    return true; 
                } 
 
                index = (index + 1) % table.Length; 
            } 
 
            return false; 
        } 
 
        public void Display() 
        { 
            if (count == 0) 
            { 
                Console.WriteLine("No ticket records found."); 
                return; 
            } 
 
            for (int i = 0; i < table.Length; i++) 
            { 
                if (table[i] != null && !table[i].IsDeleted) 
                    Console.WriteLine(table[i].Value); 
            } 
        } 
 
        private int GetIndex(TKey key) 
        { 
            return (key.GetHashCode() & 0x7fffffff) % table.Length; 
        } 
 
        private void Resize() 
        { 
            Entry[] oldTable = table; 
            table = new Entry[oldTable.Length * 2 + 1]; 
            count = 0; 
 
            for (int i = 0; i < oldTable.Length; i++) 
            { 
                Entry entry = oldTable[i]; 
                if (entry != null && !entry.IsDeleted) 
                    Add(entry.Key, entry.Value); 
            } 
        } 
    } 
 
    // ========================= 
    // MAIN APPLICATION 
    // ========================= 
    internal class Program 
    { 
        private static readonly CustomStack<string> activityHistory = 
            new CustomStack<string>(); 
 
        private static readonly CustomQueue<SupportTicket> regularTickets = 
            new CustomQueue<SupportTicket>(); 
 
        private static readonly CustomPriorityQueue<SupportTicket> urgentTickets = 
            new CustomPriorityQueue<SupportTicket>(); 
 
        private static readonly CustomSet<string> equipmentIds = 
            new CustomSet<string>(); 
 
        private static readonly CustomMap<string, SupportTicket> ticketRecords = 
            new CustomMap<string, SupportTicket>(); 
 
        private static readonly CustomMap<string, Equipment> equipmentRecords = 
            new CustomMap<string, Equipment>(); 
 
        private static int ticketCounter = 1; 
 
        private static void Main() 
        { 
            bool running = true; 
 
            while (running) 
            { 
                Console.WriteLine("\n=============================================="); 
                Console.WriteLine(" UNIVERSITY IT HELP DESK & EQUIPMENT SYSTEM"); 
                Console.WriteLine("=============================================="); 
                Console.WriteLine("1. Submit IT Support Ticket"); 
                Console.WriteLine("2. Register University Equipment"); 
                Console.WriteLine("3. View Registered Equipment"); 
                Console.WriteLine("4. Process Next Support Ticket"); 
                Console.WriteLine("5. Search Ticket by ID"); 
                Console.WriteLine("6. View All Ticket Records"); 
                Console.WriteLine("7. View Pending Tickets"); 
                Console.WriteLine("8. View Activity History"); 
                Console.WriteLine("9. Demonstrate Equipment Set Operations"); 
                Console.WriteLine("10. System Overview"); 
                Console.WriteLine("0. Exit"); 
                Console.Write("Select an option: "); 
 
                string choice = Console.ReadLine(); 
 
                switch (choice) 
                { 
                    case "1": SubmitTicket(); break; 
                    case "2": RegisterEquipment(); break; 
                    case "3": ViewEquipment(); break; 
                    case "4": ProcessNextTicket(); break; 
                    case "5": SearchTicket(); break; 
                    case "6": ticketRecords.Display(); break; 
                    case "7": ViewPendingTickets(); break; 
                    case "8": activityHistory.Display(); break; 
                    case "9": DemonstrateSetOperations(); break; 
                    case "10": ShowOverview(); break; 
                    case "0": running = false; break; 
                    default: Console.WriteLine("Invalid option. Please try again."); break; 
                } 
            } 
 
            Console.WriteLine("Thank you for using the University IT Help Desk System."); 
        } 
 
        private static void SubmitTicket() 
        { 
            Console.Write("\nRequester name: "); 
            string requester = ReadRequiredText(); 
 
            Console.Write("Describe the IT problem: "); 
            string issue = ReadRequiredText(); 
 
            Console.WriteLine("Priority: 1. Normal  2. Urgent"); 
            Console.Write("Choose priority: "); 
            string priorityChoice = Console.ReadLine(); 
 
            bool urgent = priorityChoice == "2"; 
            string priority = urgent ? "Urgent" : "Normal"; 
            string id = "T" + ticketCounter.ToString("D4"); 
 
            SupportTicket ticket = new SupportTicket(id, requester, issue, priority); 
 
            if (!ticketRecords.Add(id, ticket)) 
            { 
                Console.WriteLine("Unable to save ticket. Please try again."); 
                return; 
            } 
 
            if (urgent) 
                urgentTickets.Enqueue(ticket, 2); 
            else 
                regularTickets.Enqueue(ticket); 
 
            ticketCounter++; 
            activityHistory.Push($"Submitted {priority} ticket {id} by {requester}."); 
            Console.WriteLine($"\nTicket submitted successfully. Your Ticket ID is {id}."); 
        } 
 
        private static void RegisterEquipment() 
        { 
            Console.Write("\nEquipment asset ID: "); 
            string assetId = ReadRequiredText().ToUpperInvariant(); 
 
            if (equipmentIds.Contains(assetId)) 
            { 
                return; 
            } 
 
            Console.Write("Equipment name/type: "); 
            string name = ReadRequiredText(); 
 
            Console.Write("Building or room location: "); 
            string location = ReadRequiredText(); 
 
            Console.Write("Status (Working / Under Repair / Unavailable): "); 
            string status = ReadRequiredText(); 
 
            Equipment equipment = new Equipment(assetId, name, location, status); 
 
            if (equipmentRecords.Add(assetId, equipment)) 
            { 
                equipmentIds.Add(assetId); 
                activityHistory.Push($"Registered equipment {assetId} ({name})."); 
                Console.WriteLine("Equipment registered successfully."); 
            } 
            else 
            { 
                Console.WriteLine("Unable to register equipment."); 
            } 
        } 
 
        private static void ViewEquipment() 
        { 
            Console.WriteLine("\n--- Registered University Equipment ---"); 
            equipmentRecords.Display(); 
        } 
 
        private static void ProcessNextTicket() 
        { 
            SupportTicket ticket = null; 
 
            if (!urgentTickets.IsEmpty) 
                ticket = urgentTickets.Dequeue(); 
            else if (!regularTickets.IsEmpty) 
                ticket = regularTickets.Dequeue(); 
 
            if (ticket == null) 
            { 
                Console.WriteLine("There are no pending support tickets."); 
                return; 
            } 
 
            Console.WriteLine("\n--- Ticket Being Processed ---"); 
            Console.WriteLine(ticket); 
            activityHistory.Push($"Processed ticket {ticket.TicketId}."); 
            Console.WriteLine("Ticket marked as processed."); 
        } 
 
        private static void SearchTicket() 
        { 
            Console.Write("\nEnter Ticket ID: "); 
            string id = ReadRequiredText().ToUpperInvariant(); 
 
            if (ticketRecords.TryGetValue(id, out SupportTicket ticket)) 
                Console.WriteLine("\nTicket found:\n" + ticket); 
            else 
                Console.WriteLine("No ticket was found with that ID."); 
        } 
 
        private static void ViewPendingTickets() 
        { 
            Console.WriteLine($"\nUrgent tickets waiting: {urgentTickets.Count}"); 
            urgentTickets.Display(); 
 
            Console.WriteLine($"\nRegular tickets waiting: {regularTickets.Count}"); 
            regularTickets.Display(); 
        } 
 
        private static void DemonstrateSetOperations() 
        { 
            // Example groups represent equipment IDs in two university departments. 
            CustomSet<string> computerLab = new CustomSet<string>(); 
            CustomSet<string> library = new CustomSet<string>(); 
 
            computerLab.Add("PC-001"); 
            computerLab.Add("PC-002"); 
            computerLab.Add("PR-001"); 
 
            library.Add("PC-002"); 
            library.Add("PR-002"); 
            library.Add("PJ-001"); 
 
            Console.WriteLine("\n--- Computer Laboratory Equipment ---"); 
            computerLab.Display(); 
 
            Console.WriteLine("\n--- Library Equipment ---"); 
            library.Display(); 
 
            Console.WriteLine("\nUNION (equipment in either department):"); 
            computerLab.Union(library).Display(); 
 
            Console.WriteLine("\nINTERSECTION (equipment IDs appearing in both):"); 
            computerLab.Intersection(library).Display(); 
 
            Console.WriteLine("\nDIFFERENCE (computer lab IDs not in library):"); 
            computerLab.Difference(library).Display(); 
 
            Console.WriteLine("\nNote: These are demonstration department sets."); 
            Console.WriteLine("The main equipment registry separately prevents duplicate asset IDs."); 
        } 
 
        private static void ShowOverview() 
        { 
            Console.WriteLine("\n--- System Overview ---"); 
            Console.WriteLine($"Registered equipment: {equipmentIds.Count}"); 
            Console.WriteLine($"Total ticket records: {ticketRecords.Count}"); 
            Console.WriteLine($"Urgent tickets pending: {urgentTickets.Count}"); 
            Console.WriteLine($"Regular tickets pending: {regularTickets.Count}"); 
        } 
 
        private static string ReadRequiredText() 
        { 
            string value = Console.ReadLine(); 
 
            while (string.IsNullOrWhiteSpace(value)) 
            { 
                Console.Write("Input cannot be empty. Please enter again: "); 
                value = Console.ReadLine(); 
            } 
 
            return value.Trim(); 
        } 
    } 
} 